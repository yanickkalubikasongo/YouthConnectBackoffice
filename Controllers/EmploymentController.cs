using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/employment-statuses")]
public class EmploymentStatusController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmploymentStatusController(AppDbContext context)
    {
        _context = context;
    }

    //[Authorize(Policy = "EmploymentStatusCreate")]
    [HttpPost]
    public IActionResult Register([FromBody] EmploymentStatusDto dto)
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

        if (_context.EmploymentStatuses.Any(e => e.EmploymentStatusName == dto.employmentStatusName))
            return Conflict(new { message = "Employment status already exists." });

        var employmentStatus = new EmploymentStatus
        {
            EmploymentStatusName = dto.employmentStatusName
        };

        _context.EmploymentStatuses.Add(employmentStatus);
        _context.SaveChanges();

        return Ok(new { message = "Registration successful" });
    }

    //[Authorize(Policy = "EmploymentStatusView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var statuses = _context.EmploymentStatuses
            .Select(e => new 
            {
                e.EmploymentStatusId,
                e.EmploymentStatusName,
                EntrepreneurCount = e.Entrepreneurs.Count
            })
            .ToList();

        return Ok(statuses);
    }

    //[Authorize(Policy = "EmploymentStatusView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var status = _context.EmploymentStatuses
                             .Where(e => e.EmploymentStatusId == id)
                             .Select(e => new 
                             {
                                 e.EmploymentStatusId,
                                 e.EmploymentStatusName,
                                 EntrepreneurCount = e.Entrepreneurs.Count
                             })
                             .FirstOrDefault();

        if (status == null)
            return NotFound(new { message = "Employment status not found." });

        return Ok(status);
    }
}