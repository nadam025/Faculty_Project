using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Lab1.Filters
{
    public class DepartmentExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            // Log the exception
            Console.WriteLine($"[Exception Filter] Error in Department: {context.Exception.Message}");

            // Create error view result
            var result = new ViewResult
            {
                ViewName = "Error",
                ViewData = new ViewDataDictionary(
                    new EmptyModelMetadataProvider(),
                    new ModelStateDictionary())
                {
                    Model = new
                    {
                        Message = "An error occurred in the Department module.",
                        Details = context.Exception.Message
                    }
                }
            };

            context.Result = result;
            context.ExceptionHandled = true;

            base.OnException(context);
        }
    }
}