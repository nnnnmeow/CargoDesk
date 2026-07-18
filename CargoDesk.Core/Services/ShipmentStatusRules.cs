using CargoDesk.Core.Enums;

namespace CargoDesk.Core.Services;

public class ShipmentStatusRules
{
    public static bool CanTransition(ShipmentStatus from, ShipmentStatus to)
    {
        if (from == ShipmentStatus.Delivered || from == to)
            return false;

        var allowedChange = new Dictionary<ShipmentStatus, List<ShipmentStatus>>
        {
            { ShipmentStatus.Created, new List<ShipmentStatus>{ ShipmentStatus.Booked, ShipmentStatus.Delayed }},
            { ShipmentStatus.Booked, new List<ShipmentStatus>{ ShipmentStatus.InTransit, ShipmentStatus.Delayed }},
            { ShipmentStatus.InTransit, new List<ShipmentStatus> { ShipmentStatus.Delivered, ShipmentStatus.Delayed }},
            { ShipmentStatus.Delayed, new List<ShipmentStatus> { ShipmentStatus.InTransit, ShipmentStatus.Delivered, ShipmentStatus.Booked }}
        };
        
        if (allowedChange[from].Contains(to))  return true;
        return false;
    }
}