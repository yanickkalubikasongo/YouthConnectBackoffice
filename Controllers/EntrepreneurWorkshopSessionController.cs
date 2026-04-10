using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;

[ApiController]
[Route("api/entrepreneur-workshop-sessions")]
public class EntrepreneurWorkshopSessionController : ControllerBase
{
    private readonly AppDbContext _context;

    public EntrepreneurWorkshopSessionController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EntrepreneurWorkshopSessionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // ✅ Extraire les IDs distincts
        var entrepreneurIds = dto.registrations.Select(r => r.entrepreneurId).Distinct().ToList();
        var workshopIds = dto.registrations.Select(r => r.workshopSessionId).Distinct().ToList();
        var modeIds = dto.registrations.Select(r => r.workshopModeId).Distinct().ToList();

        // ✅ Vérifier entrepreneurs
        var existingEntrepreneurs = await _context.Entrepreneurs
            .Where(e => entrepreneurIds.Contains(e.EntrepreneurId))
            .Select(e => e.EntrepreneurId)
            .ToListAsync();

        if (existingEntrepreneurs.Count != entrepreneurIds.Count)
            return NotFound("One or more entrepreneurs do not exist.");

        // ✅ Vérifier workshops
        var existingWorkshops = await _context.WorkshopSessions
            .Where(w => workshopIds.Contains(w.WorkshopSessionId))
            .Select(w => w.WorkshopSessionId)
            .ToListAsync();

        if (existingWorkshops.Count != workshopIds.Count)
            return NotFound("One or more workshops do not exist.");

        // ✅ Vérifier work modes
        var existingModes = await _context.WorkshopModes
            .Where(wm => modeIds.Contains(wm.WorkshopModeId))
            .Select(wm => wm.WorkshopModeId)
            .ToListAsync();

        if (existingModes.Count != modeIds.Count)
            return NotFound("One or more work modes do not exist.");

        // ✅ Récupérer les combinaisons existantes
        var existingCombinations = await _context.EntrepreneurWorkshopSessions
            .Where(ew => entrepreneurIds.Contains(ew.EntrepreneurId) &&
                        workshopIds.Contains(ew.WorkshopSessionId))
            .Select(ew => new { ew.EntrepreneurId, ew.WorkshopSessionId })
            .ToListAsync();

        // ✅ Filtrer les nouvelles inscriptions
        var newRecords = dto.registrations
            .Where(r => !existingCombinations
                .Any(ec => ec.EntrepreneurId == r.entrepreneurId &&
                        ec.WorkshopSessionId == r.workshopSessionId))
            .Select(r => new EntrepreneurWorkshopSession
            {
                EntrepreneurId = r.entrepreneurId,
                WorkshopSessionId = r.workshopSessionId,
                WorkshopModeId = r.workshopModeId,
                CreatedAt = DateTime.UtcNow
            })
            .ToList();

        // ✅ Insert en base
        if (newRecords.Any())
        {
            await _context.EntrepreneurWorkshopSessions.AddRangeAsync(newRecords);
            await _context.SaveChangesAsync();
        }

        return Ok(new
        {
            message = "Processing completed",
            addedCount = newRecords.Count,
            ignoredCount = dto.registrations.Count - newRecords.Count,
            addedRegistrations = newRecords.Select(r => new
            {
                r.EntrepreneurId,
                r.WorkshopSessionId,
                r.WorkshopModeId
            })
        });
    }
}