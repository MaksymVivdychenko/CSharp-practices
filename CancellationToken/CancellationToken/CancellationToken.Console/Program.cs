using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
var task1 = FetchDataAsync(1, 2000, cts.Token);
var task2 = FetchDataAsync(2, 4000, cts.Token);
var task3 = FetchDataAsync(3, 7000, cts.Token);

var results = await Task.WhenAll(task1, task2, task3);
foreach (var result in results)
{
    Console.WriteLine(result);   
}

return 0;

async Task<string> FetchDataAsync(int serverId, int delayMs, CancellationToken ct)
{
    if (!ct.IsCancellationRequested)
    {
        try
        {
            await Task.Delay(delayMs, ct);
            return "Server " + serverId + " completed task";
        }
        catch (OperationCanceledException e)
        {
            return "Server " + serverId + " cancelled the operation";
        }
    }
        
    return "Server " + serverId + " cancelled the operation";
}