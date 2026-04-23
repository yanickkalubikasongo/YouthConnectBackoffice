using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;

namespace EquityYouthApp.Controllers
{
    [ApiController]
    [Route("api/workshop-attendances")]
    public class WorkshopAttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkshopAttendanceController(AppDbContext context)
        {
            _context = context;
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
        [HttpPost("record-or-update-multiple")]
        public async Task<IActionResult> CreateOrUpdateMultiple([FromBody] WorkshopAttendanceBatchDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Validation error",
                    errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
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

            var workshop = await _context.WorkshopSessions
                .Include(w => w.EntrepreneurWorkshopSessions)
                .FirstOrDefaultAsync(w => w.WorkshopSessionId == dto.WorkshopSessionId);

            if (workshop == null)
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