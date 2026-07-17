using CargoDesk.Core.Enums;

namespace CargoDesk.Core.Entities;

public class Shipment
{
    private int Id;
    private int ClientId;
    private Client CLient;
    private string Origin;
    private string Destination;
    private String CargoDescription;
    private ShipmentStatus CurrentStatus;
    private DateTime CreatedAt;
    private List<StatusHistory> History;
}