using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Data;
using EquityYouthApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/entrepreneur-status")]
public class EntrepreneurStatusController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly EntrepreneurService _service;
    private readonly NotificationService _notificationService;
    private readonly IConfiguration _configuration;

    public EntrepreneurStatusController(AppDbContext context, IConfiguration configuration, NotificationService notificationService, EntrepreneurService service)
    {
        _context = context;
        _service = service;
        _notificationService = notificationService;
        _configuration = configuration;
    }

    // 🔹 Récupérer un statut par ID
    //[Authorize(Policy = "EntrepreneurStatusView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var status = _context.EntrepreneurStatuses
            .Where(s => s.EntrepreneurStatusId == id)
            .Select(s => new
            {
                s.EntrepreneurStatusId,
                s.EntrepreneurStatusName
               // EntrepreneursCount = s.en
            })
            .FirstOrDefault();

        if (status == null)
            return NotFound(new { message = "Entrepreneur status not found." });

        return Ok(status);
    }

    // 🔹 Lister tous les statuts
    //[Authorize(Policy = "EntrepreneurStatusView")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var statuses = _context.EntrepreneurStatuses
            .Select(s => new
            {
                s.EntrepreneurStatusId,
                s.EntrepreneurStatusName
              //  EntrepreneursCount = s.Entrepreneurs.Count
            })
            .ToList();

        return Ok(statuses);
    }

    //[Authorize(Policy = "EntrepreneurStatusCreate")]
    [HttpPost]
    public async Task<IActionResult> Status(UpdateEntrepreneurStatusDto dto)
    {
        if (dto.Action == Guid.Empty)
        {
            return BadRequest(new { message = "Action is required." });
        }

        var entrepreneurs = _context.Entrepreneurs
            .Where(e => dto.EntrepreneurIds.Contains(e.EntrepreneurId))
            .Include(e => e.EntrepreneurEntrepreneurStatuses)
            .ToList();

        if (!entrepreneurs.Any())
        {
            return NotFound(new { message = "No entrepreneurs found." });
        }

        var notifications = new List<(string Email, string Body)>();

       // using var transaction = await _context.Database.BeginTransactionAsync();

        foreach (var entrepreneur in entrepreneurs)
        {
            string body;

            // =====================
            // APPROVE
            // =====================
            if (dto.Action == EntrepreneurService.Approve)
            {
                if (!_service.IsEnrolled(entrepreneur))
                {
                    return BadRequest(new
                    {
                        message = $"Entrepreneur {entrepreneur.EntrepreneurId} must be Enrolled first."
                    });
                }

                _service.ActivateStatus(entrepreneur, EntrepreneurService.Approved);
                body = "Approuvé";
            }

            // =====================
            // CERTIFY
            // =====================
            else if (dto.Action == EntrepreneurService.Certify)
            {
                if (!(_service.IsEnrolled(entrepreneur) && _service.IsApproved(entrepreneur) && _service.IsTrainingCompleted(entrepreneur)))
                {
                    return BadRequest(new
                    {
                        message = $"Entrepreneur {entrepreneur.EntrepreneurId} must be Enrolled, Approved and Trained."
                    });
                }

                _service.ActivateStatus(entrepreneur, EntrepreneurService.Certified);
                body = "Certifié";
            }

            // =====================
            // COMPLETED TRAINING
            // =====================
            else if (dto.Action == EntrepreneurService.CompleteTraining)
            {
                if (!(_service.IsEnrolled(entrepreneur) && _service.IsApproved(entrepreneur)))
                {
                    return BadRequest(new
                    {
                        message = $"Entrepreneur {entrepreneur.EntrepreneurId} must be Enrolled and Approved."
                    });
                }

                _service.ActivateStatus(entrepreneur, EntrepreneurService.CompletedTraining);
                body = "Formation achevée";
            }

            // =====================
            // OPEN BANK ACCOUNT
            // =====================
            else if (dto.Action == EntrepreneurService.OpenBankAccount)
            {
                _service.ActivateStatus(entrepreneur, EntrepreneurService.BankOpened);
                body = "Compte bancaire ouvert";
            }
            else
            {
                return BadRequest(new { message = "Invalid action." });
            }

            // On stocke les notifications pour les envoyer après SaveChanges
            notifications.Add((entrepreneur.EmailEntrepreneur, body));
        }

        // Sauvegarde atomique de tous les changements
        await _context.SaveChangesAsync();
      //  await transaction.CommitAsync();

        // Envoi des notifications après la confirmation en DB
        foreach (var (email, body) in notifications)
        {
            await _notificationService.SendAsync(
                email,
                body,
                "fr",
                _configuration.GetSection("NotificationService:TemplateCodeUpdateStatus").Value!,
                "STATUS"
            );
        }

        return Ok(new
        {
            message = "Status updated successfully."
        });
    }
}