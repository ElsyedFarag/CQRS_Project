namespace CQRS.Domain.Common
{
    public class Result<T> where T : class
    {
        public T? Value { get; private set; }
        public string? Error { get; private set; }
        public bool IsSuccess => Error == null;

        private Result(T? value, string? error)
        {
            Value = value;
            Error = error;
        }

        public static Result<T> Success(T value)
        {
            return new Result<T>(value, null);
        }

        public static Result<T> Failure(string error)
        {
            return new Result<T>(null, error);
        }
    }
}
