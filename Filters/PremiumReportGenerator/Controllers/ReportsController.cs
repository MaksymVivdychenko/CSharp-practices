using Microsoft.AspNetCore.Mvc;
using PremiumReportGenerator.Filters;

namespace PremiumReportGenerator.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    [HttpPost("generate")]
    [AddTrackingHeader]
    [HandlerReportError]
    [MaintenanceMode]
    [RequirePremiumLicense]
    public IActionResult GenerateReport([FromBody] string reportType)
    {
        if (reportType == "corrupted")
        {
            // This should trigger your Exception Filter
            throw new InvalidOperationException("The requested data source is corrupted.");
        }

        // If everything passes, return the success data
        return Ok(new { Message = "Report generated successfully!", Type = reportType });
    }
}