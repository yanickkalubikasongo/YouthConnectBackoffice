using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/educations")]
public class EducationController : ControllerBase
{
    private readonly AppDbContext _context;

    public EducationController(AppDbContext context)
    {
        _context = context;
    }

    //[Authorize(Policy = "EducationCreate")]
    [HttpPost]
    public IActionResult Register([FromBody] EducationFormDto dto)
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

        if (_context.Educations.Any(e => e.EducationName == dto.educationName))
            return Conflict(new { message = "Education already exists." });

        var education = new Education
        {
            EducationName = dto.educationName
        };

        _context.Educations.Add(education);
        _context.SaveChanges();

        return Ok(new { message = "Registration successful" });
    }
    //[Authorize(Policy = "EducationView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var educations = _context.Educations
            .Select(e => new 
            {
                e.EducationId,
                e.EducationName,
                EntrepreneurCount = e.Entrepreneurs.Count
            })
            .ToList();

        return Ok(educations);
    }
    //[Authorize(Policy = "EducationView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var education = _context.Educations
                                .Where(e => e.EducationId == id)
                                .Select(e => new 
                                {
                                    e.EducationId,
                                    e.EducationName,
                                    EntrepreneurCount = e.Entrepreneurs.Count
                                })
                                .FirstOrDefault();

        if (education == null)
            return NotFound(new { message = "Education not found." });

        return Ok(education);
    }
}