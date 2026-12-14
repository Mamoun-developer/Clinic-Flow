using ClinicFlow.Domain.Common.Results;

namespace ClinicFlow.Domain.Patients;

public static class PatientErrors
{
    public static readonly Error NotFound = Error.NotFound(
        code: $"{nameof(Patient)}.{nameof(NotFound)}",
        description: "The requested patient was not found.");

    public static readonly Error FullNameRequired = Error.Validation(
        code: $"{nameof(Patient)}.{nameof(FullNameRequired)}",
        description: "Full name is required.");

    public static readonly Error PhoneNumberRequired = Error.Validation(
        code: $"{nameof(Patient)}.{nameof(PhoneNumberRequired)}",
        description: "Phone number is required.");

    public static readonly Error PhoneNumberConflict = Error.Conflict(
        code: $"{nameof(Patient)}.{nameof(PhoneNumberConflict)}",
        description: "Phone number is already registered for another patient.");

    public static readonly Error NationalIdRequired = Error.Validation(
        code: $"{nameof(Patient)}.{nameof(NationalIdRequired)}",
        description: "National ID is required.");

    public static readonly Error NationalIdConflict = Error.Conflict(
        code: $"{nameof(Patient)}.{nameof(NationalIdConflict)}",
        description: "National ID is already registered for another patient.");

    public static readonly Error InvalidEmail = Error.Validation(
        code: $"{nameof(Patient)}.{nameof(InvalidEmail)}",
        description: "Email address format is invalid.");

    public static readonly Error EmailConflict = Error.Conflict(
        code: $"{nameof(Patient)}.{nameof(EmailConflict)}",
        description: "Email is already registered for another patient.");

    public static readonly Error InvalidDateOfBirth = Error.Validation(
        code: $"{nameof(Patient)}.{nameof(InvalidDateOfBirth)}",
        description: "Date of birth cannot be in the future.");

    public static readonly Error InvalidGender = Error.Validation(
        code: $"{nameof(Patient)}.{nameof(InvalidGender)}",
        description: "The specified gender value is invalid.");
}