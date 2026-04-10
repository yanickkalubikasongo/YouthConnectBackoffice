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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainingSessionAttendance>>> GetAll()
        {
            var attendances = await _context.TrainingSessionAttendance.ToListAsync();
            return Ok(attendances);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TrainingSessionAttendance>> GetById(Guid id)
        {
            var attendance = await _context.TrainingSessionAttendance.FindAsync(id);
            if (attendance == null)
            {
                return NotFound();
            }
            return Ok(attendance);
        }

        [HttpPost("record-or-update-multiple")]
        public async Task<ActionResult> CreateOrUpdateMultiple([FromBody] TrainingSessionAttendanceBatchDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.TrainingSessionId == Guid.Empty || dto.Attendances == null || !dto.Attendances.Any())
                return BadRequest("Invalid training session or attendances list.");

            if (dto.Date > DateTime.UtcNow)
                return BadRequest("Attendance date cannot be in the future.");

            // 🔎 Récupérer la session
            var session = await _context.TrainingSessions
                .Include(s => s.EntrepreneurTrainingSessions)
                .FirstOrDefaultAsync(s => s.TrainingSessionId == dto.TrainingSessionId);

            if (session == null)
                return NotFound("Training session not found.");

            var results = new List<object>();

            foreach (var item in dto.Attendances)
            {
                if (item.EntrepreneurId == Guid.Empty)
                {
                    results.Add(new { item.EntrepreneurId, Status = "Error", Message = "Invalid Entrepreneur ID" });
                    continue;
                }

                // ✅ Vérifier inscription
                var isRegistered = await _context.EntrepreneurTrainingSessions
                    .AnyAsync(x => x.EntrepreneurId == item.EntrepreneurId &&
                                x.TrainingSessionId == dto.TrainingSessionId);

                if (!isRegistered)
                {
                    results.Add(new { item.EntrepreneurId, Status = "Error", Message = "Not registered" });
                    continue;
                }

                var minutes = item.IsPresent ? item.Minutes : 0;


                // 🔎 Vérifier existence
                var existing = await _context.TrainingSessionAttendance
                    .FirstOrDefaultAsync(a =>
                        a.EntrepreneurId == item.EntrepreneurId &&
                        a.TrainingSessionId == dto.TrainingSessionId &&
                        a.Date.Date == dto.Date.Date
                    );

                if (existing != null)
                {
                    // ✏️ UPDATE
                    existing.IsPresent = item.IsPresent;
                    existing.Minutes = minutes;
                    existing.Date = dto.Date;
                    existing.UpdatedAt = DateTime.UtcNow;

                    results.Add(new { item.EntrepreneurId, Status = "Updated", Message = "Updated successfully" });
                }
                else
                {
                    // ➕ CREATE
                    var attendance = new TrainingSessionAttendance
                    {
                        AttendanceId = Guid.NewGuid(),
                        EntrepreneurId = item.EntrepreneurId,
                        TrainingSessionId = dto.TrainingSessionId,
                        IsPresent = item.IsPresent,
                        Minutes = minutes,
                        Date = dto.Date,
                        CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow)
                    };

                    _context.TrainingSessionAttendance.Add(attendance);

                    results.Add(new { item.EntrepreneurId, Status = "Created", Message = "Created successfully" });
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