using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/workshop-sessions")]
public class WorkshopSessionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public WorkshopSessionsController(AppDbContext context)
    {
        _context = context;
    }

    //[Authorize(Policy = "WorkshopSessionsView")]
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
                        ews.Entrepreneur.PhoneNumber,
                        ews.Entrepreneur.EmailEntrepreneur
                    }).ToList()
                })
            )
            .ToList();

        return Ok(result);
    }

    //[Authorize(Policy = "WorkshopSessionsView")]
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
                ews.Entrepreneur.PhoneNumber,
                ews.Entrepreneur.EmailEntrepreneur
            }).ToList()
        };

        return Ok(result);
    }

    //[Authorize(Policy = "WorkshopSessionsCreate")]
    [HttpPost]
    public async Task<ActionResult<WorkshopSessionDto>> Create([FromBody] WorkshopSessionDto dto)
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

        // Vérifier que l'atelier existe
        var workshop = await _context.Workshops
            .FirstOrDefaultAsync(w => w.WorkshopId == dto.WorkshopId);

        if (workshop == null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Workshop not found",
                workshopId = dto.WorkshopId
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

        if (totalDays <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid date range: EndDate must be greater than or equal to StartDate"
            });
        }

        // Vérifier que NumberOfDays ne dépasse pas l'intervalle entre StartDate et EndDate
        if (dto.NumberOfDays > totalDays)
        {
            return BadRequest(new
            {
                success = false,
                message = "Number of days cannot exceed the interval between StartDate and EndDate",
                numberOfDays = dto.NumberOfDays,
                startDate = dto.StartDate,
                endDate = dto.EndDate
            });
        }

        // Vérifier si le statut de l'atelier est "Completed"
        var completedStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d");
        if (workshop.WorkshopStatusId == completedStatusId)
        {
            return BadRequest(new
            {
                success = false,
                message = "Cannot create a session for a completed workshop",
                workshopId = dto.WorkshopId
            });
        }

        // Vérifier les doublons de session
        var sessionExists = await _context.WorkshopSessions
            .AnyAsync(ws => ws.WorkshopId == dto.WorkshopId &&
                            ws.StartDate == dto.StartDate &&
                            ws.EndDate == dto.EndDate);

        if (sessionExists)
        {
            return BadRequest(new
            {
                success = false,
                message = "A session with the same date range already exists for this workshop."
            });
        }

        // Créer la session de l'atelier
        var session = new WorkshopSession
        {
            WorkshopId = dto.WorkshopId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            NumberOfDays = dto.NumberOfDays,
            Location = dto.Location,
            CreatedAt = DateTime.UtcNow
        };

        _context.WorkshopSessions.Add(session);
        await _context.SaveChangesAsync();

        // Ajouter l'association formateur - session d'atelier
        var trainerWorkshopSession = new TrainerWorkshopSession
        {
            TrainerId = dto.TrainerId,
            WorkshopSessionId = session.WorkshopSessionId
        };

        _context.TrainerWorkshopSessions.Add(trainerWorkshopSession);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = session.WorkshopSessionId }, new
        {
            success = true,
            message = "Workshop session created successfully",
            data = dto,
            id = session.WorkshopSessionId
        });
    }
}