using System;
using System.Collections.Generic;

namespace SherpaChallenge;

/// <summary>
/// Represents the possible states in a Sherpa shipment lifecycle.
/// </summary>
public enum ShipmentState
{
    Pending,
    Matched,
    PaymentHeld,
    InTransit,
    Delivered,
    Disputed,
    Cancelled
}

public class ShipmentStateMachine
{
    private static readonly Dictionary<ShipmentState, ShipmentState[]> _transitions = new()
    {
        { ShipmentState.Pending,     new[] { ShipmentState.Matched, ShipmentState.Cancelled } },
        { ShipmentState.Matched,     new[] { ShipmentState.PaymentHeld, ShipmentState.Cancelled } },
        { ShipmentState.PaymentHeld, new[] { ShipmentState.InTransit } },
        { ShipmentState.InTransit,   new[] { ShipmentState.Delivered, ShipmentState.Disputed } },
        { ShipmentState.Delivered,   Array.Empty<ShipmentState>() },
        { ShipmentState.Disputed,    Array.Empty<ShipmentState>() },
        { ShipmentState.Cancelled,   Array.Empty<ShipmentState>() },
    };

    private readonly object _lock = new();

    /// <summary>
    /// Gets the current state of the shipment.
    /// </summary>
    public ShipmentState Current { get; private set; }

    /// <summary>
    /// Creates a new shipment state machine with an initial state of <see cref="ShipmentState.Pending"/>.
    /// </summary>
    public ShipmentStateMachine()
    {
        Current = ShipmentState.Pending;
    }


    /// <summary>
    /// Attempts to transition the shipment to the specified state.
    /// The transition succeeds only if <paramref name="to"/> is a valid next state
    /// from the current state, and no other thread has changed the state concurrently.
    /// </summary>
    /// <param name="to">The desired target state.</param>
    /// <returns>True if the transition succeeded; false if it was invalid or lost a race.</returns>
    public bool TryTransition(ShipmentState to)
    {
        lock (_lock)
        {
            if (!Array.Exists(_transitions[Current], s => s == to))
                return false;

            Current = to;
            return true;
        }
    }
}
