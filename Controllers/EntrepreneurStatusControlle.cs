using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;

[ApiController]
[Route("api/entrepreneur-status")]
public class EntrepreneurStatusController : ControllerBase
{
    private readonly AppDbContext _context;

    public EntrepreneurStatusController(AppDbContext context)
    {
        _context = context;
    }

    // 🔹 Créer un nouveau statut d'entrepreneur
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
}