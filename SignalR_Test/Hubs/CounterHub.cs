using Microsoft.AspNetCore.SignalR;
using SignalR_Test.Models; // must match the DI registration

namespace SignalR_Test.Hubs;

public class CounterHub : Hub
{
    private readonly CounterState _state;
    public CounterHub(CounterState state) => _state = state;

    public async Task GetCurrent()
    {
        try
        {
            await Clients.Caller.SendAsync("CounterUpdated", _state.Value);
        }
        catch (Exception ex)
        {
            Console.WriteLine("GetCurrent threw: " + ex);
            throw;
        }
    }

    public async Task Increment()
    {
        var newVal = _state.Increment();
        await Clients.All.SendAsync("CounterUpdated", newVal);
    }
}
