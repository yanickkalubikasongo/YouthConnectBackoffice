using EquityYouthApp.Data;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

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

        // GET ALL
        //[Authorize(Policy = "TrainingModesView")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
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

            return Ok(new
            {
                success = true,
                message = "Training modes retrieved successfully",
                data = items
            });
        }

        // GET BY ID
        //[Authorize(Policy = "TrainingModesView")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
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
            {
                return NotFound(new
                {
                    success = false,
                    message = "Training mode not found",
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success = true,
                message = "Training mode retrieved successfully",
                data = item
            });
        }

        // CREATE
        //[Authorize(Policy = "TrainingModesCreate")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTrainingModeDto dto)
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
                    message = "Validation failed",
                    errors
                });
            }

            var exists = await _context.TrainingModes
                .AnyAsync(x => x.TrainingModeName == dto.TrainingModeName);

            if (exists)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "TrainingModeName already exists"
                });
            }

            var entity = new TrainingMode
            {
                TrainingModeId = Guid.NewGuid(),
                TrainingModeName = dto.TrainingModeName,
                CreatedAt = DateTime.UtcNow,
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

            return CreatedAtAction(nameof(GetById), new { id = entity.TrainingModeId }, new
            {
                success = true,
                message = "Training mode created successfully",
                data = result
            });
        }
    }
}