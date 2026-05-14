using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using EquityYouthApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/training-modules")]
public class TrainingModuleController : ControllerBase
{
    private readonly AppDbContext _context;

    public TrainingModuleController(AppDbContext context)
    {
        _context = context;
    }

    // ==============================
    // CREATE
    // ==============================

    //[Authorize(Policy = "TrainingModuleCreate")]
    [HttpPost]
    public IActionResult Create([FromBody] TrainingModuleDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(new
            {
                success = false,
                message = "Validation error",
                errors
            });
        }

        var StatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");

        if (_context.TrainingModules.Any(t => t.TrainingTitle == dto.title))
        {
            return Conflict(new
            {
                success = false,
                message = "Training module already exists"
            });
        }

        var module = new TrainingModule
        {
            TrainingTitle = dto.title,
            TrainingStatusId = StatusId,
            MaximumParticipantTrainingModule = dto.MaximumParticipantTrainingModule,
            Duration = dto.duration,
            Description = dto.description,
            CreatedAt = DateTime.UtcNow
        };

        _context.TrainingModules.Add(module);
        _context.SaveChanges();

        return Ok(new
        {
            success = true,
            message = "Training module created successfully",
            data = new
            {
                moduleId = module.TrainingModuleId
            }
        });
    }

    // ==============================
    // GET ALL
    // ==============================
    //[Authorize(Policy = "TrainingModuleView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var InitiatedStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");
        var InProgressId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04");

        var modules = _context.TrainingModules
            .Select(t => new
            {
                t.TrainingModuleId,
                t.TrainingTitle,
                t.UnitOfTime,
                t.Duration,
                t.TrainingStatusId,
                t.Description,

                Status = t.TrainingStatusId == InitiatedStatusId
                    ? "Initiated"
                    : t.TrainingStatusId == InProgressId
                        ? "In Progress"
                        : "Completed"
            })
            .ToList();

        return Ok(new
        {
            success = true,
            message = "Training modules retrieved successfully",
            data = modules
        });
    }

    // ==============================
    // GET BY ID
    // ==============================
    //[Authorize(Policy = "TrainingModuleView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var InitiatedStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");
        var InProgressId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04");

        var module = _context.TrainingModules
            .Where(t => t.TrainingModuleId == id)
            .Select(t => new
            {
                t.TrainingModuleId,
                t.TrainingTitle,
                t.UnitOfTime,
                t.Duration,
                t.TrainingStatusId,
                t.Description,

                Status = t.TrainingStatusId == InitiatedStatusId
                    ? "Initiated"
                    : t.TrainingStatusId == InProgressId
                        ? "In Progress"
                        : "Completed"
            })
            .FirstOrDefault();

        if (module == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Training module not found",
                data = (object?)null
            });
        }

        return Ok(new
        {
            success = true,
            message = "Training module retrieved successfully",
            data = module
        });
    }

    // ==============================
    // GET WITH ENTREPRENEURS
    // ==============================
    //[Authorize(Policy = "TrainingModuleView")]
    [HttpGet("{id}/entrepreneurs")]
    public async Task<IActionResult> GetTrainingModuleWithEntrepreneurs(Guid id)
    {
        var InitiatedStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");
        var InProgressId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04");

        var module = await _context.TrainingModules
            .Where(m => m.TrainingModuleId == id)
            .Select(m => new
            {
                m.TrainingModuleId,
                m.TrainingTitle,
                m.Description,
                m.TrainingStatusId,

                Status = m.TrainingStatusId == InitiatedStatusId
                    ? "Initiated"
                    : m.TrainingStatusId == InProgressId
                        ? "In Progress"
                        : "Completed",

                m.UnitOfTime,
                m.Duration,

                TrainingSessions = m.TrainingSessions
                    .Select(ts => new
                    {
                        ts.TrainingSessionId,
                        ts.StartDate,
                        ts.EndDate,
                        ts.StartTime,
                        ts.EndTime,
                        ts.Location,

                        Entrepreneurs = ts.EntrepreneurTrainingSessions
                            .Select(et => new
                            {
                                et.Entrepreneur.EntrepreneurId,
                                et.Entrepreneur.FirstName,
                                et.Entrepreneur.LastName,
                                et.Entrepreneur.GenderEntrepreneur,
                                et.Entrepreneur.PhoneNumber,
                                et.Entrepreneur.EmailEntrepreneur
                            })
                            .OrderBy(e => e.FirstName)
                            .ToList()
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (module == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Training module not found",
                data = (object?)null
            });
        }

        return Ok(new
        {
            success = true,
            message = "Training module with entrepreneurs retrieved successfully",
            data = module
        });
    }

    // ==============================
    // PATCH STATUS
    // ==============================
    
    //[Authorize(Policy = "TrainingModuleUpdate")]
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateTrainingStatus(Guid id, [FromBody] UpdateTrainingDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Validation error",
                errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
            });
        }

        var trainingModule = await _context.TrainingModules
            .FirstOrDefaultAsync(t => t.TrainingModuleId == id);

        if (trainingModule == null)
        {
            return NotFound(new
            {
                success = false,
                message = $"Training module with ID {id} not found"
            });
        }

        // Validate if Duration and MaximumParticipantTrainingModule are greater than 0
        if (dto.Duration <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Duration must be greater than 0"
            });
        }

        if (dto.MaximumParticipantTrainingModule <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Maximum participant count must be greater than 0"
            });
        }

        // Define the valid status IDs for training modules (same as workshop)
        var validStatusIds = new List<Guid>
        {
            Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), // In Progress
            Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d")  // Completed
        };

        // Prevent updating from "In Progress" or "Completed" to the initial status
        var initialStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");
        if ((trainingModule.TrainingStatusId == validStatusIds[0] || trainingModule.TrainingStatusId == validStatusIds[1]) 
            && dto.TrainingStatusId == initialStatusId)
        {
            return BadRequest(new
            {
                success = false,
                message = "You cannot change the status of a training module that is 'In Progress' or 'Completed' back to the initial status."
            });
        }

        // Check if the status is already the same as the new status
        if (trainingModule.TrainingStatusId == dto.TrainingStatusId)
        {
            return Ok(new
            {
                success = true,
                message = "No update was made. The status is already the same."
            });
        }

        // Validate if the new status is valid
        if (!validStatusIds.Contains(dto.TrainingStatusId))
        {
            return BadRequest(new
            {
                success = false,
                message = $"Training status with ID {dto.TrainingStatusId} is not valid. Valid statuses are: 'In Progress' or 'Completed'."
            });
        }

        trainingModule.TrainingStatusId = dto.TrainingStatusId;
        trainingModule.Duration = dto.Duration;
        trainingModule.MaximumParticipantTrainingModule = dto.MaximumParticipantTrainingModule;
        trainingModule.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = "Training status updated successfully",
            data = new
            {
                trainingModuleId = trainingModule.TrainingModuleId,
                newStatusId = trainingModule.TrainingStatusId
            }
        });
    }
}