namespace ClinicFlow.Domain.Common.Results;

public interface IResult
{
    bool IsSuccess { get; }
    bool IsFailure { get; }
    IReadOnlyList<Error> Errors { get; }
    Error TopError { get; }
}

public interface IResult<out TValue> : IResult
{
    TValue Value { get; }
}

public class Result : IResult
{
    private readonly List<Error> _errors = [];

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public IReadOnlyList<Error> Errors => _errors.AsReadOnly();
    public Error TopError => _errors.Count > 0 ? _errors[0] : Error.None;

    protected Result(bool isSuccess, IEnumerable<Error> errors)
    {
        var errorList = errors.Where(e => e != Error.None).ToList();

        if (isSuccess && errorList.Count > 0 || !isSuccess && errorList.Count == 0)
            throw new InvalidOperationException("Invalid Result state.");

        IsSuccess = isSuccess;
        _errors = errorList;
    }

    public static Result Success() => new(true, []);
    public static Result Failure(Error error) => new(false, [error]);
    public static Result Failure(IEnumerable<Error> errors) => new(false, errors);

    public static implicit operator Result(Error error) => Failure(error);
    public static implicit operator Result(List<Error> errors) => Failure(errors);
}

public sealed class Result<TValue> : Result, IResult<TValue>
{
    private readonly TValue? _value;

    private Result(TValue value) : base(true, []) => _value = value;
    private Result(Error error) : base(false, [error]) => _value = default;
    private Result(IEnumerable<Error> errors) : base(false, errors) => _value = default;

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access Value on a failed Result.");

    public static implicit operator Result<TValue>(TValue value) => new(value);
    public static implicit operator Result<TValue>(Error error) => new(error);
    public static implicit operator Result<TValue>(List<Error> errors) => new(errors);
}