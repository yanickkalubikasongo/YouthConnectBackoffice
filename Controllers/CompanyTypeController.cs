using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/company-types")]
public class CompanyTypeController : ControllerBase
{
    private readonly AppDbContext _context;

    public CompanyTypeController(AppDbContext context)
    {
        _context = context;
    }

    // ===========================
    // Ajouter un type d'entreprise
    // ===========================
    //[Authorize(Policy = "CompanyTypeCreate")]
    [HttpPost]
    public IActionResult Create([FromBody] CompanyTypeFromDto dto)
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

        // Vérifier si le type existe déjà
        if (_context.CompanyTypes.Any(t => t.CompanyTypeName == dto.companyTypeName))
            return Conflict(new { message = "Company type already exists." });

        var companyType = new CompanyType
        {
            CompanyTypeName = dto.companyTypeName
        };

        _context.CompanyTypes.Add(companyType);
        _context.SaveChanges();

        return Ok(new { message = "Company type created successfully", companyTypeId = companyType.CompanyTypeId });
    }

    // ===========================
    // Récupérer tous les types d'entreprise
    // ===========================
    //[Authorize(Policy = "CompanyTypeView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var companyTypes = _context.CompanyTypes
            .Select(t => new
            {
                t.CompanyTypeId,
                t.CompanyTypeName,
                CompanyCount = t.Companies.Count
            })
            .ToList();

        return Ok(companyTypes);
    }

    // ===========================
    // Récupérer un type par ID
    // ===========================
    //[Authorize(Policy = "CompanyTypeView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var companyType = _context.CompanyTypes
            .Where(t => t.CompanyTypeId == id)
            .Select(t => new
            {
                t.CompanyTypeId,
                t.CompanyTypeName,
                Companies = t.Companies.Select(c => new
                {
                    c.CompanyId,
                    c.CompanyName,
                    c.BusinessActivity
                })
            })
            .FirstOrDefault();

        if (companyType == null)
            return NotFound(new { message = "Company type not found." });

        return Ok(companyType);
    }
}