using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/business-sectors")]
public class BusinessSectorController : ControllerBase
{
    private readonly AppDbContext _context;

    public BusinessSectorController(AppDbContext context)
    {
        _context = context;
    }

    // ===========================
    // Ajouter un nouveau secteur
    // ===========================
    
    //[Authorize(Policy = "BusinessSectorsCreate")]
    [HttpPost]
    public IActionResult Create([FromBody] BusinessSectorFromDto dto)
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

        // Vérifier si le secteur existe déjà
        if (_context.BusinessSectors.Any(s => s.SectorName == dto.sectorName))
            return Conflict(new { message = "Business sector already exists." });

        var sector = new BusinessSector
        {
            SectorName = dto.sectorName
        };

        _context.BusinessSectors.Add(sector);
        _context.SaveChanges();

        return Ok(new { message = "Business sector created successfully", sectorId = sector.SectorId });
    }

    // ===========================
    // Récupérer tous les secteurs
    // ===========================
    //[Authorize(Policy = "BusinessSectorsView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var sectors = _context.BusinessSectors
            .Select(s => new
            {
                s.SectorId,
                s.SectorName,
                CompanyCount = s.Companies.Count
            })
            .ToList();

        return Ok(sectors);
    }

    // ===========================
    // Récupérer un secteur par ID
    // ===========================
    //[Authorize(Policy = "BusinessSectorsView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var sector = _context.BusinessSectors
            .Where(s => s.SectorId == id)
            .Select(s => new
            {
                s.SectorId,
                s.SectorName,
                Companies = s.Companies.Select(c => new
                {
                    c.CompanyId,
                    c.CompanyName,
                    c.BusinessActivity
                })
            })
            .FirstOrDefault();

        if (sector == null)
            return NotFound(new { message = "Business sector not found." });

        return Ok(sector);
    }
}