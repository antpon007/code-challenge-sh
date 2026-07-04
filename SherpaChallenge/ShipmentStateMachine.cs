using System;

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
    /// <summary>
    /// Creates a new shipment state machine with an initial state of <see cref="ShipmentState.Pending"/>.
    /// </summary>
    public ShipmentStateMachine()
    {
    }

    /// <summary>
    /// Gets the current state of the shipment.
    /// </summary>
    public ShipmentState Current;

    /// <summary>
    /// Attempts to transition the shipment to the specified state.
    /// The transition succeeds only if <paramref name="to"/> is a valid next state
    /// from the current state, and no other thread has changed the state concurrently.
    /// </summary>
    /// <param name="to">The desired target state.</param>
    /// <returns>True if the transition succeeded; false if it was invalid or lost a race.</returns>
    public bool TryTransition(ShipmentState to)
    {
        throw new NotImplementedException();
    }
}
