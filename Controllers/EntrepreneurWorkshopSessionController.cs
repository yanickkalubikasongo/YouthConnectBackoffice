using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;
using EquityYouthApp.Services;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/entrepreneur-workshop-sessions")]
public class EntrepreneurWorkshopSessionController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly NotificationService _notificationService;
    private readonly IConfiguration _configuration;


    public EntrepreneurWorkshopSessionController(AppDbContext context, IConfiguration configuration, NotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
        _configuration = configuration;
    }

    //[Authorize(Policy = "EntrepreneurWorkshopSessionCreate")]
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EntrepreneurWorkshopSessionDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Invalid request data.",
                errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
            });
        }

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // ==============================
            // 🔎 IDS
            // ==============================
            var entrepreneurIds = dto.registrations.Select(r => r.entrepreneurId).Distinct().ToList();
            var workshopIds = dto.registrations.Select(r => r.workshopSessionId).Distinct().ToList();
            var modeIds = dto.registrations.Select(r => r.workshopModeId).Distinct().ToList();

            // ==============================
            // ✅ VALIDATION ENTREPRENEURS
            // ==============================
            var existingEntrepreneurs = await _context.Entrepreneurs
                .Where(e => entrepreneurIds.Contains(e.EntrepreneurId))
                .ToListAsync();

            if (existingEntrepreneurs.Count != entrepreneurIds.Count)
            {
                return NotFound(new
                {
                    success = false,
                    message = "One or more entrepreneurs do not exist."
                });
            }

            // ==============================
            // 🔐 CHECK STATUT APPROUVÉ
            // ==============================
            var approvedStatusId = Guid.Parse("2b3c4d5e-0001-4f5e-8b2c-111111111111");

            var approvedEntrepreneurs = await _context.EntrepreneurEntrepreneurStatuses
                .Where(x =>
                    entrepreneurIds.Contains(x.EntrepreneurId) &&
                    x.EntrepreneurStatusId == approvedStatusId &&
                    x.IsActive)
                .Select(x => x.EntrepreneurId)
                .Distinct()
                .ToListAsync();

            var notApproved = entrepreneurIds.Except(approvedEntrepreneurs).ToList();

            if (notApproved.Any())
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Some entrepreneurs are not approved for workshop registration.",
                    notApprovedEntrepreneurs = notApproved
                });
            }

            // ==============================
            // ✅ VALIDATION WORKSHOPS
            // ==============================
            var workshopsWithModules = await _context.WorkshopSessions
                .Where(w => workshopIds.Contains(w.WorkshopSessionId))
                .Include(w => w.Workshop) // ⚠️ Inclure la navigation
                .OrderBy(w => w.SessionOrder)
                .ToListAsync();

            if (workshopsWithModules.Count != workshopIds.Count)
            {
                return NotFound(new
                {
                    success = false,
                    message = "One or more workshops do not exist."
                });
            }

            // ==============================
            // ✅ VALIDATION MODES
            // ==============================
            var existingModes = await _context.WorkshopModes
                .Where(wm => modeIds.Contains(wm.WorkshopModeId))
                .Select(wm => wm.WorkshopModeId)
                .ToListAsync();

            if (existingModes.Count != modeIds.Count)
            {
                return NotFound(new
                {
                    success = false,
                    message = "One or more workshop modes do not exist."
                });
            }

            // ==============================
            // 🔁 EXISTING COMBINATIONS
            // ==============================
            var existingCombinations = await _context.EntrepreneurWorkshopSessions
                .Where(ew =>
                    entrepreneurIds.Contains(ew.EntrepreneurId) &&
                    workshopIds.Contains(ew.WorkshopSessionId))
                .Select(ew => new { ew.EntrepreneurId, ew.WorkshopSessionId })
                .ToListAsync();

            // ==============================
            // 🆕 NEW RECORDS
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

            if (newRecords.Any())
            {
                await _context.EntrepreneurWorkshopSessions.AddRangeAsync(newRecords);
                await _context.SaveChangesAsync();
            }

            // ==============================
            // 📩 EMAIL NOTIFICATIONS
            // ==============================
            // Créer dictionnaire pour un accès rapide aux workshops et entrepreneurs
            var workshopsDict = workshopsWithModules.ToDictionary(w => w.WorkshopSessionId);
            var entrepreneursDict = existingEntrepreneurs.ToDictionary(e => e.EntrepreneurId);

            foreach (var record in newRecords)
            {
                if (!workshopsDict.TryGetValue(record.WorkshopSessionId, out var workshopSession))
                    continue;

                if (!entrepreneursDict.TryGetValue(record.EntrepreneurId, out var entrepreneur))
                    continue;

                // Sécurité si le module est null
                if (workshopSession.Workshop == null)
                    continue;

                // Déterminer le numéro du workshop dans le module
                var moduleSessions = workshopsWithModules
                    .Where(w => w.WorkshopId == workshopSession.WorkshopId)
                    .OrderBy(w => w.SessionOrder)
                    .ToList();

                var index = moduleSessions.FindIndex(w => w.WorkshopSessionId == workshopSession.WorkshopSessionId);
                var sessionName = $"Workshop {index + 1}";

                var workshopName = workshopSession.Workshop.WorkshopTitle;
                var body = $"{workshopName} / {sessionName}";

                if (!string.IsNullOrWhiteSpace(entrepreneur.EmailEntrepreneur))
                {
                    await _notificationService.SendAsync(
                        entrepreneur.EmailEntrepreneur,
                        body,
                        "fr",
                        _configuration.GetSection("NotificationService:TemplateCodeWorkshop").Value!,
                        "WORKSHOP"
                    );
                }
            }

            // ==============================
            // COMMIT
            // ==============================
            await transaction.CommitAsync();

            return Ok(new
            {
                success = true,
                message = "Processing completed successfully.",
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

            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while processing the request."
            });
        }
    }
}