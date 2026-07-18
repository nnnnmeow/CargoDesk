using CargoDesk.Core.Enums;
using CargoDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargoDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    
    public ReportsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var shipments = await _db.Shipments
            .Where(s => s.CurrentStatus == ShipmentStatus.Booked || s.CurrentStatus == ShipmentStatus.InTransit)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new
            {
                s.Id,
                ClientName = s.Client.Name,
                s.Origin,
                s.Destination,
                Status = s.CurrentStatus.ToString(),
                DaysSinceCreated = (int)(DateTime.UtcNow - s.CreatedAt).TotalDays
            })
            .ToListAsync();
        
        return Ok(shipments);
    }
    
    [HttpGet("delayed")]
    public async Task<IActionResult> GetDelayed()
    {
        var shipments = await _db.Shipments
            .Where(s => s.CurrentStatus == ShipmentStatus.Delayed)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new
            {
                s.Id,
                ClientName = s.Client.Name,
                Route = s.Origin + " -> " + s.Destination,
                Status = s.CurrentStatus.ToString(),
                DelayedAt = s.History
                    .OrderByDescending(h => h.ChangedAt)
                    .Select(h => (DateTime?)h.ChangedAt)
                    .FirstOrDefault(),
                LastNote = s.History
                    .OrderByDescending(h => h.ChangedAt)
                    .Select(h => h.Note)
                    .FirstOrDefault()
            })
            .ToListAsync();
        
        return Ok(shipments);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var shipments = _db.Shipments.AsQueryable();

        var summary = new
        {
            created = await shipments.CountAsync(s => s.CurrentStatus == ShipmentStatus.Created),
            booked = await shipments.CountAsync(s => s.CurrentStatus == ShipmentStatus.Booked),
            inTransit = await shipments.CountAsync(s => s.CurrentStatus == ShipmentStatus.InTransit),
            delivered = await shipments.CountAsync(s => s.CurrentStatus == ShipmentStatus.Delivered),
            delayed = await shipments.CountAsync(s => s.CurrentStatus == ShipmentStatus.Delayed),
            total = await shipments.CountAsync()
        };

        return Ok(summary);
    }
}