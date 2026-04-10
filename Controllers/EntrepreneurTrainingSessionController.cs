using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;

[ApiController]
[Route("api/entrepreneur-training-sessions")]
public class EntrepreneurTrainingSessionController : ControllerBase
{
    private readonly AppDbContext _context;

    public EntrepreneurTrainingSessionController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EntrepreneurTrainSessionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // ✅ Extraire les IDs distincts
        var entrepreneurIds = dto.registrations.Select(r => r.entrepreneurId).Distinct().ToList();
        var sessionIds = dto.registrations.Select(r => r.trainingSessionId).Distinct().ToList();
        var modeIds = dto.registrations.Select(r => r.trainingModeId).Distinct().ToList();

        // ✅ Vérifier que tous les entrepreneurs existent
        var existingEntrepreneurs = await _context.Entrepreneurs
            .Where(e => entrepreneurIds.Contains(e.EntrepreneurId))
            .Select(e => e.EntrepreneurId)
            .ToListAsync();

        if (existingEntrepreneurs.Count != entrepreneurIds.Count)
            return NotFound("One or more entrepreneurs do not exist.");

        // ✅ Vérifier que tous les modules existent
        var existingSessions = await _context.TrainingSessions
            .Where(m => sessionIds.Contains(m.TrainingSessionId))
            .Select(m => m.TrainingModuleId)
            .ToListAsync();

        if (existingSessions.Count != sessionIds.Count)
            return NotFound("One or more training modules do not exist.");

        // ✅ Vérifier que tous les modes existent
        var existingModes = await _context.TrainingModes
            .Where(tm => modeIds.Contains(tm.TrainingModeId))
            .Select(tm => tm.TrainingModeId)
            .ToListAsync();

        if (existingModes.Count != modeIds.Count)
            return NotFound("One or more training modes do not exist.");

        // ✅ Récupérer toutes les combinaisons existantes côté DB
        var existingCombinations = await _context.EntrepreneurTrainingSessions
            .Where(etm => entrepreneurIds.Contains(etm.EntrepreneurId) &&
                          sessionIds.Contains(etm.TrainingSessionId))
            .Select(etm => new { etm.EntrepreneurId, etm.TrainingSessionId })
            .ToListAsync();

        // ✅ Filtrer les nouvelles inscriptions qui n’existent pas encore
        var newRecords = dto.registrations
            .Where(r => !existingCombinations
                .Any(ec => ec.EntrepreneurId == r.entrepreneurId &&
                           ec.TrainingSessionId == r.trainingSessionId))
            .Select(r => new EntrepreneurTrainingSession
            {
                EntrepreneurId = r.entrepreneurId,
                TrainingSessionId = r.trainingSessionId,
                TrainingModeId = r.trainingModeId,
                CreatedAt = DateTime.UtcNow
            })
            .ToList();

        // ✅ Ajouter en base
        if (newRecords.Any())
        {
            await _context.EntrepreneurTrainingSessions.AddRangeAsync(newRecords);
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
                r.TrainingSessionId,
                r.TrainingModeId
            })
        });
    }
}