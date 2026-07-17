using CargoDesk.Core.Enums;

namespace CargoDesk.Core.Entities;

public class StatusHistory
{
    private int Id;
    private int ShipmentId;
    private Shipment Shipment;
    private ShipmentStatus CurrentStatus;
    private ShipmentStatus? PreviousStatus;
    private String? Note;
    private DateTime ChangedAt;
}