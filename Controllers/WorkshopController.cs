using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/workshops")]
public class WorkshopController : ControllerBase
{
    private readonly AppDbContext _context;

    public WorkshopController(AppDbContext context)
    {
        _context = context;
    }

    // ===========================
    // CREATE
    // ===========================
    //[Authorize(Policy = "WorkshopCreate")]
    [HttpPost]
    public IActionResult Create([FromBody] WorkshopFromDto dto)
    {
        var StatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");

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

        var workshop = new Workshop
        {
            WorkshopTitle = dto.workshopTitle,
            Description = dto.description,
            Duration = dto.duration,
            MaximumParticipantWorkshop = dto.MaximumParticipantWorkshop,
            WorkshopStatusId = StatusId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Workshops.Add(workshop);
        _context.SaveChanges();

        return Ok(new
        {
            success = true,
            message = "Workshop created successfully",
            data = new
            {
                workshopId = workshop.WorkshopId
            }
        });
    }

    // ===========================
    // GET ALL
    // ===========================
    //[Authorize(Policy = "WorkshopView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var InitiatedStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");
        var InProgressId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04");

        var workshops = _context.Workshops
            .Select(w => new
            {
                w.WorkshopId,
                w.WorkshopTitle,
                w.Description,
                w.WorkshopStatusId,

                Status = w.WorkshopStatusId == InitiatedStatusId
                    ? "Initiated"
                    : w.WorkshopStatusId == InProgressId
                        ? "In Progress"
                        : "Completed"
            })
            .ToList();

        return Ok(new
        {
            success = true,
            message = "Workshops retrieved successfully",
            data = workshops
        });
    }

    // ===========================
    // GET BY ID
    // ===========================
    //[Authorize(Policy = "WorkshopView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var InitiatedStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");
        var InProgressId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04");

        var workshop = _context.Workshops
            .Where(w => w.WorkshopId == id)
            .Select(w => new
            {
                w.WorkshopId,
                w.WorkshopTitle,
                w.Description,
                w.WorkshopStatusId,
                w.Duration,

                Status = w.WorkshopStatusId == InitiatedStatusId
                    ? "Initiated"
                    : w.WorkshopStatusId == InProgressId
                        ? "In Progress"
                        : "Completed"
            })
            .FirstOrDefault();

        if (workshop == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Workshop not found",
                data = (object?)null
            });
        }

        return Ok(new
        {
            success = true,
            message = "Workshop retrieved successfully",
            data = workshop
        });
    }

    // ===========================
    // GET WITH ENTREPRENEURS
    // ===========================
    //[Authorize(Policy = "WorkshopView")]
    [HttpGet("{id}/entrepreneur")]
    public async Task<IActionResult> GetWorkshopWithEntrepreneurs(Guid id)
    {
        var InitiatedStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");
        var InProgressId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04");

        var workshop = await _context.Workshops
            .Where(w => w.WorkshopId == id)
            .Select(w => new
            {
                w.WorkshopId,
                w.WorkshopTitle,
                w.Duration,
                w.WorkshopStatusId,
                w.Description,

                Status = w.WorkshopStatusId == InitiatedStatusId
                    ? "Initiated"
                    : w.WorkshopStatusId == InProgressId
                        ? "In Progress"
                        : "Completed",

                Entrepreneurs = w.EntrepreneurWorkshopSessions
                    .Select(ew => new
                    {
                        ew.Entrepreneur.EntrepreneurId,
                        ew.Entrepreneur.FirstName,
                        ew.Entrepreneur.LastName,
                        ew.Entrepreneur.PhoneNumber,
                        ew.Entrepreneur.EmailEntrepreneur
                    })
                    .OrderBy(e => e.FirstName)
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (workshop == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Workshop not found",
                data = (object?)null
            });
        }

        return Ok(new
        {
            success = true,
            message = "Workshop with entrepreneurs retrieved successfully",
            data = workshop
        });
    }

    // ===========================
    // UPDATE
    // ===========================
    
    //[Authorize(Policy = "WorkshopUpdate")]
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateWorkshopStatus(Guid id, [FromBody] UpdateWorkshop dto)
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

        var workshop = await _context.Workshops
            .FirstOrDefaultAsync(w => w.WorkshopId == id);

        if (workshop == null)
        {
            return NotFound(new
            {
                success = false,
                message = $"Workshop with ID {id} not found"
            });
        }

        // Validate if Duration and MaximumParticipantWorkshop are greater than 0
        if (dto.duration <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Duration must be greater than 0"
            });
        }

        if (dto.maximumParticipantWorkshop <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Maximum participant count must be greater than 0"
            });
        }

        // Define the valid status IDs
        var validStatusIds = new List<Guid>
        {
            Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), // In Progress
            Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d")  // Completed
        };

        // Prevent updating from "In Progress" or "Completed" to the initial status
        var initialStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");
        if ((workshop.WorkshopStatusId == validStatusIds[0] || workshop.WorkshopStatusId == validStatusIds[1]) 
            && dto.workshopStatusId == initialStatusId)
        {
            return BadRequest(new
            {
                success = false,
                message = "You cannot change the status of a workshop that is 'In Progress' or 'Completed' back to the initial status."
            });
        }

        // Check if the status is already the same as the new status
        if (workshop.WorkshopStatusId == dto.workshopStatusId)
        {
            return Ok(new
            {
                success = true,
                message = "No update was made. The status is already the same."
            });
        }

        // Validate if the new status is valid
        if (!validStatusIds.Contains(dto.workshopStatusId))
        {
            return BadRequest(new
            {
                success = false,
                message = $"Workshop status with ID {dto.workshopStatusId} is not valid. Valid statuses are: 'In Progress' or 'Completed'."
            });
        }

        workshop.WorkshopStatusId = dto.workshopStatusId;
        workshop.Duration = dto.duration;
        workshop.MaximumParticipantWorkshop = dto.maximumParticipantWorkshop;
        workshop.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = "Workshop updated successfully",
            data = new
            {
                workshopId = workshop.WorkshopId,
                newStatusId = workshop.WorkshopStatusId
            }
        });
    }
}