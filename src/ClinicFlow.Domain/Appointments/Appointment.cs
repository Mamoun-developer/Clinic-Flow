using ClinicFlow.Domain.Appointments.Enums;
using ClinicFlow.Domain.Appointments.Events;
using ClinicFlow.Domain.Common.Primitives;
using ClinicFlow.Domain.Common.Results;

namespace ClinicFlow.Domain.Appointments;

public sealed class Appointment : AuditableEntity
{
    private readonly List<AppointmentService> _services = [];

    public Guid PatientId { get; private set; }
    public Guid DoctorId { get; private set; }
    public Guid ExaminationRoomId { get; private set; }
    public DateOnly AppointmentDate { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public string? Notes { get; private set; }
    public string? CancellationReason { get; private set; }

    public IReadOnlyCollection<AppointmentService> Services => _services.AsReadOnly();
    public decimal TotalFee => _services.Sum(s => s.Fee);
    public int TotalDurationMinutes => _services.Sum(s => s.DurationMinutes);

    private Appointment() { }

    private Appointment(
        Guid id,
        Guid patientId,
        Guid doctorId,
        Guid examinationRoomId,
        DateOnly appointmentDate,
        TimeOnly startTime,
        IEnumerable<(Guid MedicalServiceId, decimal Fee, int DurationMinutes)> services,
        string? notes)
        : base(id)
    {
        PatientId = patientId;
        DoctorId = doctorId;
        ExaminationRoomId = examinationRoomId;
        AppointmentDate = appointmentDate;
        StartTime = startTime;
        Status = AppointmentStatus.Scheduled;
        Notes = notes;
        CancellationReason = null;

        foreach (var service in services)
        {
            _services.Add(new AppointmentService(
                Guid.NewGuid(),
                id,
                service.MedicalServiceId,
                service.Fee,
                service.DurationMinutes));
        }

        RecalculateEndTime();
    }

    public static Result<Appointment> Create(
         Guid patientId,
         Guid doctorId,
         Guid examinationRoomId,
         DateOnly appointmentDate,
         TimeOnly startTime,
         IEnumerable<(Guid MedicalServiceId, decimal Fee, int DurationMinutes)> services,
         string? notes = null)
    {
        var serviceList = services?.ToList() ?? [];

        var errors = Validate(
            patientId,
            doctorId,
            examinationRoomId,
            appointmentDate,
            serviceList);

        if (errors.Count > 0)
            return errors;

        var appointment = new Appointment(
            Guid.NewGuid(),
            patientId,
            doctorId,
            examinationRoomId,
            appointmentDate,
            startTime,
            serviceList,
            string.IsNullOrWhiteSpace(notes) ? null : notes.Trim());

        appointment.RaiseDomainEvent(new AppointmentBookedDomainEvent(
            appointment.Id,
            appointment.PatientId,
            appointment.DoctorId,
            appointment.AppointmentDate,
            appointment.StartTime));

        return appointment;
    }

    public Result AddService(Guid medicalServiceId, decimal fee, int durationMinutes)
    {
        if (Status is not (AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
            return AppointmentErrors.CannotModifyServices;

        var serviceErrors = ValidateSingleService(medicalServiceId, fee, durationMinutes);
        if (serviceErrors.Count > 0)
            return serviceErrors;

        if (_services.Any(s => s.MedicalServiceId == medicalServiceId))
            return AppointmentErrors.DuplicateService;

        _services.Add(new AppointmentService(
            Guid.NewGuid(),
            Id,
            medicalServiceId,
            fee,
            durationMinutes));

        RecalculateEndTime();
        return Result.Success();
    }

    public Result RemoveService(Guid medicalServiceId)
    {
        if (Status is not (AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
            return AppointmentErrors.CannotModifyServices;

        var service = _services.FirstOrDefault(s => s.MedicalServiceId == medicalServiceId);
        if (service is null)
            return AppointmentErrors.ServiceNotFound;

        if (_services.Count == 1)
            return AppointmentErrors.CannotRemoveLastService;

        _services.Remove(service);
        RecalculateEndTime();
        return Result.Success();
    }

    public Result Confirm()
    {
        if (Status != AppointmentStatus.Scheduled)
            return AppointmentErrors.CannotConfirm;

        Status = AppointmentStatus.Confirmed;
        return Result.Success();
    }

    public Result Complete(string? notes = null)
    {
        if (Status is not (AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
            return AppointmentErrors.CannotComplete;

        Status = AppointmentStatus.Completed;

        if (!string.IsNullOrWhiteSpace(notes))
            Notes = notes.Trim();

        return Result.Success();
    }

    public Result Cancel(string reason)
    {
        if (Status is AppointmentStatus.Completed or AppointmentStatus.Cancelled or AppointmentStatus.NoShow)
            return AppointmentErrors.CannotCancel;

        if (string.IsNullOrWhiteSpace(reason))
            return AppointmentErrors.CancellationReasonRequired;

        Status = AppointmentStatus.Cancelled;
        CancellationReason = reason.Trim();

        RaiseDomainEvent(new AppointmentCancelledDomainEvent(
            Id,
            PatientId,
            CancellationReason));

        return Result.Success();
    }
    public Result MarkAsNoShow()
    {
        if (Status is not (AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
            return AppointmentErrors.CannotMarkAsNoShow;

        Status = AppointmentStatus.NoShow;
        return Result.Success();
    }

    public Result Reschedule(DateOnly newDate, TimeOnly newStartTime)
    {
        if (Status is not (AppointmentStatus.Scheduled or AppointmentStatus.Confirmed))
            return AppointmentErrors.CannotReschedule;

        if (newDate < DateOnly.FromDateTime(DateTime.UtcNow))
            return AppointmentErrors.AppointmentDateInPast;

        AppointmentDate = newDate;
        StartTime = newStartTime;
        RecalculateEndTime();
        Status = AppointmentStatus.Scheduled;

        return Result.Success();
    }

    public bool OverlapsWith(DateOnly date, TimeOnly start, TimeOnly end) =>
        AppointmentDate == date &&
        Status is AppointmentStatus.Scheduled or AppointmentStatus.Confirmed &&
        StartTime < end &&
        start < EndTime;

    private void RecalculateEndTime()
    {
        EndTime = StartTime.AddMinutes(TotalDurationMinutes);
    }

    private static List<Error> Validate(
        Guid patientId,
        Guid doctorId,
        Guid examinationRoomId,
        DateOnly appointmentDate,
        List<(Guid MedicalServiceId, decimal Fee, int DurationMinutes)> services)
    {
        List<Error> errors = [];

        if (patientId == Guid.Empty)
            errors.Add(AppointmentErrors.PatientIdRequired);

        if (doctorId == Guid.Empty)
            errors.Add(AppointmentErrors.DoctorIdRequired);

        if (examinationRoomId == Guid.Empty)
            errors.Add(AppointmentErrors.ExaminationRoomIdRequired);

        if (appointmentDate < DateOnly.FromDateTime(DateTime.UtcNow))
            errors.Add(AppointmentErrors.AppointmentDateInPast);

        if (services.Count == 0)
        {
            errors.Add(AppointmentErrors.AtLeastOneServiceRequired);
            return errors;
        }

        if (services.Select(s => s.MedicalServiceId).Distinct().Count() != services.Count)
            errors.Add(AppointmentErrors.DuplicateService);

        foreach (var service in services)
        {
            errors.AddRange(ValidateSingleService(
                service.MedicalServiceId,
                service.Fee,
                service.DurationMinutes));
        }

        return errors;
    }

    private static List<Error> ValidateSingleService(
        Guid medicalServiceId,
        decimal fee,
        int durationMinutes)
    {
        List<Error> errors = [];

        if (medicalServiceId == Guid.Empty)
            errors.Add(AppointmentErrors.MedicalServiceIdRequired);

        if (durationMinutes <= 0)
            errors.Add(AppointmentErrors.InvalidDuration);

        if (fee < 0)
            errors.Add(AppointmentErrors.InvalidPrice);

        return errors;
    }
}