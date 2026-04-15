using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.EntityFrameworkCore;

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
    // Ajouter un workshop
    // ===========================
    [HttpPost]
    public IActionResult Create([FromBody] WorkshopFromDto dto)
    {
        var StatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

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

        return Ok(new { message = "Workshop created successfully", workshopId = workshop.WorkshopId });
    }

    // ============================
    // Récupérer tous les workshops
    // ============================
    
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

        return Ok(workshops);
    }

    // ============================
    // Récupérer un workshop par ID
    // ============================
    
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
            return NotFound(new { message = "Workshop not found." });

        return Ok(workshop);
    }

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
                        ew.Entrepreneur.MiddleName,
                        ew.Entrepreneur.PhoneNumber,
                        ew.Entrepreneur.EmailEntrepreneur
                    })
                    .OrderBy(e => e.FirstName)
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (workshop == null)
            return NotFound("Workshop not found.");

        return Ok(workshop);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateWorkshopStatus(Guid id, [FromBody] UpdateWorkshop dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier si le workshop existe
        var workshop = await _context.Workshops
            .FirstOrDefaultAsync(w => w.WorkshopId == id);

        if (workshop == null)
            return NotFound($"Workshop with ID {id} not found.");

        // Vérifier si le statut existe
        var statusExists = await _context.WorkshopStatuses
            .AnyAsync(s => s.WorkshopStatusId == dto.workshopStatusId);

        if (!statusExists)
            return BadRequest($"Workshop status with ID {dto.workshopStatusId} does not exist.");

        // Mise à jour
        workshop.WorkshopStatusId = dto.workshopStatusId;
        workshop.Duration = dto.duration;
        workshop.MaximumParticipantWorkshop = dto.maximumParticipantWorkshop;
        workshop.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Workshop updated successfully",
            workshopId = workshop.WorkshopId,
            newStatusId = workshop.WorkshopStatusId
        });
    }
}