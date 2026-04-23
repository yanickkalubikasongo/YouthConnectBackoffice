using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;

namespace EquityYouthApp.Controllers
{
    [ApiController]
    [Route("api/training-session-attendances")]
    public class TrainingSessionAttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TrainingSessionAttendanceController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET ALL
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var attendances = await _context.TrainingSessionAttendances.ToListAsync();

            return Ok(new
            {
                success = true,
                message = "Attendances retrieved successfully",
                data = attendances
            });
        }

        // =========================
        // GET BY ID
        // =========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var attendance = await _context.TrainingSessionAttendances.FindAsync(id);

            if (attendance == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Attendance not found",
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success = true,
                message = "Attendance retrieved successfully",
                data = attendance
            });
        }

        // =========================
        // CREATE / UPDATE MULTIPLE
        // =========================
        [HttpPost("record-or-update-multiple")]
        public async Task<IActionResult> CreateOrUpdateMultiple([FromBody] TrainingSessionAttendanceBatchDto dto)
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

            if (dto.TrainingSessionId == Guid.Empty || dto.Attendances == null || !dto.Attendances.Any())
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid training session or attendances list"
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

            var session = await _context.TrainingSessions
                .Include(s => s.EntrepreneurTrainingSessions)
                .FirstOrDefaultAsync(s => s.TrainingSessionId == dto.TrainingSessionId);

            if (session == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Training session not found"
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

                var isRegistered = await _context.EntrepreneurTrainingSessions
                    .AnyAsync(x =>
                        x.EntrepreneurId == item.EntrepreneurId &&
                        x.TrainingSessionId == dto.TrainingSessionId);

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

                var existing = await _context.TrainingSessionAttendances
                    .FirstOrDefaultAsync(a =>
                        a.EntrepreneurId == item.EntrepreneurId &&
                        a.TrainingSessionId == dto.TrainingSessionId &&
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
                    var attendance = new TrainingSessionAttendance
                    {
                        AttendanceId = Guid.NewGuid(),
                        EntrepreneurId = item.EntrepreneurId,
                        TrainingSessionId = dto.TrainingSessionId,
                        IsPresent = item.IsPresent,
                        Minutes = minutes,
                        Date = dto.Date,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.TrainingSessionAttendances.Add(attendance);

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
                message = "Attendance processed successfully",
                data = results
            });
        }
    }
}