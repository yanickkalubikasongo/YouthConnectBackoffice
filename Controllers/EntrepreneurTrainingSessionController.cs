using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;
using EquityYouthApp.Services;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/entrepreneur-training-sessions")]
public class EntrepreneurTrainingSessionController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly NotificationService _notificationService;
    private readonly IConfiguration _configuration;

    public EntrepreneurTrainingSessionController(AppDbContext context,IConfiguration configuration, NotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
        _configuration = configuration;
    }

    //[Authorize(Policy = "EntrepreneurTrainingSessionCreate")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EntrepreneurTrainSessionDto dto)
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

        try
        {
            // =====================
            // IDS EXTRACTION
            // =====================
            var entrepreneurIds = dto.registrations.Select(r => r.entrepreneurId).Distinct().ToList();
            var sessionIds = dto.registrations.Select(r => r.trainingSessionId).Distinct().ToList();
            var modeIds = dto.registrations.Select(r => r.trainingModeId).Distinct().ToList();

            // =====================
            // VALIDATION ENTREPRENEURS
            // =====================
            var existingEntrepreneurs = await _context.Entrepreneurs
                .Where(e => entrepreneurIds.Contains(e.EntrepreneurId))
                .Select(e => e.EntrepreneurId)
                .ToListAsync();

            if (existingEntrepreneurs.Count != entrepreneurIds.Count)
            {
                return NotFound(new
                {
                    success = false,
                    message = "One or more entrepreneurs do not exist."
                });
            }

            // =====================
            // VERIFICATION STATUT APPROUVÉ
            // =====================
            var approvedStatusId = Guid.Parse("2b3c4d5e-0001-4f5e-8b2c-111111111111");

            var approvedEntrepreneurs = await _context.EntrepreneurEntrepreneurStatuses
                .Where(x =>
                    entrepreneurIds.Contains(x.EntrepreneurId) &&
                    x.EntrepreneurStatusId == approvedStatusId &&
                    x.IsActive)
                .Select(x => x.EntrepreneurId)
                .Distinct()
                .ToListAsync();

            var notApproved = entrepreneurIds
                .Except(approvedEntrepreneurs)
                .ToList();

            if (notApproved.Any())
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Some entrepreneurs are not approved for training.",
                    notApprovedEntrepreneurs = notApproved
                });
            }

            // =====================
            // VALIDATION SESSION
            // =====================
            var existingSessions = await _context.TrainingSessions
                .Where(s => sessionIds.Contains(s.TrainingSessionId))
                .Select(s => s.TrainingSessionId)
                .ToListAsync();

            if (existingSessions.Count != sessionIds.Count)
            {
                return NotFound(new
                {
                    success = false,
                    message = "One or more training sessions do not exist."
                });
            }

            // =====================
            // VALIDATION MODES
            // =====================
            var modeIdsExisting = await _context.TrainingModes
                .Where(tm => modeIds.Contains(tm.TrainingModeId))
                .Select(tm => tm.TrainingModeId)
                .ToListAsync();

            if (modeIdsExisting.Count != modeIds.Count)
            {
                return NotFound(new
                {
                    success = false,
                    message = "One or more training modes do not exist."
                });
            }

            // =====================
            // EXISTING COMBINATIONS
            // =====================
            var existingCombinations = await _context.EntrepreneurTrainingSessions
                .Where(etm =>
                    entrepreneurIds.Contains(etm.EntrepreneurId) &&
                    sessionIds.Contains(etm.TrainingSessionId))
                .Select(etm => new { etm.EntrepreneurId, etm.TrainingSessionId })
                .ToListAsync();

            // =====================
            // NEW RECORDS
            // =====================
            var newRecords = dto.registrations
                .Where(r => !existingCombinations.Any(ec =>
                    ec.EntrepreneurId == r.entrepreneurId &&
                    ec.TrainingSessionId == r.trainingSessionId))
                .Select(r => new EntrepreneurTrainingSession
                {
                    EntrepreneurId = r.entrepreneurId,
                    TrainingSessionId = r.trainingSessionId,
                    TrainingModeId = r.trainingModeId,
                    CreatedAt = DateTime.UtcNow
                })
                .ToList();

            if (newRecords.Any())
            {
                await _context.EntrepreneurTrainingSessions.AddRangeAsync(newRecords);
                await _context.SaveChangesAsync();
            }

            // =====================
            // EMAIL NOTIFICATIONS
            // =====================

            // Récupérer les IDs de sessions des nouveaux enregistrements
            var sessionId = newRecords.Select(r => r.TrainingSessionId).Distinct().ToList();
            var entrepreneurId = newRecords.Select(r => r.EntrepreneurId).Distinct().ToList();

            // Charger les sessions avec leur module associé
            var sessionsWithModules = await _context.TrainingSessions
                .Where(s => sessionId.Contains(s.TrainingSessionId))
                .Include(s => s.TrainingModule) 
                .OrderBy(s => s.SessionOrder)
                .ToListAsync();

            // Charger les entrepreneurs concernés
            var entrepreneurs = await _context.Entrepreneurs
                .Where(e => entrepreneurId.Contains(e.EntrepreneurId))
                .ToListAsync();

            // Créer un dictionnaire pour un accès rapide
            var sessionsDict = sessionsWithModules.ToDictionary(s => s.TrainingSessionId);
            var entrepreneursDict = entrepreneurs.ToDictionary(e => e.EntrepreneurId);

            // Parcourir les nouveaux enregistrements
            foreach (var record in newRecords)
            {
                if (!sessionsDict.TryGetValue(record.TrainingSessionId, out var session))
                    continue; // Sécurité au cas où

                if (!entrepreneursDict.TryGetValue(record.EntrepreneurId, out var entrepreneur))
                    continue; // Sécurité au cas où

                // S'assurer que le module n'est pas null
                if (session.TrainingModule == null)
                    continue; // Ou logger un warning si nécessaire

                // Déterminer le nom de la session (Session 1, Session 2...)
                var moduleSessions = sessionsWithModules
                    .Where(s => s.TrainingModuleId == session.TrainingModuleId)
                    .OrderBy(s => s.SessionOrder)
                    .ToList();

                var index = moduleSessions.FindIndex(s => s.TrainingSessionId == session.TrainingSessionId);
                var sessionName = $"Session {index + 1}";

                var moduleName = session.TrainingModule.TrainingTitle;

                var body = $"{moduleName} / {sessionName}";

                if (!string.IsNullOrWhiteSpace(entrepreneur.EmailEntrepreneur))
                {
                    await _notificationService.SendAsync(
                        entrepreneur.EmailEntrepreneur,
                        body,
                        "fr",
                        _configuration.GetSection("NotificationService:TemplateCodeTraining").Value!,
                        "TRAINING"
                    );
                }
            }

            return Ok(new
            {
                success = true,
                message = "Processing completed successfully.",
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
            Serilog.Log.Error(ex, "Transaction failed");

            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while processing the request."
            });
        }
    }
}