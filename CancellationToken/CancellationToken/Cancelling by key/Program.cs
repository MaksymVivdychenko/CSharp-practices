using System.Globalization;

var cts = new CancellationTokenSource();

_ = Task.Run(() =>
{
    Console.WriteLine("Press C to cancel the operation");
    var c = Console.ReadKey();
    if (c.Key == ConsoleKey.C)
    {
        cts.Cancel();
    }
});

await InfinityTask(cts.Token);

async Task InfinityTask(CancellationToken ct)
{
    while (!ct.IsCancellationRequested)
    {
        try
        {
            await Task.Delay(1000, ct);
        }
        catch (OperationCanceledException e)
        {
            Console.WriteLine("Operation is cancelled");
        }
    }
}