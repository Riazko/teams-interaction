namespace TeamProject.Core.Domain.Results
{
    /// <summary>
    /// Универсальный результат с типом значения и массивом ошибок.
    /// </summary>
    public sealed class Result<T>
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public T? Value { get; }
        public string[] Errors { get; }

        private Result(bool isSuccess, T? value, string[] errors)
        {
            IsSuccess = isSuccess;
            Value = value;
            Errors = errors;
        }

        public static Result<T> Success(T value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value), "Success value cannot be null.");
            }

            return new Result<T>(true, value, []);
        }

        public static Result<T> Failure(params string[] errors)
        {
            if (errors == null || errors.Length == 0 || errors.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException("Failure must contain at least one non-empty error message.", nameof(errors));
            }

            return new Result<T>(false, default, errors);
        }

        public override string ToString() => IsSuccess ? $"Success: {Value}" : $"Failure: [{string.Join(", ", Errors)}]";

        /// <summary>
        /// Позволяет использовать Result<T> в логических выражениях: if (result) { ... }
        /// </summary>
        public static implicit operator bool(Result<T> result) => result.IsSuccess;

        /// <summary>
        /// Неявное преобразование из Result<T> в Result.
        /// </summary>
        public static implicit operator Result(Result<T> result) => result.IsSuccess ? Result.Success() : Result.Failure(result.Errors);
    }

    /// <summary>
    /// Результат без возвращаемого значения
    /// </summary>
    public sealed class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string[] Errors { get; }

        private Result(bool isSuccess, string[] errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Success()
        {
            return new Result(true, []);
        }

        public static Result Failure(params string[] errors)
        {
            if (errors == null || errors.Length == 0 || errors.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException("Failure must contain at least one non-empty error message.", nameof(errors));
            }

            return new Result(false, errors);
        }

        public static Result Failure(IEnumerable<string> errors)
        {
            return Failure([.. errors]);
        }

        public override string ToString() => IsSuccess ? "Success" : $"Failure: [{string.Join(", ", Errors)}]";

        /// <summary>
        /// Позволяет использовать Result в логических выражениях: if (result) { ... }
        /// </summary>
        public static implicit operator bool(Result result) => result.IsSuccess;

        public static Result<T> Success<T>(T value) => Result<T>.Success(value);
    }
}
