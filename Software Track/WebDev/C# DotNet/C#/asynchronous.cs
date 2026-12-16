async Task<string> Connect()
{
    await Task.Delay(1000);

    return "Connection Successful";
}

async Task<string> GetID()
{
    await Task.Delay(2000);

    return "ID Extracted";
}


string val = await Connect();
Console.WriteLine(val);


Task<string> task1 = Connect();
Task<string> task2 = GetID();

await Task.WhenAll(task1, task2);

Console.WriteLine(task1);
Console.WriteLine(task2);


async Task ProcessAsync(CancellationToken token)
{
    for(int i = 0; i < 10; i++)
    {
        token.ThrowIfCancellationRequested();
        await Task.Delay(500, token);
    }
}

using CancellationTokenSource cts = new();

cts.CancelAfter(2000);

try
{
    await ProcessAsync(cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("operation Cancelled");
}