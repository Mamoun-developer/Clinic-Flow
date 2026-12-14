using ClinicFlow.Domain.Common.Results;

namespace ClinicFlow.Domain.MedicalServices;

public static class MedicalServiceErrors
{
    public static readonly Error NameRequired = Error.Validation(
        code: $"{nameof(MedicalService)}.{nameof(NameRequired)}",
        description: "Medical service name is required.");

    public static readonly Error InvalidDuration = Error.Validation(
        code: $"{nameof(MedicalService)}.{nameof(InvalidDuration)}",
        description: "Medical service duration must be greater than zero minutes.");

    public static readonly Error InvalidPrice = Error.Validation(
        code: $"{nameof(MedicalService)}.{nameof(InvalidPrice)}",
        description: "Medical service price cannot be negative.");

    public static readonly Error AlreadyActive = Error.Conflict(
        code: $"{nameof(MedicalService)}.{nameof(AlreadyActive)}",
        description: "Medical service is already active.");

    public static readonly Error AlreadyInactive = Error.Conflict(
        code: $"{nameof(MedicalService)}.{nameof(AlreadyInactive)}",
        description: "Medical service is already inactive.");

    public static readonly Error NotFound = Error.NotFound(
        code: $"{nameof(MedicalService)}.{nameof(NotFound)}",
        description: "The requested medical service was not found.");
}