using EquityYouthApp.Data;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainingModesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TrainingModesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/trainingmodes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainingModeDto>>> GetAll()
        {
            var items = await _context.TrainingModes
                .Select(t => new TrainingModeDto
                {
                    TrainingModeId = t.TrainingModeId,
                    TrainingModeName = t.TrainingModeName,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt
                })
                .ToListAsync();

            return Ok(items);
        }

        // GET: api/trainingmodes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TrainingModeDto>> GetById(Guid id)
        {
            var item = await _context.TrainingModes
                .Where(t => t.TrainingModeId == id)
                .Select(t => new TrainingModeDto
                {
                    TrainingModeId = t.TrainingModeId,
                    TrainingModeName = t.TrainingModeName,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // POST: api/trainingmodes
        [HttpPost]
        public async Task<ActionResult<TrainingModeDto>> Create(CreateTrainingModeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await _context.TrainingModes
                .AnyAsync(x => x.TrainingModeName == dto.TrainingModeName);

            if (exists)
                return BadRequest("TrainingModeName already exists.");

            var entity = new TrainingMode
            {
                TrainingModeId = Guid.NewGuid(),
                TrainingModeName = dto.TrainingModeName,
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                UpdatedAt = DateTime.UtcNow
            };

            _context.TrainingModes.Add(entity);
            await _context.SaveChangesAsync();

            var result = new TrainingModeDto
            {
                TrainingModeId = entity.TrainingModeId,
                TrainingModeName = entity.TrainingModeName,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };

            return CreatedAtAction(nameof(GetById), new { id = entity.TrainingModeId }, result);
        }
    }
}