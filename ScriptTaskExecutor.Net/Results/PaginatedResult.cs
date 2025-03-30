
namespace ScriptTaskExecutor.Net.Results
{
    public class PaginatedResult<T> : Result
    {
        public List<T> Data { get; set; }

        public int Page { get; set; }

        public int TotalPages { get; set; }
        public int PageSize { get; set; }

        public long TotalCount { get; set; }

        public bool HasPreviousPage => Page > 1;

        public bool HasNextPage => Page < TotalPages;

        public PaginatedResult(List<T> data)
        {
            Data = data;
        }

        internal PaginatedResult(bool succeeded, int statusCode, List<T> data = null, string message = null, long count = 0L, int page = 1, int pageSize = 10)
        {
            Data = data;
            Page = page;
            PageSize = pageSize;
            base.Succeeded = succeeded;
            base.Message = message;
            base.StatusCode = statusCode;
            TotalPages = (int)Math.Ceiling((double)count / (double)pageSize);
            TotalCount = count;
        }

        public static PaginatedResult<T> Failure(string message, int statusCode)
        {
            return new PaginatedResult<T>(succeeded: false, statusCode, null, message, 0L);
        }

        public static PaginatedResult<T> Success(List<T> data, long count, int page, int pageSize)
        {
            return new PaginatedResult<T>(succeeded: true, statusCode: StatusCodes.Status200OK, data, null, count, page, pageSize);
        }
    }
}
