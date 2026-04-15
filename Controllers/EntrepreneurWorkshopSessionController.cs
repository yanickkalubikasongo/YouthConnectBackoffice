/*using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;
using EquityYouthApp.Services;

[ApiController]
[Route("api/entrepreneur-workshop-sessions")]
public class EntrepreneurWorkshopSessionController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly EmailService _emailService;

    public EntrepreneurWorkshopSessionController(AppDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EntrepreneurWorkshopSessionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // ==============================
            // 🔎 EXTRACTION IDS DISTINCTS
            // ==============================
            var entrepreneurIds = dto.registrations.Select(r => r.entrepreneurId).Distinct().ToList();
            var workshopIds = dto.registrations.Select(r => r.workshopSessionId).Distinct().ToList();
            var modeIds = dto.registrations.Select(r => r.workshopModeId).Distinct().ToList();

            // ==============================
            // ✅ VALIDATION ENTREPRENEURS
            // ==============================
            var existingEntrepreneurs = await _context.Entrepreneurs
                .Where(e => entrepreneurIds.Contains(e.EntrepreneurId))
                .Select(e => e.EntrepreneurId)
                .ToListAsync();

            if (existingEntrepreneurs.Count != entrepreneurIds.Count)
                return NotFound("One or more entrepreneurs do not exist.");

            // ==============================
            // ✅ VALIDATION WORKSHOPS
            // ==============================
            var existingWorkshops = await _context.WorkshopSessions
                .Where(w => workshopIds.Contains(w.WorkshopSessionId))
                .Select(w => w.WorkshopSessionId)
                .ToListAsync();

            if (existingWorkshops.Count != workshopIds.Count)
                return NotFound("One or more workshops do not exist.");

            // ==============================
            // ✅ VALIDATION MODES
            // ==============================
            var existingModes = await _context.WorkshopModes
                .Where(wm => modeIds.Contains(wm.WorkshopModeId))
                .Select(wm => wm.WorkshopModeId)
                .ToListAsync();

            if (existingModes.Count != modeIds.Count)
                return NotFound("One or more workshop modes do not exist.");

            // ==============================
            // 🔁 COMBINAISONS EXISTANTES
            // ==============================
            var existingCombinations = await _context.EntrepreneurWorkshopSessions
                .Where(ew => entrepreneurIds.Contains(ew.EntrepreneurId) &&
                            workshopIds.Contains(ew.WorkshopSessionId))
                .Select(ew => new { ew.EntrepreneurId, ew.WorkshopSessionId })
                .ToListAsync();

            // ==============================
            // 🆕 NOUVEAUX ENREGISTREMENTS
            // ==============================
            var newRecords = dto.registrations
                .Where(r => !existingCombinations.Any(ec =>
                    ec.EntrepreneurId == r.entrepreneurId &&
                    ec.WorkshopSessionId == r.workshopSessionId))
                .Select(r => new EntrepreneurWorkshopSession
                {
                    EntrepreneurId = r.entrepreneurId,
                    WorkshopSessionId = r.workshopSessionId,
                    WorkshopModeId = r.workshopModeId,
                    CreatedAt = DateTime.UtcNow
                })
                .ToList();

            // ==============================
            // 💾 SAVE DB
            // ==============================
            if (newRecords.Any())
            {
                await _context.EntrepreneurWorkshopSessions.AddRangeAsync(newRecords);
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
            // 📩 EMAIL (OPTIMISÉ)
            // ==============================

            var workshopCache = await _context.WorkshopSessions
                .Where(w => workshopIds.Contains(w.WorkshopSessionId))
                .OrderBy(w => w.SessionOrder)
                .ToListAsync();

            var enriched = newRecords
                .Join(_context.Entrepreneurs,
                    r => r.EntrepreneurId,
                    e => e.EntrepreneurId,
                    (r, e) => new { r, e })
                .Join(_context.WorkshopSessions,
                    re => re.r.WorkshopSessionId,
                    w => w.WorkshopSessionId,
                    (re, w) => new { re, w })
                .ToList();

            foreach (var item in enriched)
            {
                var sessions = workshopCache
                    .Where(x => x.WorkshopSessionId == item.w.WorkshopSessionId)
                    .ToList();

                var index = sessions.FindIndex(x => x.WorkshopSessionId == item.w.WorkshopSessionId);

                var workshopName = $"Workshop {index + 1}";

                if (!string.IsNullOrWhiteSpace(item.re.e.EmailEntrepreneur))
                {
                    try
                    {
                        var subject = "Inscription à un workshop";

                        var body = $@"
                            <p>Bonjour <b>{item.re.e.FirstName}</b>,</p>
                            <p>Votre inscription à un workshop a été confirmée avec succès.</p>
                            <p><b>Workshop :</b> {workshopName}</p>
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
                            .Error(ex, "Workshop email failed for {Email}", item.re.e.EmailEntrepreneur);
                    }
                }
            }

            // ✅ COMMIT
            await transaction.CommitAsync();

            // ==============================
            // 📤 RESPONSE
            // ==============================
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
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            Serilog.Log.Error(ex, "Workshop transaction failed");

            return StatusCode(500, "An error occurred while processing the request.");
        }
    }
} */