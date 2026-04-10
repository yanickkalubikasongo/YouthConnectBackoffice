using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;

[ApiController]
[Route("api/project-statuses")]
public class ProjectStatusController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProjectStatusController(AppDbContext context)
    {
        _context = context;
    }

    // ===========================
    // Ajouter un statut de projet
    // ===========================
    [HttpPost]
    public IActionResult Create([FromBody] ProjectStatusDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier si le statut existe déjà
        if (_context.ProjectStatuses.Any(p => p.ProjectStatusName == dto.projectStatusName))
            return Conflict(new { message = "Project status already exists." });

        var projectStatus = new ProjectStatus
        {
            ProjectStatusName = dto.projectStatusName
        };

        _context.ProjectStatuses.Add(projectStatus);
        _context.SaveChanges();

        return Ok(new { message = "Project status created successfully", projectStatusId = projectStatus.ProjectStatusId });
    }

    // ===========================
    // Récupérer tous les statuts de projet
    // ===========================
    [HttpGet]
    public IActionResult GetAll()
    {
        var statuses = _context.ProjectStatuses
            .Select(p => new
            {
                p.ProjectStatusId,
                p.ProjectStatusName,
                FundingProposalCount = p.FundingProposals.Count
            })
            .ToList();

        return Ok(statuses);
    }

    // ===========================
    // Récupérer un statut par ID
    // ===========================
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var status = _context.ProjectStatuses
            .Where(p => p.ProjectStatusId == id)
            .Select(p => new
            {
                p.ProjectStatusId,
                p.ProjectStatusName,
                FundingProposals = p.FundingProposals.Select(f => new
                {
                    f.FundingProposalId,
                    f.FundingProposalName,
                    f.EntrepreneurId
                })
            })
            .FirstOrDefault();

        if (status == null)
            return NotFound(new { message = "Project status not found." });

        return Ok(status);
    }
}