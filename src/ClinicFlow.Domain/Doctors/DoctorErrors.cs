using ClinicFlow.Domain.Common.Results;

namespace ClinicFlow.Domain.Doctors;

public static class DoctorErrors
{
    public static readonly Error FullNameRequired = Error.Validation(
        code: $"{nameof(Doctor)}.{nameof(FullNameRequired)}",
        description: "Doctor full name is required.");

    public static readonly Error EmailRequired = Error.Validation(
        code: $"{nameof(Doctor)}.{nameof(EmailRequired)}",
        description: "Doctor email address is required.");

    public static readonly Error InvalidEmail = Error.Validation(
        code: $"{nameof(Doctor)}.{nameof(InvalidEmail)}",
        description: "Doctor email address format is invalid.");

    public static readonly Error PhoneNumberRequired = Error.Validation(
        code: $"{nameof(Doctor)}.{nameof(PhoneNumberRequired)}",
        description: "Doctor phone number is required.");

    public static readonly Error InvalidSpecialization = Error.Validation(
        code: $"{nameof(Doctor)}.{nameof(InvalidSpecialization)}",
        description: "The specified medical specialization is invalid.");

    public static readonly Error InvalidWorkingHours = Error.Validation(
        code: $"{nameof(WorkingHours)}.{nameof(InvalidWorkingHours)}",
        description: "End time must be after start time.");

    public static readonly Error AlreadyActive = Error.Conflict(
        code: $"{nameof(Doctor)}.{nameof(AlreadyActive)}",
        description: "Doctor profile is already active.");

    public static readonly Error AlreadyInactive = Error.Conflict(
        code: $"{nameof(Doctor)}.{nameof(AlreadyInactive)}",
        description: "Doctor profile is already inactive.");

    public static readonly Error DuplicateEmail = Error.Conflict(
        code: $"{nameof(Doctor)}.{nameof(DuplicateEmail)}",
        description: "A doctor with this email address already exists.");

    public static readonly Error NotFound = Error.NotFound(
        code: $"{nameof(Doctor)}.{nameof(NotFound)}",
        description: "The requested doctor was not found.");
}