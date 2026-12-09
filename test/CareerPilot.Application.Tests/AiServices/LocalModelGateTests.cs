using System;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using Shouldly;
using Xunit;

namespace CareerPilot.AiServices;

public class LocalModelGateTests
{
    [Fact]
    public async Task A_second_caller_waits_until_the_first_leaves()
    {
        var gate = new LocalModelGate();
        var first = await gate.EnterAsync();

        var second = gate.EnterAsync();
        second.IsCompleted.ShouldBeFalse();

        await first.DisposeAsync();
        await using var entered = await second.WaitAsync(TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task Disposing_a_slot_twice_releases_once()
    {
        var gate = new LocalModelGate();
        var slot = await gate.EnterAsync();
        await slot.DisposeAsync();
        await slot.DisposeAsync();

        await using var first = await gate.EnterAsync().WaitAsync(TimeSpan.FromSeconds(1));
        gate.EnterAsync().IsCompleted.ShouldBeFalse();
    }
}
