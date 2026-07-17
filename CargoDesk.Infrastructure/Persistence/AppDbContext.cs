using CargoDesk.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoDesk.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        
    }
    
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<StatusHistory> StatusHistories => Set<StatusHistory>();
}