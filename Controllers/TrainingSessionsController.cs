using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using EquityYouthApp.Data;

[ApiController]
[Route("api/training-sessions")]
public class TrainingSessionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TrainingSessionsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/TrainingSessions
    // Retourne directement les modèles
    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var sessions = await _context.TrainingSessions
            .Include(ts => ts.EntrepreneurTrainingSessions)
            .OrderBy(ts => ts.SessionOrder) // important pour l’ordre
            .ToListAsync();

        var result = sessions
            .GroupBy(ts => ts.TrainingModuleId)
            .SelectMany(group => group
                .OrderBy(ts => ts.SessionOrder)
                .Select((ts, index) => new
                {
                    ts.TrainingSessionId,
                    ts.TrainingModuleId,
                    SessionName = $"Session {index + 1}",
                    ts.StartDate,
                    ts.EndDate,
                    ts.StartTime,
                    ts.EndTime,
                    ts.Location,
                    Entrepreneurs = ts.EntrepreneurTrainingSessions
                })
            )
            .ToList();

        return Ok(result);
    }

    // GET: api/TrainingSessions/{id}
    // Retourne directement le modèle
    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(Guid id)
    {
        var ts = await _context.TrainingSessions
            .Include(t => t.EntrepreneurTrainingSessions)
            .FirstOrDefaultAsync(t => t.TrainingSessionId == id);

        if (ts == null) return NotFound();

        // récupérer toutes les sessions du même module
        var sessions = await _context.TrainingSessions
            .Where(t => t.TrainingModuleId == ts.TrainingModuleId)
            .OrderBy(t => t.SessionOrder) // ou StartDate
            .ToListAsync();

        // trouver l’index de la session actuelle
        var index = sessions.FindIndex(s => s.TrainingSessionId == id);

        var result = new
        {
            ts.TrainingSessionId,
            ts.TrainingModuleId,
            SessionName = $"Session {index + 1}",
            ts.StartDate,
            ts.EndDate,
            ts.StartTime,
            ts.EndTime,
            ts.Location,
            Entrepreneurs = ts.EntrepreneurTrainingSessions
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<TrainingSessionDto>> Create([FromBody] TrainingSessionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier que le TrainingModule existe
        var moduleExists = await _context.TrainingModules
            .AnyAsync(tm => tm.TrainingModuleId == dto.TrainingModuleId);

        if (!moduleExists)
            return BadRequest($"Training module with ID {dto.TrainingModuleId} does not exist.");

        // Créer la session
        var session = new TrainingSession
        {
            TrainingModuleId = dto.TrainingModuleId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Location = dto.Location,
            CreatedAt = DateTime.UtcNow
        };

        _context.TrainingSessions.Add(session);
        await _context.SaveChangesAsync();

        // Mettre à jour le DTO avec l'ID généré
       // dto.CreatedAt = session.CreatedAt;
        
        return CreatedAtAction(nameof(GetById), new { id = session.TrainingSessionId }, dto);
    }
}