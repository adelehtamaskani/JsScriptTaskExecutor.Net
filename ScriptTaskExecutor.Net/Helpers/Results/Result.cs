using System.Text.Json;

namespace ScriptTaskExecutor.Net.Helpers.Results
{
    public class Result : IResult
    {
        public bool Failed => !Succeeded;
        public string Message { get; set; }

        public bool Succeeded { get; set; }
        public int StatusCode { get; set; }
        public Dictionary<string, List<string>>? Errors { get; set; }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this);
        }
        public static Result Fail()
        {
            return new Result
            {
                Succeeded = false
            };
        }

        public static Result Fail(string message, int statusCode, Dictionary<string, List<string>>? errors = null)
        {
            return new Result
            {
                StatusCode = statusCode,
                Succeeded = false,
                Message = message,
                Errors = errors
            };
        }

        public static Task<Result> FailAsync()
        {
            return Task.FromResult(Fail());
        }

        public static Task<Result> FailAsync(string message, int statusCode, Dictionary<string, List<string>>? errors = null)
        {
            return Task.FromResult(Fail(message, statusCode, errors));
        }

        public static Result Success()
        {
            return new Result
            {
                StatusCode = StatusCodes.Status200OK,
                Succeeded = true
            };
        }

        public static Result Success(string message, int statusCode = StatusCodes.Status200OK)
        {
            return new Result
            {
                StatusCode = statusCode,
                Succeeded = true,
                Message = message
            };
        }

        public static Task<Result> SuccessAsync()
        {
            return Task.FromResult(Success());
        }

        public static Task<Result> SuccessAsync(string message, int statusCode = StatusCodes.Status200OK)
        {
            return Task.FromResult(Success(message, statusCode));
        }
    }

    public class Result<T> : Result, IResult<T>, IResult
    {
        public T Data { get; set; }

        public new static Result<T> Fail()
        {
            return new Result<T>
            {
                Succeeded = false
            };
        }

        public new static Result<T> Fail(string message, int statusCode, Dictionary<string, List<string>>? errors = null)
        {
            return new Result<T>
            {
                StatusCode = statusCode,
                Succeeded = false,
                Message = message,
                Errors = errors
            };
        }

        public new static Task<Result<T>> FailAsync()
        {
            return Task.FromResult(Fail());
        }

        public new static Task<Result<T>> FailAsync(string message, int statusCode, Dictionary<string, List<string>>? errors = null)
        {
            return Task.FromResult(Fail(message, statusCode, errors));
        }

        public new static Result<T> Success()
        {
            return new Result<T>
            {
                StatusCode = StatusCodes.Status200OK,
                Succeeded = true
            };
        }

        public new static Result<T> Success(string message, int statusCode = StatusCodes.Status200OK)
        {
            return new Result<T>
            {
                StatusCode = statusCode,
                Succeeded = true,
                Message = message
            };
        }

        public static Result<T> Success(T data)
        {
            return new Result<T>
            {
                StatusCode = StatusCodes.Status200OK,
                Succeeded = true,
                Data = data
            };
        }

        public static Result<T> Success(T data, string message, int statusCode = StatusCodes.Status200OK)
        {
            return new Result<T>
            {
                StatusCode = StatusCodes.Status200OK,
                Succeeded = true,
                Data = data,
                Message = message
            };
        }

        public new static Task<Result<T>> SuccessAsync()
        {
            return Task.FromResult(Success());
        }

        public new static Task<Result<T>> SuccessAsync(string message, int statusCode = StatusCodes.Status200OK)
        {
            return Task.FromResult(Success(message, statusCode));
        }

        public static Task<Result<T>> SuccessAsync(T data, int statusCode = StatusCodes.Status200OK)
        {
            return Task.FromResult(Success(data));
        }

        public static Task<Result<T>> SuccessAsync(T data, string message, int statusCode = StatusCodes.Status200OK)
        {
            return Task.FromResult(Success(data, message, statusCode));
        }
    }
}
