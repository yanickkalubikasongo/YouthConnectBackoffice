using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/nationalities")]
public class NationalityController : ControllerBase
{
    private readonly AppDbContext _context;

    public NationalityController(AppDbContext context)
    {
        _context = context;
    }

    // ===========================
    // Ajouter une nationalité
    // ===========================
    //[Authorize(Policy = "NationalityCreate")]
    [HttpPost]
    public IActionResult Create([FromBody] NationalityFromDto dto)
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

        // Vérifier si la nationalité existe déjà
        if (_context.Nationalities.Any(n => n.NationalityName == dto.nationalityName))
            return Conflict(new { message = "Nationality already exists." });

        var nationality = new Nationality
        {
            NationalityName = dto.nationalityName
        };

        _context.Nationalities.Add(nationality);
        _context.SaveChanges();

        return Ok(new { message = "Nationality created successfully", nationalityId = nationality.NationalityId });
    }

    // ===========================
    // Récupérer toutes les nationalités
    // ===========================
    //[Authorize(Policy = "NationalityView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var nationalities = _context.Nationalities
            .Select(n => new
            {
                n.NationalityId,
                n.NationalityName,
                EntrepreneurCount = n.Entrepreneurs.Count
            })
            .ToList();

        return Ok(nationalities);
    }

    // ================================
    // Récupérer une nationalité par ID
    // ================================
    //[Authorize(Policy = "NationalityView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var nationality = _context.Nationalities
            .Where(n => n.NationalityId == id)
            .Select(n => new
            {
                n.NationalityId,
                n.NationalityName,
                Entrepreneurs = n.Entrepreneurs.Select(e => new
                {
                    e.EntrepreneurId,
                    e.FirstName,
                    e.LastName,
                })
            })
            .FirstOrDefault();

        if (nationality == null)
            return NotFound(new { message = "Nationality not found." });

        return Ok(nationality);
    }
}