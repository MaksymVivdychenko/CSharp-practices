using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PremiumReportGenerator.Filters;

[AttributeUsage(AttributeTargets.Method)]
public class MaintenanceModeAttribute : Attribute, IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        context.HttpContext.Request.Query.TryGetValue("maintenance", out var maintenanceQuery);
        var maintenance = maintenanceQuery.FirstOrDefault();
        if (maintenance is not null && maintenance.Equals("true", StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new ContentResult
            {
                StatusCode = 503,
                Content = "System is undergoing maintenance."
            };
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}