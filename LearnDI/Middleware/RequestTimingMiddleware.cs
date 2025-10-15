namespace LearnDI.Middleware
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _logFilePath = "Logs/RequestTimingLog.txt";

        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
            Directory.CreateDirectory("Logs");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var start = DateTime.Now;

            await _next(context); // Pass the request to the next middleware

            var end = DateTime.Now;
            var duration = end - start;

            Console.WriteLine($"Request took: {duration.TotalMilliseconds} ms");

            var message = $"{DateTime.Now}: {context.Request.Method} {context.Request.Path} took {duration.TotalMilliseconds} ms";

            await File.AppendAllTextAsync(_logFilePath, message + Environment.NewLine);
        }
    }
}
