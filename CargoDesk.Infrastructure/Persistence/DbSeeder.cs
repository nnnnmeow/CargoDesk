using CargoDesk.Core.Entities;
using CargoDesk.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace CargoDesk.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Clients.AnyAsync()) return;

        var clients = new List<Client>
        {
            new Client
            {
                Name = "ABC Logistics", 
                Email = "abc@gmail.com",
                Shipments =
                {
                    new Shipment
                    {
                        Origin = "Stockholm",
                        Destination = "Warszawa",
                        CargoDescription = "Furniture",
                        CurrentStatus = ShipmentStatus.InTransit,
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        History =
                        {
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.Created,
                                NewStatus = ShipmentStatus.Booked,
                                Note = "Carrier assigned",
                                ChangedAt = DateTime.UtcNow.AddDays(-3)
                            },
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.Booked,
                                NewStatus = ShipmentStatus.InTransit,
                                Note = "Left warehouse",
                                ChangedAt = DateTime.UtcNow.AddDays(-1)
                            },
                        }
                    },
                    new Shipment
                    {
                        Origin = "Norfolk",
                        Destination = "Gdańsk",
                        CargoDescription = "Electronics",
                        CurrentStatus = ShipmentStatus.Delivered,
                        CreatedAt = DateTime.UtcNow.AddDays(-6),
                        History =
                        {
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.Created,
                                NewStatus = ShipmentStatus.Booked,
                                Note = "Carrier assigned",
                                ChangedAt = DateTime.UtcNow.AddDays(-5)
                            },
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.Booked,
                                NewStatus = ShipmentStatus.InTransit,
                                Note = "Left warehouse",
                                ChangedAt = DateTime.UtcNow.AddDays(-3)
                            },
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.InTransit,
                                NewStatus = ShipmentStatus.Delivered,
                                Note = "Arrived",
                                ChangedAt = DateTime.UtcNow.AddDays(-2)
                            }
                        }
                    },
                }
            },
            new Client
            {
                Name = "Baltic Freight",
                Email = "ops@balticfreight.pl",
                Phone = "+48 500 100 200",
                Shipments =
                {
                    new Shipment
                    {
                        Origin = "Gdynia",
                        Destination = "Berlin",
                        CargoDescription = "Auto parts",
                        CurrentStatus = ShipmentStatus.Booked,
                        CreatedAt = DateTime.UtcNow.AddDays(-3),
                        History =
                        {
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.Created,
                                NewStatus = ShipmentStatus.Booked,
                                Note = "Booking confirmed",
                                ChangedAt = DateTime.UtcNow.AddDays(-1)
                            }
                        }
                    },
                    new Shipment
                    {
                        Origin = "Rotterdam",
                        Destination = "Łódź",
                        CargoDescription = "Textiles",
                        CurrentStatus = ShipmentStatus.Delayed,
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        History =
                        {
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.Created,
                                NewStatus = ShipmentStatus.Booked,
                                Note = "Carrier assigned",
                                ChangedAt = DateTime.UtcNow.AddDays(-4)
                            },
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.Booked,
                                NewStatus = ShipmentStatus.InTransit,
                                Note = "Departed port",
                                ChangedAt = DateTime.UtcNow.AddDays(-2)
                            },
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.InTransit,
                                NewStatus = ShipmentStatus.Delayed,
                                Note = "Traffic jam near border",
                                ChangedAt = DateTime.UtcNow.AddHours(-6)
                            }
                        }
                    }
                }
            },
            new Client
            {
                Name = "Nordic Trade Sp. z o.o.",
                Email = "contact@nordictrade.eu",
                Shipments =
                {
                    new Shipment
                    {
                        Origin = "Oslo",
                        Destination = "Poznań",
                        CargoDescription = "Paper rolls",
                        CurrentStatus = ShipmentStatus.Created
                    },
                    new Shipment
                    {
                        Origin = "Helsinki",
                        Destination = "Kraków",
                        CargoDescription = "Machinery parts",
                        CurrentStatus = ShipmentStatus.InTransit,
                        CreatedAt = DateTime.UtcNow.AddDays(-4),
                        History =
                        {
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.Created,
                                NewStatus = ShipmentStatus.Booked,
                                Note = "Documents approved",
                                ChangedAt = DateTime.UtcNow.AddDays(-3)
                            },
                            new StatusHistory
                            {
                                PreviousStatus = ShipmentStatus.Booked,
                                NewStatus = ShipmentStatus.InTransit,
                                Note = "Loaded on truck",
                                ChangedAt = DateTime.UtcNow.AddDays(-1)
                            }
                        }
                    }
                }
            }
            
        };
        
        context.Clients.AddRange(clients);
        
        await context.SaveChangesAsync();
    }
}