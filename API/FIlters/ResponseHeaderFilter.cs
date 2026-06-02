using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Filters;

public class ResponseHeaderFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context) { }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        context.HttpContext.Response.Headers.Append("X-App-Name", "CourseAPI-RSI");
    }
}