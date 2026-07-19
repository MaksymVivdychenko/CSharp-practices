using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PremiumReportGenerator.Filters;

[AttributeUsage(AttributeTargets.Method)]
public class HandlerReportErrorAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is InvalidOperationException)
        {
            context.Result = new ContentResult()
            {
                StatusCode = 422,
                Content = JsonSerializer.Serialize(new
                {
                    error = "Report generation failed",
                    detail = context.Exception.Message,
                }),
                ContentType = "application/json",
            };
            context.ExceptionHandled = true;
        }
    }
}