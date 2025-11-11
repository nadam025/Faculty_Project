using Microsoft.AspNetCore.Mvc.Filters;

namespace Lab1.Filters
{
    public class AddHeaderResultFilter : ResultFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            // Add custom header before result executes
            context.HttpContext.Response.Headers.Add(
                "X-Custom-Header",
                "This is a key from result filter");

            Console.WriteLine("[Result Filter] Added custom header to response");

            base.OnResultExecuting(context);
        }

        public override void OnResultExecuted(ResultExecutedContext context)
        {
            Console.WriteLine("[Result Filter] Result executed successfully");
            base.OnResultExecuted(context);
        }
    }
}