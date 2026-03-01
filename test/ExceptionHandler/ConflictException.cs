using test.ExceptionHandler;
namespace test.ExceptionHandler
{
    public class ConflictException : BaseException
    {
        public ConflictException(String message) : base(message) { }
        public override int StatusCode => StatusCodes.Status409Conflict;

    }
}
