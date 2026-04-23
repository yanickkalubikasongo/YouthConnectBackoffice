using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Data;
using EquityYouthApp.Services;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/entrepreneur-status")]
public class EntrepreneurStatusController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly EntrepreneurService _service;

    public EntrepreneurStatusController(AppDbContext context, EntrepreneurService service)
    {
        _context = context;
        _service = service;
    }

    // 🔹 Créer un nouveau statut d'entrepreneur
    /*
    [HttpPost]
    public IActionResult Create([FromBody] EntrepreneurStatusDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier si le statut existe déjà
        if (_context.EntrepreneurStatuses.Any(s => s.EntrepreneurStatusName == dto.entrepreneurStatusName))
            return Conflict(new { message = "Entrepreneur status already exists." });

        var status = new EntrepreneurStatus
        {
            EntrepreneurStatusName = dto.entrepreneurStatusName
        };

        _context.EntrepreneurStatuses.Add(status);
        _context.SaveChanges();

        return Ok(new { message = "Entrepreneur status created successfully", statusId = status.EntrepreneurStatusId });
    }*/

    // 🔹 Récupérer un statut par ID
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var status = _context.EntrepreneurStatuses
            .Where(s => s.EntrepreneurStatusId == id)
            .Select(s => new
            {
                s.EntrepreneurStatusId,
                s.EntrepreneurStatusName,
                EntrepreneursCount = s.Entrepreneurs.Count
            })
            .FirstOrDefault();

        if (status == null)
            return NotFound(new { message = "Entrepreneur status not found." });

        return Ok(status);
    }

    // 🔹 Lister tous les statuts
    [HttpGet]
    public IActionResult GetAll()
    {
        var statuses = _context.EntrepreneurStatuses
            .Select(s => new
            {
                s.EntrepreneurStatusId,
                s.EntrepreneurStatusName,
                EntrepreneursCount = s.Entrepreneurs.Count
            })
            .ToList();

        return Ok(statuses);
    }

    [HttpPatch]
    public IActionResult UpdateStatus(UpdateEntrepreneurStatusDto dto)
    {
        if (dto.Action == Guid.Empty)
        {
            return BadRequest(new { message = "Action is required." });
        }

        var entrepreneurs = _context.Entrepreneurs
            .Where(e => dto.EntrepreneurIds.Contains(e.EntrepreneurId))
            .Include(e => e.EntrepreneurStatuses)
            .ToList();

        if (!entrepreneurs.Any())
        {
            return NotFound(new { message = "No entrepreneurs found." });
        }

        foreach (var entrepreneur in entrepreneurs)
        {
            // =====================
            // APPROVE
            // =====================
            if (dto.Action == EntrepreneurService.Approve)
            {
                if (!_service.IsEnrolled(entrepreneur))
                {
                    return BadRequest(new
                    {
                        message = $"Entrepreneur {entrepreneur.EntrepreneurId} must be Enrolled first."
                    });
                }

                _service.ActivateStatus(entrepreneur, EntrepreneurService.Approved);
            }

            // =====================
            // CERTIFY
            // =====================
            else if (dto.Action == EntrepreneurService.Certify)
            {
                if (!(_service.IsEnrolled(entrepreneur)
                    && _service.IsApproved(entrepreneur)
                    && _service.IsTrainingCompleted(entrepreneur)))
                {
                    return BadRequest(new
                    {
                        message = $"Entrepreneur {entrepreneur.EntrepreneurId} must be Enrolled, Approved and Trained."
                    });
                }

                _service.ActivateStatus(entrepreneur, EntrepreneurService.Certified);
            }

            // =====================
            // OPEN BANK ACCOUNT
            // =====================
            else if (dto.Action == EntrepreneurService.OpenBankAccount)
            {
                _service.ActivateStatus(entrepreneur, EntrepreneurService.BankOpened);
            }
            else
            {
                return BadRequest(new { message = "Invalid action." });
            }
        }

        _context.SaveChanges();

        return Ok(new
        {
            message = "Status updated successfully."
        });
    }
}