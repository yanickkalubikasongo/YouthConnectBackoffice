using EquityYouthApp.Data;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkshopModesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkshopModesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/workshopmodes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkshopModeDto>>> GetAll()
        {
            var items = await _context.WorkshopModes
                .Select(w => new WorkshopModeDto
                {
                    WorkshopModeId = w.WorkshopModeId,
                    WorkshopModeName = w.WorkshopModeName,
                    CreatedAt = w.CreatedAt,
                    UpdatedAt = w.UpdatedAt
                })
                .ToListAsync();

            return Ok(items);
        }

        // GET: api/workshopmodes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkshopModeDto>> GetById(Guid id)
        {
            var item = await _context.WorkshopModes
                .Where(w => w.WorkshopModeId == id)
                .Select(w => new WorkshopModeDto
                {
                    WorkshopModeId = w.WorkshopModeId,
                    WorkshopModeName = w.WorkshopModeName,
                    CreatedAt = w.CreatedAt,
                    UpdatedAt = w.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // POST: api/workshopmodes
        [HttpPost]
        public async Task<ActionResult<WorkshopModeDto>> Create(CreateWorkshopModeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await _context.WorkshopModes
                .AnyAsync(x => x.WorkshopModeName == dto.WorkshopModeName);

            if (exists)
                return BadRequest("WorkshopModeName already exists.");

            var entity = new WorkshopMode
            {
                WorkshopModeId = Guid.NewGuid(),
                WorkshopModeName = dto.WorkshopModeName,
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                UpdatedAt = DateTime.UtcNow
            };

            _context.WorkshopModes.Add(entity);
            await _context.SaveChangesAsync();

            var result = new WorkshopModeDto
            {
                WorkshopModeId = entity.WorkshopModeId,
                WorkshopModeName = entity.WorkshopModeName,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };

            return CreatedAtAction(nameof(GetById), new { id = entity.WorkshopModeId }, result);
        }
    }
}