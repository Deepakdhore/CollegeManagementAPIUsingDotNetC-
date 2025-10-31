using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;
namespace CollegeManagementAPI.Filters
{
    public class RequestTimingResourceFilter : IResourceFilter
    {
        private Stopwatch _stopwatch;

        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();

            var request = context.HttpContext.Request;
            Console.WriteLine("========== RESOURCE FILTER EXECUTING START ==========");
            Console.WriteLine($"Method: {request.Method}");
            Console.WriteLine($"Path: {request.Path}");
            Console.WriteLine($"Query: {request.QueryString}");
            Console.WriteLine($"Headers: {string.Join(", ", request.Headers.Select(h => $"{h.Key}={h.Value}"))}");
            Console.WriteLine("========== RESOURCE FILTER EXECUTING END ==========");

        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
            _stopwatch.Stop();
            Console.WriteLine("========== RESOURCE FILTER EXECUTED START ==========");

            Console.WriteLine($"Total Request Time: {_stopwatch.ElapsedMilliseconds} ms");
            Console.WriteLine($"Resource Executed: {context.ActionDescriptor.DisplayName}");
            Console.WriteLine("========== RESOURCE FILTER EXECUTED END ==========\n");

        }
    }
}
