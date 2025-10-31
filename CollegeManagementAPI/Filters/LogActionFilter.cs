using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace CollegeManagementAPI.Filters
{
    public class LogActionFilter : IActionFilter
    {
        private Stopwatch _stopwatch;

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();

            var httpContext = context.HttpContext;
            var request = httpContext.Request;

            Console.WriteLine("==========Action Filter EXECUTING START ==========");
            Console.WriteLine($"Controller: {context.Controller.GetType().Name}");
            Console.WriteLine($"Action: {context.ActionDescriptor.RouteValues["action"]}");
            Console.WriteLine($"Method: {request.Method}");
            Console.WriteLine($"Path: {request.Path}");
            Console.WriteLine($"Action: {context.ActionArguments}");

            // Log action arguments (body/query)
            if (context.ActionArguments.Any())
            {
                Console.WriteLine("Parameters:");
                foreach (var arg in context.ActionArguments)
                {
                    Console.WriteLine($"   {arg.Key}: {JsonSerializer.Serialize(arg.Value)}");
                }
            }

            Console.WriteLine("================ACITON FILTER EXECUTING END===================");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();

            Console.WriteLine("==========Action Filter EXECUTED START ==========");
            Console.WriteLine($"Completed Action: {context.ActionDescriptor.DisplayName}");
            Console.WriteLine($"Duration: {_stopwatch.ElapsedMilliseconds} ms");

            if (context.Result is ObjectResult result)
            {
                Console.WriteLine($"Status Code: {result.StatusCode}");
                Console.WriteLine($"Response Type: {result.Value?.GetType().Name}");
                Console.WriteLine($"Response: {JsonSerializer.Serialize(result.Value)}");
                Console.WriteLine("Result Type: " + context.Result?.GetType().Name);
            }

            if (context.Exception != null)
            {
                Console.WriteLine("❌ Exception: " + context.Exception.Message);
            }

            Console.WriteLine("==========Action Filter EXECUTED END ==========\n");

        }
    }
}
