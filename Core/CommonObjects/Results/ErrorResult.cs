using System.Diagnostics.CodeAnalysis;

namespace Core.CommonObjects.Results;

public class Result<TError>
{
    public TError? Error { get; init; }

    [MemberNotNullWhen(true, nameof(Error))]
    public virtual bool IsFailure => !IsSuccessful;

    [MemberNotNullWhen(false, nameof(Error))]
    public virtual bool IsSuccessful => Error is null;

    public static Result<TError> Ok() => new();

    public static implicit operator Result<TError>(TError error)
        => new()
        {
            Error = error,
        };
}