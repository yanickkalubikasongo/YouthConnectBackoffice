using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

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
    //[Authorize(Policy = "ProjectStatusCreate")]
    [HttpPost]
    public IActionResult Create([FromBody] ProjectStatusDto dto)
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
                message = "Validation error",
                errors
            });
        }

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

    // ====================================
    // Récupérer tous les statuts de projet
    // ====================================
    //[Authorize(Policy = "ProjectStatusView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var statuses = _context.ProjectStatuses
            .Select(p => new
            {
                p.ProjectStatusId,
                p.ProjectStatusName,

                TotalFundingProposals = p.FundingProposalProjectStatuses
                    .Select(x => x.FundingProposalId)
                    .Distinct()
                    .Count(),

                ActiveFundingProposals = p.FundingProposalProjectStatuses
                    .Where(x => x.IsActive)
                    .Select(x => x.FundingProposalId)
                    .Distinct()
                    .Count()
            })
            .ToList();

        return Ok(statuses);
    }

    // ===========================
    // Récupérer un statut par ID
    // ===========================
    //[Authorize(Policy = "ProjectStatusView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var status = _context.ProjectStatuses
            .AsNoTracking()
            .Where(p => p.ProjectStatusId == id)
            .Select(p => new
            {
                p.ProjectStatusId,
                p.ProjectStatusName,

                FundingProposals = p.FundingProposalProjectStatuses
                    .Select(fp => new
                    {
                        fp.FundingProposal.FundingProposalId,
                        fp.FundingProposal.FundingProposalName,
                        fp.FundingProposal.FundingProposalDescription,
                        fp.FundingProposal.RequestedAmount,
                        fp.FundingProposal.ProjectedJobs,
                        fp.FundingProposal.EstimatedRevenue,
                        fp.FundingProposal.EntrepreneurId,
                        fp.FundingProposal.CreatedAt,
                        fp.FundingProposal.UpdatedAt,

                        fp.IsActive,
                        fp.AssignedAt
                    })
            })
            .FirstOrDefault();

        if (status == null)
            return NotFound(new { message = "Project status not found." });

        return Ok(status);
    }
}