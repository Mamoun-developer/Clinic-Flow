using System.Text.RegularExpressions;
using ClinicFlow.Domain.Common.Constants;
using ClinicFlow.Domain.Common.Primitives;
using ClinicFlow.Domain.Common.Results;
using ClinicFlow.Domain.Patients.Enums;

namespace ClinicFlow.Domain.Patients;

public sealed class Patient : AuditableEntity
{
    public string FullName { get; private set; } = string.Empty;
    public string NationalId { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    public Gender PatientGender { get; private set; }

    private Patient() { }

    private Patient(
        Guid id,
        string fullName,
        string nationalId,
        string phoneNumber,
        string? email,
        DateOnly dateOfBirth,
        Gender gender)
        : base(id)
    {
        FullName = fullName;
        NationalId = nationalId;
        PhoneNumber = phoneNumber;
        Email = email;
        DateOfBirth = dateOfBirth;
        PatientGender = gender;
    }

    public static Result<Patient> Create(
        string fullName,
        string nationalId,
        string phoneNumber,
        string? email,
        DateOnly dateOfBirth,
        Gender gender)
    {
        var errors = ValidateProfile(fullName, phoneNumber, email, dateOfBirth, gender);
        errors.AddRange(ValidateNationalId(nationalId));

        if (errors.Count > 0)
            return errors;

        return new Patient(
            Guid.NewGuid(),
            fullName.Trim(),
            nationalId.Trim(),
            phoneNumber.Trim(),
            NormalizeEmail(email),
            dateOfBirth,
            gender);
    }

    public Result UpdatePatientProfile(
        string fullName,
        string phoneNumber,
        string? email,
        DateOnly dateOfBirth,
        Gender gender)
    {
        var errors = ValidateProfile(fullName, phoneNumber, email, dateOfBirth, gender);
        if (errors.Count > 0)
            return errors;

        FullName = fullName.Trim();
        PhoneNumber = phoneNumber.Trim();
        Email = NormalizeEmail(email);
        DateOfBirth = dateOfBirth;
        PatientGender = gender;

        return Result.Success();
    }

    public Result UpdatePatientNationalId(string nationalId)
    {
        var errors = ValidateNationalId(nationalId);
        if (errors.Count > 0)
            return errors;

        NationalId = nationalId.Trim();
        return Result.Success();
    }

    public int CalculateAge()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - DateOfBirth.Year;

        if (DateOfBirth > today.AddYears(-age))
            age--;

        return age;
    }

    private static string? NormalizeEmail(string? email) =>
        string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();

    private static List<Error> ValidateNationalId(string nationalId)
    {
        List<Error> errors = [];

        if (string.IsNullOrWhiteSpace(nationalId))
            errors.Add(PatientErrors.NationalIdRequired);

        return errors;
    }

    private static List<Error> ValidateProfile(
        string fullName,
        string phoneNumber,
        string? email,
        DateOnly dateOfBirth,
        Gender gender)
    {
        List<Error> errors = [];
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (string.IsNullOrWhiteSpace(fullName))
            errors.Add(PatientErrors.FullNameRequired);

        if (string.IsNullOrWhiteSpace(phoneNumber))
            errors.Add(PatientErrors.PhoneNumberRequired);

        if (!string.IsNullOrWhiteSpace(email) && !ClinicFlowConstants.EmailRegex().IsMatch(email.Trim()))
            errors.Add(PatientErrors.InvalidEmail);

        if (dateOfBirth >= today)
            errors.Add(PatientErrors.InvalidDateOfBirth);

        if (!Enum.IsDefined(gender))
            errors.Add(PatientErrors.InvalidGender);

        return errors;
    }
}