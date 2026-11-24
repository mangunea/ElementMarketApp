namespace ElementMarketApp.Services
{
    /// <summary>outcome of a buisness operation </summary>
    public class OperationResult
    {
        /// <summary>true when operation worked</summary>
        public bool Succeeded { get; set; }
        /// <summary>why operation failed readable by user</summary>
        public string? Error { get; set; }
        /// <summary>Creates a successful result.</summary>
        public static OperationResult Success() => new() { Succeeded = true };
        /// <summary>Creates a failed result.</summary>
        public static OperationResult Failure(string error) => new() { Error = error };
    }

    /// <summary>outcome of a business operation that also returns a value.</summary>
    public class OperationResult<T> : OperationResult
    {
        /// <summary>the value produced on success.</summary>
        public T? Value { get; private init; }
        /// <summary>vreates a successful result carrying a value.</summary>
        public static OperationResult<T> Success(T value) => new() { Succeeded = true, Value = value };
        /// <summary>vreates a failed result.</summary>
        public new static OperationResult<T> Failure(string error) => new() { Error = error };
    }
}
