using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using EquityYouthApp.Models;
using EquityYouthApp.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace EquityYouthApp.Controllers
{
    [ApiController]
    [Route("api/training-statuses")]
    public class TrainingStatusController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TrainingStatusController(AppDbContext context)
        {
            _context = context;
        }

        //[Authorize(Policy = "TrainingSessionsView")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainingStatusReadDto>>> GetAll()
        {
            var statuses = await _context.TrainingStatuses
                .AsNoTracking()
                .Select(s => new TrainingStatusReadDto
                {
                    TrainingStatusId = s.TrainingStatusId,
                    TrainingStatusName = s.TrainingStatusName,
                    //CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                })
                .ToListAsync();

            return Ok(statuses);
        }
        //[Authorize(Policy = "TrainingSessionsView")]
        [HttpGet("{id}")]
        public async Task<ActionResult<TrainingStatusReadDto>> GetById(Guid id)
        {
            var status = await _context.TrainingStatuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.TrainingStatusId == id);

            if (status == null)
                return NotFound($"Training status with ID {id} was not found.");

            var dto = new TrainingStatusReadDto
            {
                TrainingStatusId = status.TrainingStatusId,
                TrainingStatusName = status.TrainingStatusName,
               // CreatedAt = status.CreatedAt,
                UpdatedAt = status.UpdatedAt
            };

            return Ok(dto);
        }
        //[Authorize(Policy = "TrainingSessionsCreate")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TrainingStatusCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await _context.TrainingStatuses
                .AnyAsync(x => x.TrainingStatusName == dto.TrainingStatusName);

            if (exists)
                return Conflict("A training status with this name already exists.");

            var status = new TrainingStatus
            {
                TrainingStatusName = dto.TrainingStatusName,
               // CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                UpdatedAt = DateTime.UtcNow
            };

            _context.TrainingStatuses.Add(status);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = status.TrainingStatusId },
                new TrainingStatusReadDto
                {
                    TrainingStatusId = status.TrainingStatusId,
                    TrainingStatusName = status.TrainingStatusName,
                  //  CreatedAt = status.CreatedAt,
                    UpdatedAt = status.UpdatedAt
                }
            );
        }

        // PUT: api/training-statuses/{id}
        //[Authorize(Policy = "TrainingSessionsUpdate")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] TrainingStatusUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var status = await _context.TrainingStatuses
                .FirstOrDefaultAsync(x => x.TrainingStatusId == id);

            if (status == null)
                return NotFound($"Training status with ID {id} was not found.");

            var duplicate = await _context.TrainingStatuses
                .AnyAsync(x => x.TrainingStatusName == dto.TrainingStatusName && x.TrainingStatusId != id);

            if (duplicate)
                return Conflict("Another training status with this name already exists.");

            status.TrainingStatusName = dto.TrainingStatusName;
            status.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok("Training status updated successfully.");
        }
    }
}