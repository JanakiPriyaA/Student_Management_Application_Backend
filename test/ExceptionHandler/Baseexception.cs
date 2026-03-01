using System;
namespace test.ExceptionHandler
{
    public abstract class BaseException : System.Exception
    {
        protected BaseException(string message) : base(message) { }

        public abstract int StatusCode { get; }
    }

}
