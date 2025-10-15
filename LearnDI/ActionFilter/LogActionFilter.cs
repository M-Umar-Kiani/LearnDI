using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace LearnDI.ActionFilter
{
    public class LogActionFilter : ActionFilterAttribute
    {
        private Stopwatch _stopwatch;
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
            Console.WriteLine($"➡️ Starting Action: {context.ActionDescriptor.DisplayName}");
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();
            Console.WriteLine($"✅ Completed Action: {context.ActionDescriptor.DisplayName} in {_stopwatch.ElapsedMilliseconds} ms");
        }   

    }
}
