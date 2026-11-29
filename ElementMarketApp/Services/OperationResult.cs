/*
 Author: Alessandra Mangune
 Purpose: result object return instead of thrown exceptions
 */
namespace ElementMarketApp.Services;

/// <summary>outcome of a business operation</summary>
public class OperationResult
{
    /// <summary>when operation works</summary>
    public bool Succeeded { get; protected init; }
    /// <summary>reason of failure able to read by person</summary>
    public string? Error { get; protected init; }

    /// <summary>creates a successful result</summary>
    /// <returns>a result that has Succeeded set to true</returns>
    public static OperationResult Success() => new() { Succeeded = true };

    /// <summary>creates a failed result</summary>
    /// <param name="error">the reason for the failure</param>
    /// <returns>a result that has Succeeded set to false and the reason in Error</returns>
    public static OperationResult Failure(string error) => new() { Error = error };
}

/// <summary>outcome of a business operation which returns a value</summary>
/// <typeparam name="T">type of the value produced on success</typeparam>
public class OperationResult<T> : OperationResult
{
    /// <summary>the value produced on success</summary>
    public T? Value { get; private init; }

    /// <summary>creates a successful result carrying a value</summary>
    /// <param name="value">the value produced by the operation</param>
    /// <returns>a result that has Succeeded set to true and the value in Value</returns>
    public static OperationResult<T> Success(T value) => new() { Succeeded = true, Value = value };

    /// <summary>creates a successful result carrying a value</summary>
    /// <param name="value">the value produced by the operation</param>
    /// <returns>a result that has Succeeded set to true and the value in Value</returns>
    public new static OperationResult<T> Failure(string error) => new() { Error = error };
}