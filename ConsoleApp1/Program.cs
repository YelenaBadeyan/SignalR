using Microsoft.AspNetCore.SignalR.Client;

var serverUrl = "http://localhost:5073/hubs/counter"; // use EXACT scheme+port your MVC prints

var connection = new HubConnectionBuilder()
    .WithUrl(serverUrl)
    .WithAutomaticReconnect()
    .Build();

connection.On<int>("CounterUpdated", n =>
{
    Console.WriteLine($"[Update] Counter = {n}");
});

connection.Closed += ex => { Console.WriteLine("Closed: " + ex); return Task.CompletedTask; };
connection.Reconnecting += ex => { Console.WriteLine("Reconnecting: " + ex); return Task.CompletedTask; };
connection.Reconnected += id => { Console.WriteLine("Reconnected: " + id); return Task.CompletedTask; };

try
{
    await connection.StartAsync();
    Console.WriteLine("Connected to " + serverUrl);

    await connection.InvokeAsync("GetCurrent"); // MUST exist exactly as defined in CounterHub
    Console.WriteLine("Press 'i' to increment, 'q' to quit.");
}
catch (Exception ex)
{
    Console.WriteLine("Start/Invoke failed:\n" + ex);
    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
    return;
}

while (true)
{
    var key = Console.ReadKey(true).Key;
    if (key == ConsoleKey.Q) break;
    if (key == ConsoleKey.I)
    {
        try { await connection.InvokeAsync("Increment"); }
        catch (Exception ex) { Console.WriteLine("Increment error:\n" + ex); }
    }
}

await connection.DisposeAsync();
