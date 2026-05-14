using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/marital-statuses")]
public class MaritalStatusController : ControllerBase
{
    private readonly AppDbContext _context;

    public MaritalStatusController(AppDbContext context)
    {
        _context = context;
    }

    // POST : Ajouter un statut marital
    //[Authorize(Policy = "MaritalStatusCreate")]
    [HttpPost]
    public IActionResult Register([FromBody] MaritalStatusFromDto dto)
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

        var trimmedName = dto.maritalStatusName.Trim();

        // Vérifier si le statut existe déjà
        if (_context.MaritalStatuses.Any(ms => ms.MaritalStatusName == trimmedName))
            return Conflict(new { message = "Marital status already exists." });

        var maritalStatus = new MaritalStatus
        {
            MaritalStatusName = trimmedName
        };

        _context.MaritalStatuses.Add(maritalStatus);
        _context.SaveChanges();

        return Ok(new { message = "Registration successful" });
    }

    // GET : récupérer tous les statuts
    //[Authorize(Policy = "MaritalStatusView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var statuses = _context.MaritalStatuses
                               .Select(ms => new
                               {
                                   ms.MaritalStatusId,
                                   ms.MaritalStatusName,
                                   EntrepreneurCount = ms.Entrepreneurs.Count
                               })
                               .ToList();

        return Ok(statuses);
    }

    // GET : récupérer un statut par ID
    //[Authorize(Policy = "MaritalStatusView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var status = _context.MaritalStatuses
                             .Where(ms => ms.MaritalStatusId == id)
                             .Select(ms => new
                             {
                                  ms.MaritalStatusId,
                                   ms.MaritalStatusName,
                                   EntrepreneurCount = ms.Entrepreneurs.Count
                             })
                             .FirstOrDefault();

        if (status == null)
            return NotFound(new { message = "Marital status not found." });

        return Ok(status);
    }
}