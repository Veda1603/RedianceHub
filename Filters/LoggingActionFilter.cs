using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace RadianceHub.Filters
{
    public class LoggingActionFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            Debug.WriteLine("Action Started: " + context.ActionDescriptor.DisplayName);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            Debug.WriteLine("Action Ended: " + context.ActionDescriptor.DisplayName);
        }
    }
}