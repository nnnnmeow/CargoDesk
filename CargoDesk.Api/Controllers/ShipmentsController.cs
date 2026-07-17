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
    public async Task<IActionResult> GetAll()
    {
        var shipments = await _db.Shipments
            .Include(s => s.Client)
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
}