using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/cities")]
public class CityController : ControllerBase
{
    private readonly AppDbContext _context;

    public CityController(AppDbContext context)
    {
        _context = context;
    }

    // ===========================
    // Ajouter une nouvelle ville
    // ===========================
    //[Authorize(Policy = "CitiesCreate")]
    [HttpPost]
    public IActionResult Create([FromBody] CityFromDto dto)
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

        // Vérifier si la province existe
        var province = _context.Provinces.Find(dto.provinceId);
        if (province == null)
            return NotFound(new { message = "Province not found." });

        // Vérifier si la ville existe déjà dans la province
        if (_context.Cities.Any(c => c.CityName == dto.cityName && c.ProvinceId == dto.provinceId))
            return Conflict(new { message = "City already exists in this province." });

        var city = new City
        {
            CityName = dto.cityName,
            ProvinceId = dto.provinceId
        };

        _context.Cities.Add(city);
        _context.SaveChanges();

        return Ok(new { message = "City created successfully", cityId = city.CityId });
    }

    // ===========================
    // Récupérer toutes les villes
    // ===========================
    //[Authorize(Policy = "CitiesView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var cities = _context.Cities
            .Select(c => new
            {
                c.CityId,
                c.CityName,
                Province = new
                {
                    c.Province.ProvinceId,
                    c.Province.ProvinceName
                }
            })
            .ToList();

        return Ok(cities);
    }

    // ===========================
    // Récupérer une ville par ID
    // ===========================
    //[Authorize(Policy = "CitiesView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var city = _context.Cities
            .Where(c => c.CityId == id)
            .Select(c => new
            {
                c.CityId,
                c.CityName,
                Province = new
                {
                    c.Province.ProvinceId,
                    c.Province.ProvinceName
                }
            })
            .FirstOrDefault();

        if (city == null)
            return NotFound(new { message = "City not found." });

        return Ok(city);
    }
}