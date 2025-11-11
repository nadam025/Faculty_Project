using Microsoft.AspNetCore.Mvc.Filters;

namespace Lab1.Filters
{
    public class CheckDepartmentActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Log before action executes
            var controllerName = context.RouteData.Values["controller"];
            var actionName = context.RouteData.Values["action"];

            Console.WriteLine($"[Action Filter] Executing: {controllerName}/{actionName}");

            base.OnActionExecuting(context);
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            // Log after action executes
            var controllerName = context.RouteData.Values["controller"];
            var actionName = context.RouteData.Values["action"];

            Console.WriteLine($"[Action Filter] Executed: {controllerName}/{actionName}");

            base.OnActionExecuted(context);
        }
    }
}