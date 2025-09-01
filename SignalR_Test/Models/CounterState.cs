namespace SignalR_Test.Models;
using System.Threading;
public class CounterState
{
    private int _value;
    public int Increment() => Interlocked.Increment(ref _value);
    public int Value => Volatile.Read(ref _value);
    public void Reset() => Interlocked.Exchange(ref _value, 0);
}
