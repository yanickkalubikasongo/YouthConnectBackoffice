using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using EquityYouthApp.Data;
using Microsoft.EntityFrameworkCore;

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
    // Ajouter un module de formation
    // ==============================
    [HttpPost]
    public IActionResult Create([FromBody] TrainingModuleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var StatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04");

        // Vérifier si le module existe déjà (par titre)
        if (_context.TrainingModules.Any(t => t.TrainingTitle == dto.title))
            return Conflict(new { message = "Training module already exists." });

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

        return Ok(new { message = "Training module created successfully", moduleId = module.TrainingModuleId });
    }

    // ===========================
    // Récupérer tous les modules
    // ===========================
    [HttpGet]
    public IActionResult GetAll()
    {
        var modules = _context.TrainingModules
            .Select(t => new
            {
                t.TrainingModuleId,
                t.TrainingTitle,
                t.UnitOfTime,
                t.Duration,
                t.Description,
                Statut = t.TrainingStatusId == Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04") 
                    ? "En cours" 
                    : "Terminée"
            })
            .ToList();

        return Ok(modules);
    }

    // ===========================
    // Récupérer un module par ID
    // ===========================
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var module = _context.TrainingModules
            .Where(t => t.TrainingModuleId == id)
            .Select(t => new
            {
                t.TrainingModuleId,
                t.TrainingTitle,
                t.UnitOfTime,
                t.Duration,
                t.Description,
                Statut = t.TrainingStatusId == Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04") 
                ? "En cours" 
                : "Terminée"
            })
            .FirstOrDefault();

        if (module == null)
            return NotFound(new { message = "Training module not found." });

        return Ok(module);
    }
    
    [HttpGet("{id}/entrepreneurs")]
    public async Task<IActionResult> GetTrainingModuleWithEntrepreneurs(Guid id)
    {
        var module = await _context.TrainingModules
            .Where(m => m.TrainingModuleId == id)
            .Select(m => new
            {
                m.TrainingModuleId,
                m.TrainingTitle,
                m.Description,
                Statut = m.TrainingStatusId == Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04")
                    ? "En cours"
                    : "Terminée",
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
                                et.Entrepreneur.GenderEntrepreneur
                            })
                            .OrderBy(e => e.FirstName)
                            .ToList()
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (module == null)
            return NotFound("Training module not found.");

        return Ok(module);
    }
}