/*
 Author: Alessandra
 Description: result object return instead of thrown exceptions
 */
namespace ElementMarketplace.Web.Services;

/// <summary>outcome of a business operation</summary>
public class OperationResult
{
    /// <summary>when operation works</summary>
    public bool Succeeded { get; protected init; }
    /// <summary>reason of failure able to read by person</summary>
    public string? Error { get; protected init; }
    /// <summary>creates a successful result</summary>
    public static OperationResult Success() => new() { Succeeded = true };
    /// <summary>creates a failed result</summary>
    public static OperationResult Failure(string error) => new() { Error = error };
}

/// <summary>outcome of a business operation which returns a value.</summary>
public class OperationResult<T> : OperationResult
{
    /// <summary>the value produced on success</summary>
    public T? Value { get; private init; }
    /// <summary>creates a successful result carrying a value</summary>
    public static OperationResult<T> Success(T value) => new() { Succeeded = true, Value = value };
    /// <summary>creates a failed result</summary>
    public new static OperationResult<T> Failure(string error) => new() { Error = error };
}