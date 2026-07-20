using CargoDesk.Core.Entities;
using CargoDesk.Core.Enums;
using CargoDesk.Core.Services;
using CargoDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargoDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ShipmentsController(AppDbContext db)
    {
        _db = db;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ShipmentStatus? status = null,
        [FromQuery] int? clientId = null,
        [FromQuery] string? search = null
        )
    {
        var query = _db.Shipments
            .Include(s => s.Client)
            .AsQueryable();
        
        if (status is not null)
            query = query.Where(s => s.CurrentStatus == status);
        
        if (clientId is not null)
            query = query.Where(s => s.ClientId == clientId);
        
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s =>
                s.Origin.Contains(search) ||
                s.Destination.Contains(search) ||
                s.CargoDescription.Contains(search));
        
        var shipments = await query
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new
            {
                s.Id,
                ClientName = s.Client.Name,
                s.Origin,
                s.Destination,
                s.CargoDescription,
                Status = s.CurrentStatus.ToString(),
                s.CreatedAt
            })
            .ToListAsync();

        return Ok(shipments);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetId(int id)
    {
        var shipment = await _db.Shipments
            .Include(s => s.Client)
            .Include(s => s.History)
            .Where(s => s.Id == id)
            .Select(s => new
            {
                s.Id,
                ClientName = s.Client.Name,
                s.Origin,
                s.Destination,
                s.CargoDescription,
                Status = s.CurrentStatus.ToString(),
                s.CreatedAt,
                History = s.History
                    .OrderBy(h => h.ChangedAt)
                    .Select(h => new
                    {
                        h.PreviousStatus,
                        h.NewStatus,
                        h.Note,
                        h.ChangedAt
                    })
                    .ToList()
                
            })
            .SingleOrDefaultAsync();
        
        if (shipment is null)
            return NotFound();
        
        return Ok(shipment);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateShipmentRequest request)
    {
        if (!await _db.Clients.AnyAsync(c => c.Id == request.ClientId))
            return NotFound("Client not found");
        
        var shipment = new Shipment
        {
            ClientId = request.ClientId,
            Origin = request.Origin,
            Destination = request.Destination,
            CargoDescription = request.CargoDescription,
            CurrentStatus = ShipmentStatus.Created,
            CreatedAt = DateTime.Now,
        };
        _db.Shipments.Add(shipment);
        
        await _db.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetId), new { id = shipment.Id }, new { id = shipment.Id });
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus([FromRoute] int id, [FromBody] UpdateStatusRequest request)
    {
        var shipment = await _db.Shipments.FindAsync(id);
        if (shipment is null)
            return NotFound("Shipment not found");
        
        var status = shipment.CurrentStatus;
        
        if (!ShipmentStatusRules.CanTransition(status, request.Status)) return BadRequest("Invalid status transition");
        
        shipment.CurrentStatus = request.Status;
        shipment.History.Add( new StatusHistory
        {
            Shipment = shipment,
            NewStatus = request.Status,
            PreviousStatus = status,
            Note = request.Note,
            ChangedAt = DateTime.UtcNow
        });
        
        await _db.SaveChangesAsync();
        
        return Ok(new
        {
            shipment.Id,
            Status = shipment.CurrentStatus.ToString()
        });
    }
}

public record CreateShipmentRequest
{
    public int ClientId { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string CargoDescription { get; set; } = string.Empty;
}

public record UpdateStatusRequest
{
    public ShipmentStatus Status { get; set; }
    public string? Note { get; set; }
}