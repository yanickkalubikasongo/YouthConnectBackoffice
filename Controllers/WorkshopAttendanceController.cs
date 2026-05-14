using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using EquityYouthApp.Services;
using Microsoft.AspNetCore.Authorization;

namespace EquityYouthApp.Controllers
{
    [ApiController]
    [Route("api/workshop-attendances")]
    public class WorkshopAttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IConfiguration _configuration;

        public WorkshopAttendanceController(AppDbContext context, IConfiguration configuration, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
            _configuration = configuration;
        }

        // =========================
        // GET ALL
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var attendances = await _context.WorkshopSessionAttendances.ToListAsync();

            return Ok(new
            {
                success = true,
                message = "Workshop attendances retrieved successfully",
                data = attendances
            });
        }

        // =========================
        // GET BY ID
        // =========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var attendance = await _context.WorkshopSessionAttendances.FindAsync(id);

            if (attendance == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Workshop attendance not found",
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success = true,
                message = "Workshop attendance retrieved successfully",
                data = attendance
            });
        }

        // =========================
        // UPSERT MULTIPLE
        // =========================
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateMultiple([FromBody] WorkshopAttendanceBatchDto dto)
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
                    success = false,
                    message = "Validation error",
                    errors
                });
            }

            if (dto.WorkshopSessionId == Guid.Empty || dto.Attendances == null || !dto.Attendances.Any())
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid workshop session or attendances list"
                });
            }

            if (dto.Date > DateTime.UtcNow)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Attendance date cannot be in the future"
                });
            }

            var session = await _context.WorkshopSessions
                .Include(w => w.EntrepreneurWorkshopSessions)
                .Include(w => w.Workshop) // <-- ajout pour éviter NullReferenceException
                .FirstOrDefaultAsync(w => w.WorkshopSessionId == dto.WorkshopSessionId);

            if (session == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Workshop session not found"
                });
            }

            var results = new List<object>();

            foreach (var item in dto.Attendances)
            {
                if (item.EntrepreneurId == Guid.Empty)
                {
                    results.Add(new
                    {
                        item.EntrepreneurId,
                        status = "error",
                        message = "Invalid Entrepreneur ID"
                    });
                    continue;
                }

                var isRegistered = await _context.EntrepreneurWorkshopSessions
                    .AnyAsync(x =>
                        x.EntrepreneurId == item.EntrepreneurId &&
                        x.WorkshopSessionId == dto.WorkshopSessionId
                    );

                if (!isRegistered)
                {
                    results.Add(new
                    {
                        item.EntrepreneurId,
                        status = "error",
                        message = "Not registered"
                    });
                    continue;
                }

                var minutes = item.IsPresent ? item.Minutes : 0;

                var existing = await _context.WorkshopSessionAttendances
                    .FirstOrDefaultAsync(a =>
                        a.EntrepreneurId == item.EntrepreneurId &&
                        a.WorkshopSessionId == dto.WorkshopSessionId &&
                        a.Date.Date == dto.Date.Date
                    );

                if (existing != null)
                {
                    existing.IsPresent = item.IsPresent;
                    existing.Minutes = minutes;
                    existing.Date = dto.Date;
                    existing.UpdatedAt = DateTime.UtcNow;

                    results.Add(new
                    {
                        item.EntrepreneurId,
                        status = "updated",
                        message = "Updated successfully"
                    });
                }
                else
                {
                    var attendance = new WorkshopSessionAttendance
                    {
                        AttendanceId = Guid.NewGuid(),
                        EntrepreneurId = item.EntrepreneurId,
                        WorkshopSessionId = dto.WorkshopSessionId,
                        IsPresent = item.IsPresent,
                        Minutes = minutes,
                        Date = dto.Date,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.WorkshopSessionAttendances.Add(attendance);

                    results.Add(new
                    {
                        item.EntrepreneurId,
                        status = "created",
                        message = "Created successfully"
                    });
                }
            }

            try
            {
                await _context.SaveChangesAsync();

                // --- Send emails after saving ---
                foreach (var item in dto.Attendances)
                {
                    if (item.EntrepreneurId != Guid.Empty)
                    {
                        var entrepreneur = await _context.Entrepreneurs
                            .FirstOrDefaultAsync(e => e.EntrepreneurId == item.EntrepreneurId);

                        // Vérification du workshop pour éviter NullReferenceException
                        if (entrepreneur != null && session.Workshop != null)
                        {
                            var body = $@" {session.Workshop.WorkshopTitle} du {dto.Date:yyyy-MM-dd}";

                            await _notificationService.SendAsync(
                                entrepreneur.EmailEntrepreneur,
                                body,
                                "fr",
                                _configuration.GetSection("NotificationService:TemplateCodePresenceWorkshop").Value!,
                                "PRESENCE_WORKSHOP"
                            );
                        }
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Database error",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = "Workshop attendance processed successfully",
                data = results
            });
        }
    }
}