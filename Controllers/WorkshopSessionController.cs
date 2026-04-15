using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using EquityYouthApp.Data;

[ApiController]
[Route("api/workshop-sessions")]
public class WorkshopSessionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public WorkshopSessionsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var sessions = await _context.WorkshopSessions
            .Include(ws => ws.EntrepreneurWorkshopSessions)
                .ThenInclude(ews => ews.Entrepreneur)
            .OrderBy(ws => ws.SessionOrder)
            .ToListAsync();

        var result = sessions
            .GroupBy(ws => ws.WorkshopId)
            .SelectMany(group => group
                .OrderBy(ws => ws.SessionOrder)
                .Select((ws, index) => new
                {
                    ws.WorkshopSessionId,
                    ws.WorkshopId,
                    SessionName = $"Session {index + 1}",
                    ws.StartDate,
                    ws.EndDate,
                    ws.StartTime,
                    ws.EndTime,
                    ws.Location,

                    Entrepreneurs = ws.EntrepreneurWorkshopSessions.Select(ews => new
                    {
                        ews.Entrepreneur.EntrepreneurId,
                        ews.Entrepreneur.FirstName,
                        ews.Entrepreneur.LastName,
                        ews.Entrepreneur.MiddleName,
                        ews.Entrepreneur.PhoneNumber,
                        ews.Entrepreneur.EmailEntrepreneur
                    }).ToList()
                })
            )
            .ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(Guid id)
    {
        // Récupérer la session avec ses participants + entrepreneurs
        var ws = await _context.WorkshopSessions
            .Include(w => w.EntrepreneurWorkshopSessions)
                .ThenInclude(ews => ews.Entrepreneur)
            .FirstOrDefaultAsync(w => w.WorkshopSessionId == id);

        if (ws == null) return NotFound();

        // Récupérer toutes les sessions du même workshop
        var sessions = await _context.WorkshopSessions
            .Where(w => w.WorkshopId == ws.WorkshopId)
            .OrderBy(w => w.SessionOrder)
            .ToListAsync();

        var index = sessions.FindIndex(s => s.WorkshopSessionId == id);

        var result = new
        {
            ws.WorkshopSessionId,
            ws.WorkshopId,
            SessionName = $"Session {index + 1}",
            ws.StartDate,
            ws.EndDate,
            ws.StartTime,
            ws.EndTime,
            ws.Location,

            Entrepreneurs = ws.EntrepreneurWorkshopSessions.Select(ews => new
            {
                ews.Entrepreneur.EntrepreneurId,
                ews.Entrepreneur.FirstName,
                ews.Entrepreneur.LastName,
                ews.Entrepreneur.MiddleName,
                ews.Entrepreneur.PhoneNumber,
                ews.Entrepreneur.EmailEntrepreneur
            }).ToList()
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<WorkshopSessionDto>> Create([FromBody] WorkshopSessionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier que le Workshop existe
        var workshopExists = await _context.Workshops
            .AnyAsync(w => w.WorkshopId == dto.WorkshopId);

        if (!workshopExists)
            return BadRequest($"Workshop with ID {dto.WorkshopId} does not exist.");

        // Créer la session
        var session = new WorkshopSession
        {
            WorkshopId = dto.WorkshopId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Location = dto.Location,
            CreatedAt = DateTime.UtcNow
        };

        _context.WorkshopSessions.Add(session);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = session.WorkshopSessionId },
            dto
        );
    }
}