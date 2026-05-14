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
    public class WorkshopModesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkshopModesController(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET ALL
        // =========================
        //[Authorize(Policy = "WorkshopModesView")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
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

            return Ok(new
            {
                success = true,
                message = "Workshop modes retrieved successfully",
                data = items
            });
        }

        // =========================
        // GET BY ID
        // =========================
        //[Authorize(Policy = "WorkshopModesView")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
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
            {
                return NotFound(new
                {
                    success = false,
                    message = "Workshop mode not found",
                    data = (object?)null
                });
            }

            return Ok(new
            {
                success = true,
                message = "Workshop mode retrieved successfully",
                data = item
            });
        }

        // =========================
        // CREATE
        // =========================
        //[Authorize(Policy = "WorkshopModesCreate")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWorkshopModeDto dto)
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

            var exists = await _context.WorkshopModes
                .AnyAsync(x => x.WorkshopModeName == dto.WorkshopModeName);

            if (exists)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "WorkshopModeName already exists"
                });
            }

            var entity = new WorkshopMode
            {
                WorkshopModeId = Guid.NewGuid(),
                WorkshopModeName = dto.WorkshopModeName,
                CreatedAt = DateTime.UtcNow,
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

            return CreatedAtAction(nameof(GetById), new { id = entity.WorkshopModeId }, new
            {
                success = true,
                message = "Workshop mode created successfully",
                data = result
            });
        }
    }
}