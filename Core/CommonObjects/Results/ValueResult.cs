using System.Diagnostics.CodeAnalysis;

namespace Core.CommonObjects.Results;

public class Result<TValue, TError> : Result<TError>
{
    [MemberNotNullWhen(true, nameof(Value))]
    public override bool IsSuccessful => Error is null;

    [MemberNotNullWhen(false, nameof(Value))]
    public override bool IsFailure => !IsSuccessful;

    public TValue? Value { get; init; }

    public static implicit operator Result<TValue, TError>(TValue value)
        => new()
        {
            Value = value,
        };

    public static implicit operator Result<TValue, TError>(TError error)
        => new()
        {
            Error = error,
        };
}