using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using EquityYouthApp.Data;

[ApiController]
[Route("api/banks")]
public class BankController : ControllerBase
{
    private readonly AppDbContext _context;

    public BankController(AppDbContext context)
    {
        _context = context;
    }

    // ===========================
    // Ajouter une nouvelle banque
    // ===========================
    [HttpPost]
    public IActionResult Create([FromBody] BankFromDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier si la banque existe déjà
        if (_context.Banks.Any(b => b.BankName == dto.bankName))
            return Conflict(new { message = "Bank already exists." });

        var bank = new Bank
        {
            BankName = dto.bankName
        };

        _context.Banks.Add(bank);
        _context.SaveChanges();

        return Ok(new { message = "Bank created successfully", bankId = bank.BankId });
    }

    // ===========================
    // Récupérer toutes les banques
    // ===========================
    [HttpGet]
    public IActionResult GetAll()
    {
        var banks = _context.Banks
            .Select(b => new
            {
                b.BankId,
                b.BankName,
                CompanyCount = b.Companies.Count
            })
            .ToList();

        return Ok(banks);
    }

    // ===========================
    // Récupérer une banque par ID
    // ===========================
    
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var bank = _context.Banks
            .Where(b => b.BankId == id)
            .Select(b => new
            {
                b.BankId,
                b.BankName,
                Companies = b.Companies.Select(c => new
                {
                    c.CompanyId,
                    c.CompanyName,
                    c.BusinessActivity
                })
            })
            .FirstOrDefault();

        if (bank == null)
            return NotFound(new { message = "Bank not found." });

        return Ok(bank);
    }
}