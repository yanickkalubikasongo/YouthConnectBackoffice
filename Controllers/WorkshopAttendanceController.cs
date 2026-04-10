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

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] WorkshopAttendanceFromDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Vérifier si l'entrepreneur est inscrit à ce workshop
            var isRegistered = await _context.EntrepreneurWorkshopSessions
                .AnyAsync(x =>
                    x.EntrepreneurId == dto.entrepreneurId &&
                    x.WorkshopSessionId == dto.workshopId
                );

            if (!isRegistered)
            {
                return BadRequest("Entrepreneur is not registered for this workshop.");
            }

            // Vérifier doublon (même jour)
            var existingAttendance = await _context.WorkshopSessionAttendances
                .FirstOrDefaultAsync(a =>
                    a.EntrepreneurId == dto.entrepreneurId &&
                    a.WorkshopSessionId == dto.workshopId &&
                    a.Date.Date == dto.date.Date
                );

            if (existingAttendance != null)
            {
                return Conflict("Attendance has already been marked for this day.");
            }

            var attendance = new WorkshopSessionAttendance
            {
                AttendanceId = Guid.NewGuid(),
                EntrepreneurId = dto.entrepreneurId,
                WorkshopSessionId = dto.workshopId,
                IsPresent = dto.isPresent,
                Date = dto.date,
                Minutes = dto.minutes,
                CreatedAt = DateTime.UtcNow  
            };

            _context.WorkshopSessionAttendances.Add(attendance);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
            }

            return CreatedAtAction(nameof(GetById), new { id = attendance.AttendanceId }, attendance);
        }
    }
}