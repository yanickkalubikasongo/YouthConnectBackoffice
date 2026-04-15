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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkshopSessionAttendance>>> GetAll()
        {
            var attendances = await _context.WorkshopSessionAttendances.ToListAsync();
            return Ok(attendances);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkshopSessionAttendance>> GetById(Guid id)
        {
            var attendance = await _context.WorkshopSessionAttendances.FindAsync(id);
            if (attendance == null)
            {
                return NotFound();
            }
            return Ok(attendance);
        }

        [HttpPost("record-or-update-multiple")]
        public async Task<ActionResult> CreateOrUpdateMultiple([FromBody] WorkshopAttendanceBatchDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.WorkshopSessionId == Guid.Empty || dto.Attendances == null || !dto.Attendances.Any())
                return BadRequest("Invalid workshop session or attendances list.");

            if (dto.Date > DateTime.UtcNow)
                return BadRequest("Attendance date cannot be in the future.");

            // 🔎 Vérifier existence workshop session
            var workshop = await _context.WorkshopSessions
                .Include(w => w.EntrepreneurWorkshopSessions)
                .FirstOrDefaultAsync(w => w.WorkshopSessionId == dto.WorkshopSessionId);

            if (workshop == null)
                return NotFound("Workshop session not found.");

            var results = new List<object>();

            foreach (var item in dto.Attendances)
            {
                if (item.EntrepreneurId == Guid.Empty)
                {
                    results.Add(new
                    {
                        item.EntrepreneurId,
                        Status = "Error",
                        Message = "Invalid Entrepreneur ID"
                    });
                    continue;
                }

                // 🔎 Vérifier inscription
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
                        Status = "Error",
                        Message = "Not registered"
                    });
                    continue;
                }

                var minutes = item.IsPresent ? item.Minutes : 0;

                // 🔎 Vérifier existence attendance (upsert)
                var existing = await _context.WorkshopSessionAttendances
                    .FirstOrDefaultAsync(a =>
                        a.EntrepreneurId == item.EntrepreneurId &&
                        a.WorkshopSessionId == dto.WorkshopSessionId &&
                        a.Date.Date == dto.Date.Date
                    );

                if (existing != null)
                {
                    // ✏️ UPDATE
                    existing.IsPresent = item.IsPresent;
                    existing.Minutes = minutes;
                    existing.Date = dto.Date;
                    existing.UpdatedAt = DateTime.UtcNow;

                    results.Add(new
                    {
                        item.EntrepreneurId,
                        Status = "Updated",
                        Message = "Updated successfully"
                    });
                }
                else
                {
                    // ➕ CREATE
                    var attendance = new WorkshopSessionAttendance
                    {
                        AttendanceId = Guid.NewGuid(),
                        EntrepreneurId = item.EntrepreneurId,
                        WorkshopSessionId = dto.WorkshopSessionId,
                        IsPresent = item.IsPresent,
                        Minutes = minutes,
                        Date = dto.Date,
                        CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
                    };

                    _context.WorkshopSessionAttendances.Add(attendance);

                    results.Add(new
                    {
                        item.EntrepreneurId,
                        Status = "Created",
                        Message = "Created successfully"
                    });
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
            }

            return Ok(results);
        }
    }
}