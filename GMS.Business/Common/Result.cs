namespace GMS.Business.Common
{
    public class Result
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }

        private Result(bool success, string message, object? data)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static Result Ok(string message, object? data = null)
        {
            return new Result(true, message, data);
        }

        public static Result Fail(string message)
        {
            return new Result(false, message, null);
        }
    }

    public class Result<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        private Result(bool success, string message, T? data)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static Result<T> Ok(string message, T? data)
        {
            return new Result<T>(true, message, data);
        }

        public static Result<T> Fail(string message)
        {
            return new Result<T>(false, message, default);
        }
    }
}
