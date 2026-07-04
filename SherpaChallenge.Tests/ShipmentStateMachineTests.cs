using Xunit;

namespace SherpaChallenge.Tests;

/// <summary>
/// Unit tests for <see cref="ShipmentStateMachine"/>.
/// </summary>
public class ShipmentStateMachineTests
{
    [Fact]
    public void InitialState_IsPending()
    {
        var sm = new ShipmentStateMachine();

        Assert.Equal(ShipmentState.Pending, sm.Current);
    }

    [Fact]
    public void TryTransition_Pending_To_Matched_ReturnsTrue()
    {
        var sm = new ShipmentStateMachine();

        var result = sm.TryTransition(ShipmentState.Matched);

        Assert.True(result);
        Assert.Equal(ShipmentState.Matched, sm.Current);
    }

    [Fact]
    public void TryTransition_Matched_To_PaymentHeld_ReturnsTrue()
    {
        var sm = new ShipmentStateMachine();
        sm.TryTransition(ShipmentState.Matched);

        var result = sm.TryTransition(ShipmentState.PaymentHeld);

        Assert.True(result);
        Assert.Equal(ShipmentState.PaymentHeld, sm.Current);
    }

    [Fact]
    public void TryTransition_PaymentHeld_To_InTransit_ReturnsTrue()
    {
        var sm = new ShipmentStateMachine();
        sm.TryTransition(ShipmentState.Matched);
        sm.TryTransition(ShipmentState.PaymentHeld);

        var result = sm.TryTransition(ShipmentState.InTransit);

        Assert.True(result);
        Assert.Equal(ShipmentState.InTransit, sm.Current);
    }

    [Fact]
    public void TryTransition_InTransit_To_Delivered_ReturnsTrue()
    {
        var sm = new ShipmentStateMachine();
        sm.TryTransition(ShipmentState.Matched);
        sm.TryTransition(ShipmentState.PaymentHeld);
        sm.TryTransition(ShipmentState.InTransit);

        var result = sm.TryTransition(ShipmentState.Delivered);

        Assert.True(result);
        Assert.Equal(ShipmentState.Delivered, sm.Current);
    }

    [Fact]
    public void TryTransition_InTransit_To_Disputed_ReturnsTrue()
    {
        var sm = new ShipmentStateMachine();
        sm.TryTransition(ShipmentState.Matched);
        sm.TryTransition(ShipmentState.PaymentHeld);
        sm.TryTransition(ShipmentState.InTransit);

        var result = sm.TryTransition(ShipmentState.Disputed);

        Assert.True(result);
        Assert.Equal(ShipmentState.Disputed, sm.Current);
    }

    [Fact]
    public void TryTransition_Pending_To_Cancelled_ReturnsTrue()
    {
        var sm = new ShipmentStateMachine();

        var result = sm.TryTransition(ShipmentState.Cancelled);

        Assert.True(result);
        Assert.Equal(ShipmentState.Cancelled, sm.Current);
    }

    [Fact]
    public void TryTransition_Matched_To_Cancelled_ReturnsTrue()
    {
        var sm = new ShipmentStateMachine();
        sm.TryTransition(ShipmentState.Matched);

        var result = sm.TryTransition(ShipmentState.Cancelled);

        Assert.True(result);
        Assert.Equal(ShipmentState.Cancelled, sm.Current);
    }

    [Fact]
    public void TryTransition_Invalid_ReturnsFalse_AndStateUnchanged()
    {
        var sm = new ShipmentStateMachine();

        var result = sm.TryTransition(ShipmentState.Delivered);

        Assert.False(result);
        Assert.Equal(ShipmentState.Pending, sm.Current);
    }
}
