/*
 Author: Alessandra
 Description: result object return instead of thrown exceptions
 */
namespace ElementMarketplace.Web.Services;

/// <summary>Outcome of a business operation.</summary>
public class OperationResult
{
    /// <summary>True when the operation worked.</summary>
    public bool Succeeded { get; protected init; }

    /// <summary>Human-readable reason when the operation failed.</summary>
    public string? Error { get; protected init; }

    /// <summary>Creates a successful result.</summary>
    public static OperationResult Success() => new() { Succeeded = true };

    /// <summary>Creates a failed result.</summary>
    /// <param name="error">Why the operation failed.</param>
    public static OperationResult Failure(string error) => new() { Error = error };
}

/// <summary>Outcome of a business operation that also returns a value.</summary>
/// <typeparam name="T">Type of the returned value.</typeparam>
public class OperationResult<T> : OperationResult
{
    /// <summary>The value produced on success.</summary>
    public T? Value { get; private init; }

    /// <summary>Creates a successful result carrying a value.</summary>
    /// <param name="value">The value to return.</param>
    public static OperationResult<T> Success(T value) => new() { Succeeded = true, Value = value };

    /// <summary>Creates a failed result.</summary>
    /// <param name="error">Why the operation failed.</param>
    public new static OperationResult<T> Failure(string error) => new() { Error = error };
}