namespace BDK.Backend.Core.Utilities
{
    public interface IResult
    {
        bool Success { get; }
        string Message { get; }

        int StatusCode { get; set; }
    }
}
