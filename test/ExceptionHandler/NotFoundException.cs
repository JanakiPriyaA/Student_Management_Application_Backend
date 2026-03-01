using test.ExceptionHandler;
namespace test.Exception
{
    public class NotFoundException : BaseException
    {
        public NotFoundException(string message) : base(message) { }

        public override int StatusCode => StatusCodes.Status404NotFound;
    }

}
