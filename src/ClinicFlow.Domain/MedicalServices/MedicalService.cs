using ClinicFlow.Domain.Common.Primitives;
using ClinicFlow.Domain.Common.Results;

namespace ClinicFlow.Domain.MedicalServices;

public sealed class MedicalService : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public int DurationInMinutes { get; private set; }
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; }

    private MedicalService() { }

    private MedicalService(
        Guid id,
        string name,
        int durationInMinutes,
        decimal price) : base(id)
    {
        Name = name;
        DurationInMinutes = durationInMinutes;
        Price = price;
        IsActive = true;
    }

    public static Result<MedicalService> Create(
        string name,
        int durationInMinutes,
        decimal price)
    {
        var errors = Validate(name, durationInMinutes, price);
        if (errors.Count > 0)
            return errors;

        return new MedicalService(
            Guid.NewGuid(),
            name.Trim(),
            durationInMinutes,
            price);
    }

    public Result Update(string name, int durationInMinutes, decimal price)
    {
        var errors = Validate(name, durationInMinutes, price);
        if (errors.Count > 0)
            return errors;

        Name = name.Trim();
        DurationInMinutes = durationInMinutes;
        Price = price;

        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
            return MedicalServiceErrors.AlreadyActive;

        IsActive = true;
        return Result.Success();
    }

    public Result Deactivate()
    {
        if (!IsActive)
            return MedicalServiceErrors.AlreadyInactive;

        IsActive = false;
        return Result.Success();
    }

    private static List<Error> Validate(string name, int durationInMinutes, decimal price)
    {
        List<Error> errors = [];

        if (string.IsNullOrWhiteSpace(name))
            errors.Add(MedicalServiceErrors.NameRequired);

        if (durationInMinutes <= 0)
            errors.Add(MedicalServiceErrors.InvalidDuration);

        if (price < 0)
            errors.Add(MedicalServiceErrors.InvalidPrice);

        return errors;
    }
}