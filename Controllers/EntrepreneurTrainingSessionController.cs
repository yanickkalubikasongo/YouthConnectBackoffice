using Microsoft.AspNetCore.Mvc;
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
            // VALIDATION SESSIONS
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
                            <p>Bonjour,</p>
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

            // =====================
            // COMMIT
            // =====================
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
                    r.TrainingSessionId,
                    r.TrainingModeId
                })
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            Serilog.Log.Error(ex, "Transaction failed");

            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while processing the request."
            });
        }
    }
}