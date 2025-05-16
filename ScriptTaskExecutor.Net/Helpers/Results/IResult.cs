namespace ScriptTaskExecutor.Net.Helpers.Results
{
    public interface IResult
    {
        string Message { get; set; }

        bool Succeeded { get; set; }
        int StatusCode { get; set; }
        Dictionary<string, List<string>> Errors { get; set; }
    }
    public interface IResult<out T> : IResult
    {
        T Data { get; }
    }
}
