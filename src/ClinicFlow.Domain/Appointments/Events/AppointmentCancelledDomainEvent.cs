using ClinicFlow.Domain.Common.Primitives;

namespace ClinicFlow.Domain.Appointments.Events;

public sealed record AppointmentCancelledDomainEvent(
    Guid AppointmentId,
    Guid PatientId,
    string Reason) : IDomainEvent;