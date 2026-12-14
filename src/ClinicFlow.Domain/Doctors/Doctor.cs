using System.Text.RegularExpressions;
using ClinicFlow.Domain.Common.Constants;
using ClinicFlow.Domain.Common.Primitives;
using ClinicFlow.Domain.Common.Results;
using ClinicFlow.Domain.Doctors.Enums;


namespace ClinicFlow.Domain.Doctors;

public sealed class Doctor : AuditableEntity
{
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public Specialization Specialization { get; private set; }
    public WorkingHours WorkingHours { get; private set; } = null!;
    public bool IsActive { get; private set; }

    private Doctor() { }

    private Doctor(
        Guid id,
        string fullName,
        string email,
        string phoneNumber,
        Specialization specialization,
        WorkingHours workingHours)
        : base(id)
    {
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        Specialization = specialization;
        WorkingHours = workingHours;
        IsActive = true;
    }

    public static Result<Doctor> Create(
        string fullName,
        string email,
        string phoneNumber,
        Specialization specialization,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        var errors = ValidateProfile(fullName, email, phoneNumber, specialization);

        var workingHoursResult = WorkingHours.Create(startTime, endTime);
        if (workingHoursResult.IsFailure)
            errors.AddRange(workingHoursResult.Errors);

        if (errors.Count > 0)
            return errors;

        return new Doctor(
            Guid.NewGuid(),
            fullName.Trim(),
            email.Trim().ToLowerInvariant(),
            phoneNumber.Trim(),
            specialization,
            workingHoursResult.Value);
    }

    public Result UpdateProfile(
        string fullName,
        string email,
        string phoneNumber,
        Specialization specialization)
    {
        var errors = ValidateProfile(fullName, email, phoneNumber, specialization);
        if (errors.Count > 0)
            return errors;

        FullName = fullName.Trim();
        Email = email.Trim().ToLowerInvariant();
        PhoneNumber = phoneNumber.Trim();
        Specialization = specialization;

        return Result.Success();
    }

    public Result UpdateWorkingHours(TimeOnly startTime, TimeOnly endTime)
    {
        var workingHoursResult = WorkingHours.Create(startTime, endTime);
        if (workingHoursResult.IsFailure)
            return workingHoursResult.Errors.ToList();

        WorkingHours = workingHoursResult.Value;
        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
            return DoctorErrors.AlreadyActive;

        IsActive = true;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
            return DoctorErrors.AlreadyInactive;

        IsActive = false;
        return Result.Success();
    }

    public bool IsAvailableDuring(TimeOnly appointmentStart, TimeOnly appointmentEnd) =>
        IsActive && WorkingHours.IsWithinWorkingHours(appointmentStart, appointmentEnd);

    private static List<Error> ValidateProfile(
        string fullName,
        string email,
        string phoneNumber,
        Specialization specialization)
    {
        List<Error> errors = [];

        if (string.IsNullOrWhiteSpace(fullName))
            errors.Add(DoctorErrors.FullNameRequired);

        if (string.IsNullOrWhiteSpace(email))
            errors.Add(DoctorErrors.EmailRequired);
        else if (!ClinicFlowConstants.EmailRegex().IsMatch(email.Trim()))
            errors.Add(DoctorErrors.InvalidEmail);

        if (string.IsNullOrWhiteSpace(phoneNumber))
            errors.Add(DoctorErrors.PhoneNumberRequired);

        if (!Enum.IsDefined(specialization))
            errors.Add(DoctorErrors.InvalidSpecialization);

        return errors;
    }
}