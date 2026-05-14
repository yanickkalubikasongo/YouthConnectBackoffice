using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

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
    //[Authorize(Policy = "TrainingSessionsView")]
    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var sessions = await _context.TrainingSessions
            .Include(ts => ts.EntrepreneurTrainingSessions)
                .ThenInclude(ets => ets.Entrepreneur)
            .OrderBy(ts => ts.SessionOrder)
            .ToListAsync();

        var result = sessions
            .GroupBy(ts => ts.TrainingModuleId)
            .SelectMany(group => group
                .OrderBy(ts => ts.SessionOrder)
                .Select((ts, index) => new
                {
                    ts.TrainingModuleId,
                    ts.TrainingSessionId,
                    SessionName = $"Session {index + 1}",
                    ts.StartDate,
                    ts.EndDate,
                    ts.StartTime,
                    ts.EndTime,
                    ts.Location,

                    Entrepreneurs = ts.EntrepreneurTrainingSessions.Select(ets => new
                    {
                        ets.Entrepreneur.EntrepreneurId,
                        ets.Entrepreneur.FirstName,
                        ets.Entrepreneur.LastName,
                        ets.Entrepreneur.PhoneNumber,
                        ets.Entrepreneur.EmailEntrepreneur
                    }).ToList()
                })
            )
            .ToList();

        return Ok(result);
    }

    // GET: api/TrainingSessions/{id}
    //[Authorize(Policy = "TrainingSessionsView")]
    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(Guid id)
    {
        var ts = await _context.TrainingSessions
            .Include(t => t.EntrepreneurTrainingSessions)
                .ThenInclude(ets => ets.Entrepreneur)
            .FirstOrDefaultAsync(t => t.TrainingSessionId == id);

        if (ts == null) return NotFound();

        // récupérer toutes les sessions du même module
        var sessions = await _context.TrainingSessions
            .Where(t => t.TrainingModuleId == ts.TrainingModuleId)
            .OrderBy(t => t.SessionOrder)
            .ToListAsync();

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

            Entrepreneurs = ts.EntrepreneurTrainingSessions.Select(ets => new
            {
                ets.Entrepreneur.EntrepreneurId,
                ets.Entrepreneur.FirstName,
                ets.Entrepreneur.LastName,
                ets.Entrepreneur.PhoneNumber,
                ets.Entrepreneur.EmailEntrepreneur
            }).ToList()
        };

        return Ok(result);
    }

    //[Authorize(Policy = "TrainingSessionsCreate")]
    [HttpPost]
    public async Task<ActionResult<TrainingSessionDto>> Create([FromBody] TrainingSessionDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Validation failed",
                errors = ModelState
            });
        }

        // Vérifier que le module de formation existe
        var moduleExists = await _context.TrainingModules
            .AnyAsync(tm => tm.TrainingModuleId == dto.TrainingModuleId);

        if (!moduleExists)
        {
            return BadRequest(new
            {
                success = false,
                message = "Training module not found",
                trainingModuleId = dto.TrainingModuleId
            });
        }

        // Vérifier que le formateur existe
        var trainerExists = await _context.Trainers
            .AnyAsync(t => t.TrainerId == dto.TrainerId);

        if (!trainerExists)
        {
            return BadRequest(new
            {
                success = false,
                message = "Trainer not found",
                trainerId = dto.TrainerId
            });
        }

        // Validation des dates
        var totalDays = dto.EndDate.ToDateTime(TimeOnly.MinValue)
            .Subtract(dto.StartDate.ToDateTime(TimeOnly.MinValue))
            .Days + 1;

        if (dto.NumberOfDays <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Number of days must be greater than 0"
            });
        }

        if (dto.NumberOfDays > totalDays)
        {
            return BadRequest(new
            {
                success = false,
                message = "Number of days cannot exceed the interval between StartDate and EndDate",
                details = new
                {
                    numberOfDays = dto.NumberOfDays,
                    allowedMaxDays = totalDays,
                    startDate = dto.StartDate,
                    endDate = dto.EndDate
                }
            });
        }

        // Vérifier les doublons de session
        var sessionExists = await _context.TrainingSessions
            .AnyAsync(ts => ts.TrainingModuleId == dto.TrainingModuleId &&
                            ts.StartDate == dto.StartDate &&
                            ts.EndDate == dto.EndDate);

        if (sessionExists)
        {
            return BadRequest(new
            {
                success = false,
                message = "A session with the same date range already exists for this training module."
            });
        }

        // Créer la session de formation
        var session = new TrainingSession
        {
            TrainingModuleId = dto.TrainingModuleId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            NumberOfDays = dto.NumberOfDays,
            Location = dto.Location,
            CreatedAt = DateTime.UtcNow
        };

        _context.TrainingSessions.Add(session);
        await _context.SaveChangesAsync();

        // Ajouter l'association formateur - session
        var trainerTrainingSession = new TrainerTrainingSession
        {
            TrainerId = dto.TrainerId,
            TrainingSessionId = session.TrainingSessionId
        };

        _context.TrainerTrainingSessions.Add(trainerTrainingSession);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = session.TrainingSessionId }, new
        {
            success = true,
            message = "Training session created successfully",
            data = dto,
            id = session.TrainingSessionId
        });
    }
}