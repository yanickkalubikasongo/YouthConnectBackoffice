using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/provinces")]
public class ProvinceController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProvinceController(AppDbContext context)
    {
        _context = context;
    }

    // ===========================
    // Ajouter une province
    // ===========================
    //[Authorize(Policy = "ProvinceCreate")]
    [HttpPost]
    public IActionResult Create([FromBody] ProvinceFromDto dto)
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

        // Vérifier si la province existe déjà
        if (_context.Provinces.Any(p => p.ProvinceName == dto.provinceName))
            return Conflict(new { message = "Province already exists." });

        var province = new Province
        {
            ProvinceName = dto.provinceName
        };

        _context.Provinces.Add(province);
        _context.SaveChanges();

        return Ok(new { message = "Province created successfully", provinceId = province.ProvinceId });
    }

    // =============================
    // Récupérer toutes les provinces
    // =============================
    //[Authorize(Policy = "ProvinceView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var provinces = _context.Provinces
            .Select(p => new
            {
                p.ProvinceId,
                p.ProvinceName,
                CityCount = p.Cities.Count
            })
            .ToList();

        return Ok(provinces);
    }

    // =============================
    // Récupérer une province par ID
    // =============================
    //[Authorize(Policy = "ProvinceView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var province = _context.Provinces
            .Where(p => p.ProvinceId == id)
            .Select(p => new
            {
                p.ProvinceId,
                p.ProvinceName,
                Cities = p.Cities.Select(c => new
                {
                    c.CityId,
                    c.CityName
                })
            })
            .FirstOrDefault();

        if (province == null)
            return NotFound(new { message = "Province not found." });

        return Ok(province);
    }
}