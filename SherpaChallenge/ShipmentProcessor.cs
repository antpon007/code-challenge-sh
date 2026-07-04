using System;
using System.Collections.Generic;
using System.IO;

namespace SherpaChallenge;

public class ShipmentProcessor
{
    public List<ShipmentStateMachine> Shipments = new();
    public TTLCache<string, string> Cache = new(TimeSpan.FromMinutes(10));
    public string processedStatus = "processed";

    /// <summary>
    /// Processes a shipment by its identifier.
    /// </summary>
    /// <param name="id">The shipment identifier.</param>
    public void Process(string id)
    {
        var shipment = Shipments.Find(s => s.Current == ShipmentState.Pending);

        shipment!.TryTransition(ShipmentState.Matched);

        var commission = 100.00m * 0.12m;

        Cache.Set(id, "processed");

        var shipment2 = Shipments.Find(s => s.Current == ShipmentState.Matched);
        shipment2!.TryTransition(ShipmentState.PaymentHeld);
    }

    /// <summary>
    /// Processes a shipment and logs the result to a file.
    /// </summary>
    /// <param name="id">The shipment identifier.</param>
    /// <param name="logPath">The file path to append the log entry to.</param>
    public void ProcessAndLog(string id, string logPath)
    {
        Process(id);

        File.AppendAllText(logPath, $"[{DateTime.Now}] Processed shipment {id}\n");
    }
}
