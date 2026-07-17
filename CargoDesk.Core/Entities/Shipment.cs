using CargoDesk.Core.Enums;

namespace CargoDesk.Core.Entities;

public class Shipment
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string CargoDescription { get; set; } = string.Empty;

    public ShipmentStatus CurrentStatus { get; set; } = ShipmentStatus.Created;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<StatusHistory> History { get; set; } = [];
}