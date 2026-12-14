using ClinicFlow.Domain.Common.Primitives;

namespace ClinicFlow.Domain.Appointments;

public sealed class AppointmentService : Entity
{
    public Guid AppointmentId { get; private set; }
    public Guid MedicalServiceId { get; private set; }
    public decimal Fee { get; private set; }
    public int DurationMinutes { get; private set; }

    private AppointmentService() { }

    internal AppointmentService(
        Guid id,
        Guid appointmentId,
        Guid medicalServiceId,
        decimal fee,
        int durationMinutes)
        : base(id)
    {
        AppointmentId = appointmentId;
        MedicalServiceId = medicalServiceId;
        Fee = fee;
        DurationMinutes = durationMinutes;
    }
}