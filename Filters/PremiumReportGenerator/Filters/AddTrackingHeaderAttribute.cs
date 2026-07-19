using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PremiumReportGenerator.Filters;

[AttributeUsage(AttributeTargets.Method)]
public class AddTrackingHeaderAttribute : ResultFilterAttribute
{
    public override void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is OkObjectResult okResult)
        {
            context.HttpContext.Response.Headers.Append("X-Tracking-Id", Guid.NewGuid().ToString());
        }
        base.OnResultExecuting(context);
    }
}