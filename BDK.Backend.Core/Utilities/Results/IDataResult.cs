namespace BDK.Backend.Core.Utilities
{
    public interface IDataResult<out T> : IResult
    {
        T Data { get; }
    }
}
