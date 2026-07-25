var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/aggregate", async (CancellationToken ct, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("Starting db 1");
        await Task.Delay(3000, ct);
        logger.LogInformation("Starting db 2");
        await Task.Delay(3000, ct);
        logger.LogInformation("Starting db 3");
        await Task.Delay(3000, ct);
    }
    catch (OperationCanceledException e)
    {
        logger.LogInformation("User stopped the operation");
        throw;
    }
});

app.Run();