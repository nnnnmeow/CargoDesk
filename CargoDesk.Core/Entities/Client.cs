namespace CargoDesk.Core.Entities;

public class Client
{
    private int Id;
    private string Name;
    private string Email;
    private string? Phone;
    private List<Shipment> Shipments;
}