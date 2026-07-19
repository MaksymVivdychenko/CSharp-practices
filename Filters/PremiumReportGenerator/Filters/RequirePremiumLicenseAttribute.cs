using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PremiumReportGenerator.Filters;

[AttributeUsage(AttributeTargets.Method)]
public class RequirePremiumLicenseAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.HttpContext.Request.Headers.TryGetValue("X-License-Key", out var licenseKey))
        {
            if (licenseKey.FirstOrDefault() == "PRO-123")
            {
                base.OnActionExecuting(context);
                return;
            }
        };
        context.Result = new ContentResult()
        {
            StatusCode = 403,
            Content = "Invalid or missing premium license",
        };
    }
}