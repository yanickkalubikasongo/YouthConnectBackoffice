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

    // GET: api/workshop-sessions
    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        // Récupérer toutes les sessions avec leurs participants
        var sessions = await _context.WorkshopSessions
            .Include(ws => ws.EntrepreneurWorkshopSessions)
            .OrderBy(ws => ws.SessionOrder) // important pour l’ordre
            .ToListAsync();

        // Grouper par module et numéroter les sessions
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
                    Entrepreneurs = ws.EntrepreneurWorkshopSessions
                })
            )
            .ToList();

        return Ok(result);
    }

    // GET: api/workshop-sessions/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(Guid id)
    {
        // Récupérer la session avec ses participants
        var ws = await _context.WorkshopSessions
            .Include(w => w.EntrepreneurWorkshopSessions)
            .FirstOrDefaultAsync(w => w.WorkshopSessionId == id);

        if (ws == null) return NotFound();

        // Récupérer toutes les sessions du même module
        var sessions = await _context.WorkshopSessions
            .Where(w => w.WorkshopId == ws.WorkshopId)
            .OrderBy(w => w.SessionOrder) // ou StartDate si tu préfères
            .ToListAsync();

        // Trouver l’index de la session actuelle
        var index = sessions.FindIndex(s => s.WorkshopSessionId == id);

        // Construire le résultat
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
            Entrepreneurs = ws.EntrepreneurWorkshopSessions
        };

        return Ok(result);
    }

    // POST: api/workshop-sessions
    [HttpPost]
    public async Task<ActionResult<WorkshopSessionDto>> Create([FromBody] WorkshopSessionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier que le Workshop existe
        var moduleExists = await _context.Workshops
            .AnyAsync(wm => wm.WorkshopId == dto.WorkshopId);

        if (!moduleExists)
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

        // Retourne le DTO avec l'ID généré
        return CreatedAtAction(nameof(GetById), new { id = session.WorkshopSessionId }, dto);
    }
}