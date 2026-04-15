/*using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;
using EquityYouthApp.Services;

[ApiController]
[Route("api/entrepreneur-training-sessions")]
public class EntrepreneurTrainingSessionController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly EmailService _emailService;

    public EntrepreneurTrainingSessionController(AppDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EntrepreneurTrainSessionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // ✅ Extraire les IDs distincts
            var entrepreneurIds = dto.registrations.Select(r => r.entrepreneurId).Distinct().ToList();
            var sessionIds = dto.registrations.Select(r => r.trainingSessionId).Distinct().ToList();
            var modeIds = dto.registrations.Select(r => r.trainingModeId).Distinct().ToList();

            // ✅ Vérifier entrepreneurs
            var existingEntrepreneurs = await _context.Entrepreneurs
                .Where(e => entrepreneurIds.Contains(e.EntrepreneurId))
                .Select(e => e.EntrepreneurId)
                .ToListAsync();

            if (existingEntrepreneurs.Count != entrepreneurIds.Count)
                return NotFound("One or more entrepreneurs do not exist.");

            // ✅ Vérifier sessions
            var existingSessions = await _context.TrainingSessions
                .Where(s => sessionIds.Contains(s.TrainingSessionId))
                .Select(s => s.TrainingSessionId)
                .ToListAsync();

            if (existingSessions.Count != sessionIds.Count)
                return NotFound("One or more training sessions do not exist.");

            // ✅ Vérifier modes
            var existingModes = await _context.TrainingModes
                .Where(tm => modeIds.Contains(tm.TrainingModeId))
                .Select(tm => tm.TrainingModeId)
                .ToListAsync();

            if (existingModes.Count != modeIds.Count)
                return NotFound("One or more training modes do not exist.");

            // ✅ Combinaisons existantes
            var existingCombinations = await _context.EntrepreneurTrainingSessions
                .Where(etm => entrepreneurIds.Contains(etm.EntrepreneurId) &&
                            sessionIds.Contains(etm.TrainingSessionId))
                .Select(etm => new { etm.EntrepreneurId, etm.TrainingSessionId })
                .ToListAsync();

            // ✅ Nouveaux enregistrements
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

            // ✅ Save DB
            if (newRecords.Any())
            {
                await _context.EntrepreneurTrainingSessions.AddRangeAsync(newRecords);
                await _context.SaveChangesAsync();
            }

            // ==============================
            // 🔄 UPDATE STATUT ENTREPRENEURS
            // ==============================

            var statusId = Guid.Parse("2b3c4d5e-0006-4f5e-8b2c-666666666666");

            var entrepreneursToUpdateIds = newRecords
                .Select(r => r.EntrepreneurId)
                .Distinct()
                .ToList();

            var entrepreneursToUpdate = await _context.Entrepreneurs
                .Where(e => entrepreneursToUpdateIds.Contains(e.EntrepreneurId))
                .ToListAsync();

            foreach (var entrepreneur in entrepreneursToUpdate)
            {
                entrepreneur.EntrepreneurStatusId = statusId;
                entrepreneur.UpdatedAt = DateTime.UtcNow;
            }

            if (entrepreneursToUpdate.Any())
            {
                await _context.SaveChangesAsync();
            }

            // ==============================
            // 📩 NOTIFICATION EMAIL OPTIMISÉE
            // ==============================

            var enriched = newRecords
                .Join(_context.Entrepreneurs,
                    r => r.EntrepreneurId,
                    e => e.EntrepreneurId,
                    (r, e) => new { r, e })
                .Join(_context.TrainingSessions,
                    re => re.r.TrainingSessionId,
                    s => s.TrainingSessionId,
                    (re, s) => new { re, s })
                .ToList();

            var sessionsCache = await _context.TrainingSessions
                .Where(t => sessionIds.Contains(t.TrainingSessionId))
                .OrderBy(t => t.SessionOrder)
                .ToListAsync();

            foreach (var item in enriched)
            {
                var sessions = sessionsCache
                    .Where(t => t.TrainingModuleId == item.s.TrainingModuleId)
                    .ToList();

                var index = sessions.FindIndex(x => x.TrainingSessionId == item.s.TrainingSessionId);

                var sessionName = $"Session {index + 1}";

                if (!string.IsNullOrWhiteSpace(item.re.e.EmailEntrepreneur))
                {
                    try
                    {
                        var subject = "Inscription à une session de formation";

                        var body = $@"
                            <p>Bonjour ,</p>
                            <p>Votre inscription à une session de formation a été confirmée avec succès.</p>
                            <p><b>Session :</b> {sessionName}</p>
                            <br/>
                            <p>Merci.</p>
                        ";

                        await _emailService.SendEmailAsync(
                            item.re.e.EmailEntrepreneur,
                            subject,
                            body,
                            true
                        );
                    }
                    catch (Exception ex)
                    {
                        Serilog.Log.Logger
                            .ForContext("notification", true)
                            .Error(ex, "Email training failed for {Email}", item.re.e.EmailEntrepreneur);
                    }
                }
            }

            // COMMIT TRANSACTION
            await transaction.CommitAsync();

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
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            Serilog.Log.Error(ex, "Transaction failed");

            return StatusCode(500, "An error occurred while processing the request.");
        }
    }
}*/