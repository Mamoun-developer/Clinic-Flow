using ClinicFlow.Domain.Common.Primitives;

namespace ClinicFlow.Domain.Appointments.Events;

public sealed record AppointmentBookedDomainEvent(
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    DateOnly AppointmentDate,
    TimeOnly StartTime) : IDomainEvent;

