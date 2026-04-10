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
        var StatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04");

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
        var workshops = _context.Workshops
            .Select(w => new
            {
                w.WorkshopId,
                w.WorkshopTitle,
                w.Description,
                Statut = w.WorkshopStatusId == Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04") 
                    ? "En cours" 
                    : "Terminée"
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
        var workshop = _context.Workshops
            .Where(w => w.WorkshopId == id)
            .Select(w => new
            {
                w.WorkshopId,
                w.WorkshopTitle,
                w.Description,   
                w.Duration,
                Statut = w.WorkshopStatusId == Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04") 
                    ? "En cours" 
                    : "Terminée"
            })
            .FirstOrDefault();

        if (workshop == null)
            return NotFound(new { message = "Workshop not found." });

        return Ok(workshop);
    }

    [HttpGet("{id}/entrepreneur")]
    public async Task<IActionResult> GetWorkshopWithEntrepreneurs(Guid id)
    {
        var workshop = await _context.Workshops
            .Where(w => w.WorkshopId == id)
            .Select(w => new
            {
                w.WorkshopId,
                w.WorkshopTitle,
                w.Duration,
                w.Description,
                   Statut = w.WorkshopStatusId == Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04") 
                    ? "En cours" 
                    : "Terminée",
                Entrepreneurs = w.EntrepreneurWorkshopSessions
                    .Select(ew => new
                    {
                        ew.Entrepreneur.EntrepreneurId,
                        ew.Entrepreneur.FirstName,
                        ew.Entrepreneur.LastName,
                        ew.Entrepreneur.MiddleName,
                        ew.Entrepreneur.Nickname,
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
}