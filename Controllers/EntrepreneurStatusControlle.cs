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

    // 🔹 Récupérer un statut par ID
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var status = _context.EntrepreneurStatuses
            .Where(s => s.EntrepreneurStatusId == id)
            .Select(s => new
            {
                s.EntrepreneurStatusId,
                s.EntrepreneurStatusName
               // EntrepreneursCount = s.en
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
                s.EntrepreneurStatusName
              //  EntrepreneursCount = s.Entrepreneurs.Count
            })
            .ToList();

        return Ok(statuses);
    }

    [HttpPost]
    public IActionResult Status(UpdateEntrepreneurStatusDto dto)
    {
        if (dto.Action == Guid.Empty)
        {
            return BadRequest(new { message = "Action is required." });
        }

        var entrepreneurs = _context.Entrepreneurs
            .Where(e => dto.EntrepreneurIds.Contains(e.EntrepreneurId))
            .Include(e => e.EntrepreneurEntrepreneurStatuses)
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
                if (!(_service.IsEnrolled(entrepreneur) && _service.IsApproved(entrepreneur)  && _service.IsTrainingCompleted(entrepreneur)))
                {
                    return BadRequest(new
                    {
                        message = $"Entrepreneur {entrepreneur.EntrepreneurId} must be Enrolled, Approved and Trained."
                    });
                }

                _service.ActivateStatus(entrepreneur, EntrepreneurService.Certified);
            }

            // =====================
            // COMPLETED TRAINING
            // =====================
            else if (dto.Action == EntrepreneurService.CompleteTraining)
            {
                if (!(_service.IsEnrolled(entrepreneur) && _service.IsApproved(entrepreneur)))
                {
                    return BadRequest(new
                    {
                        message = $"Entrepreneur {entrepreneur.EntrepreneurId} must be Enrolled end Approved."
                    });
                }

                _service.ActivateStatus(entrepreneur, EntrepreneurService.CompletedTraining);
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