using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace CollegeManagementAPI.Filters
{
    public class ResponseLoggingResultFilter : IResultFilter
    {
        private Stopwatch _stopwatch;

        public void OnResultExecuting(ResultExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
            Console.WriteLine("========== RESULT FILTER EXECUTING START ==========");
            Console.WriteLine($"Action: {context.ActionDescriptor.DisplayName}");
            Console.WriteLine($"Result Type: {context.Result.GetType().Name}");
            Console.WriteLine("========== RESULT FILTER EXECUTING END ==========");

        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            _stopwatch.Stop();
            Console.WriteLine("========== RESULT FILTER EXECUTED START ==========");

            Console.WriteLine($"Rendering Time: {_stopwatch.ElapsedMilliseconds} ms");

            if (context.Result is ObjectResult objectResult)
            {
                Console.WriteLine($"Status: {objectResult.StatusCode ?? 200}");
                Console.WriteLine($"Response: {JsonSerializer.Serialize(objectResult.Value)}");
            }

            if (context.Exception != null)
            {
                Console.WriteLine($"Exception: {context.Exception.Message}");
            }

            Console.WriteLine("========== RESULT FILTER EXECUTED END ==========\n");
        }
    }
}
