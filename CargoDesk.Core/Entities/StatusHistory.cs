using CargoDesk.Core.Enums;

namespace CargoDesk.Core.Entities;

public class StatusHistory
{
    public int Id { get; set; }
    public int ShipmentId { get; set; }
    public Shipment Shipment { get; set; } = null!;

    public ShipmentStatus CurrentStatus { get; set; }
    public ShipmentStatus? PreviousStatus { get; set; }
    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}