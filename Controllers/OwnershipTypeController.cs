using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;

[ApiController]
[Route("api/ownership-types")]
public class OwnershipTypeController : ControllerBase
{
    private readonly AppDbContext _context;

    public OwnershipTypeController(AppDbContext context)
    {
        _context = context;
    }

    // ===========================
    // Ajouter un OwnershipType
    // ===========================
    [HttpPost]
    public IActionResult Create([FromBody] OwnershipTypeFromDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier si le OwnershipType existe déjà
        if (_context.OwnershipTypes.Any(o => o.OwnershipTypeName == dto.ownershipTypeName))
            return Conflict(new { message = "Ownership type already exists." });

        var ownershipType = new OwnershipType
        {
            OwnershipTypeName = dto.ownershipTypeName
        };

        _context.OwnershipTypes.Add(ownershipType);
        _context.SaveChanges();

        return Ok(new { message = "Ownership type created successfully", ownershipTypeId = ownershipType.OwnershipTypeId });
    }

    // ===========================
    // Récupérer tous les OwnershipTypes
    // ===========================
    [HttpGet]
    public IActionResult GetAll()
    {
        var ownershipTypes = _context.OwnershipTypes
            .Select(o => new
            {
                o.OwnershipTypeId,
                o.OwnershipTypeName,
                CompanyCount = o.Companies.Count
            })
            .ToList();

        return Ok(ownershipTypes);
    }

    // ===========================
    // Récupérer un OwnershipType par ID
    // ===========================
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var ownershipType = _context.OwnershipTypes
            .Where(o => o.OwnershipTypeId == id)
            .Select(o => new
            {
                o.OwnershipTypeId,
                o.OwnershipTypeName,
                Companies = o.Companies.Select(c => new
                {
                    c.CompanyId,
                    c.CompanyName,
                    c.BusinessActivity
                })
            })
            .FirstOrDefault();

        if (ownershipType == null)
            return NotFound(new { message = "Ownership type not found." });

        return Ok(ownershipType);
    }
}