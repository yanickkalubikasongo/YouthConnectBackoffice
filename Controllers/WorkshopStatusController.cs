using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace EquityYouthApp.Controllers
{
    [ApiController]
    [Route("api/workshop-statuses")]
    public class WorkshopStatusController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkshopStatusController(AppDbContext context)
        {
            _context = context;
        }

        //[Authorize(Policy = "WorkshopSessionsView")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkshopStatusReadDto>>> GetAll()
        {
            var statuses = await _context.WorkshopStatuses
                .AsNoTracking()
                .Select(s => new WorkshopStatusReadDto
                {
                    WorkshopStatusId = s.WorkshopStatusId,
                    WorkshopStatusName = s.WorkshopStatusName,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                })
                .ToListAsync();

            // Retourner les données sous forme JSON
            return Ok(new { data = statuses });
        }
        
        //[Authorize(Policy = "WorkshopSessionsView")]
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkshopStatusReadDto>> GetById(Guid id)
        {
            var status = await _context.WorkshopStatuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.WorkshopStatusId == id);

            if (status == null)
                return NotFound(new { message = $"Workshop status with ID {id} was not found." });

            var dto = new WorkshopStatusReadDto
            {
                WorkshopStatusId = status.WorkshopStatusId,
                WorkshopStatusName = status.WorkshopStatusName,
                CreatedAt = status.CreatedAt,
                UpdatedAt = status.UpdatedAt
            };

            return Ok(new { data = dto });
        }

        //[Authorize(Policy = "WorkshopSessionsCreate")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WorkshopStatusCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid model data.", errors = ModelState });

            var exists = await _context.WorkshopStatuses
                .AnyAsync(x => x.WorkshopStatusName == dto.WorkshopStatusName);

            if (exists)
                return Conflict(new { message = "A workshop status with this name already exists." });

            var status = new WorkshopStatus
            {
                WorkshopStatusName = dto.WorkshopStatusName,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.WorkshopStatuses.Add(status);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = status.WorkshopStatusId },
                new { data = new WorkshopStatusReadDto
                    {
                        WorkshopStatusId = status.WorkshopStatusId,
                        WorkshopStatusName = status.WorkshopStatusName,
                        CreatedAt = status.CreatedAt,
                        UpdatedAt = status.UpdatedAt
                    }
                });
        }

        //[Authorize(Policy = "WorkshopSessionsUpdate")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] WorkshopStatusUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid model data.", errors = ModelState });

            var status = await _context.WorkshopStatuses
                .FirstOrDefaultAsync(x => x.WorkshopStatusId == id);

            if (status == null)
                return NotFound(new { message = $"Workshop status with ID {id} was not found." });

            var duplicate = await _context.WorkshopStatuses
                .AnyAsync(x => x.WorkshopStatusName == dto.WorkshopStatusName && x.WorkshopStatusId != id);

            if (duplicate)
                return Conflict(new { message = "Another workshop status with this name already exists." });

            status.WorkshopStatusName = dto.WorkshopStatusName;
            status.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Workshop status updated successfully." });
        }
    }
}