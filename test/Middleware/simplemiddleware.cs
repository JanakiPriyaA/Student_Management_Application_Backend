namespace test.Middleware
{
        public class SimpleMiddleware
        {
            private readonly RequestDelegate _next;

            public SimpleMiddleware(RequestDelegate next)
            {
                _next = next;
            }

            public async Task Invoke(HttpContext context)
            {
                Console.WriteLine("Request coming in");

                await _next(context);

                Console.WriteLine("Response going out");
            }
        }

    }

