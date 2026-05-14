using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

namespace EquityYouthApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TrainerController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Trainer
        //[Authorize(Policy = "TrainerView")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainerDto>>> GetTrainers(int page = 1, int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            // Récupérer les formateurs avec leurs sessions de formation et de workshop
            var query = _context.Trainers
                .Include(t => t.TrainerTrainingSessions)
                .Include(t => t.TrainerWorkshopSessions)
                .Select(t => new
                {
                    t.TrainerId,
                    t.FullName,
                    t.CreatedAt,
                    t.UpdatedAt,
                    TrainerTrainingSessions = t.TrainerTrainingSessions
                        .OrderBy(ts => ts.TrainingSession.CreatedAt)  // Tri selon la date de création
                        .Select(ts => new
                        {
                            ts.TrainingSessionId,
                            ts.TrainingSession.CreatedAt,
                            ts.TrainingSession.NumberOfDays,
                            moduleTitle = ts.TrainingSession.TrainingModule.TrainingTitle,
                            moduleDuration = ts.TrainingSession.TrainingModule.Duration
                        }).ToList(),
                    TrainerWorkshopSessions = t.TrainerWorkshopSessions
                        .OrderBy(ws => ws.WorkshopSession.CreatedAt)  // Tri selon la date de création
                        .Select(ws => new
                        {
                            ws.WorkshopSessionId,
                            ws.WorkshopSession.CreatedAt,
                            ws.WorkshopSession.NumberOfDays,
                            moduleTitle = ws.WorkshopSession.Workshop.WorkshopTitle,
                            moduleDuration = ws.WorkshopSession.Workshop.Duration
                        }).ToList()
                });

            // Total count avant pagination
            var totalItems = await query.CountAsync();

            // Récupérer les formateurs avec pagination, sans effectuer de calculs côté client
            var trainers = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Retourner les résultats avec la pagination
            return Ok(new
            {
                data = trainers,
                pagination = new
                {
                    page,
                    pageSize,
                    totalItems,
                    totalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
                }
            });
        }

        //[Authorize(Policy = "TrainerView")]
        [HttpGet("{id}")]
        public async Task<ActionResult<TrainerDto>> GetTrainerById(Guid id)
        {
            // Récupérer le formateur avec ses sessions de formation et de workshop par ID
            var trainer = await _context.Trainers
                .Include(t => t.TrainerTrainingSessions)
                .Include(t => t.TrainerWorkshopSessions)
                .Where(t => t.TrainerId == id)  // Filtrage par TrainerId
                .Select(t => new
                {
                    t.TrainerId,
                    t.FullName,
                    t.CreatedAt,
                    t.UpdatedAt,
                    TrainerTrainingSessions = t.TrainerTrainingSessions
                        .OrderBy(ts => ts.TrainingSession.CreatedAt)  // Tri selon la date de création
                        .Select(ts => new
                        {
                            ts.TrainingSessionId,
                            ts.TrainingSession.CreatedAt,
                            ts.TrainingSession.NumberOfDays,
                            moduleTitle = ts.TrainingSession.TrainingModule.TrainingTitle,
                            moduleDuration = ts.TrainingSession.TrainingModule.Duration
                        }).ToList(),
                    TrainerWorkshopSessions = t.TrainerWorkshopSessions
                        .OrderBy(ws => ws.WorkshopSession.CreatedAt)  // Tri selon la date de création
                        .Select(ws => new
                        {
                            ws.WorkshopSessionId,
                            ws.WorkshopSession.CreatedAt,
                            ws.WorkshopSession.NumberOfDays,
                            moduleTitle = ws.WorkshopSession.Workshop.WorkshopTitle,
                            moduleDuration = ws.WorkshopSession.Workshop.Duration
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            // Si le formateur n'est pas trouvé, retourner une erreur 404
            if (trainer == null)
            {
                return NotFound(new { success = false, message = "Trainer not found" });
            }

            // Retourner le formateur trouvé avec les sessions associées
            return Ok(new
            {
                success = true,
                data = trainer
            });
        }

        //[Authorize(Policy = "TrainerCreate")]
        [HttpPost]
        public async Task<ActionResult<TrainerDto>> CreateTrainer([FromBody] TrainerDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid data", errors = ModelState });
            }

            // Vérification si un trainer avec le même nom existe déjà
            var existingTrainer = await _context.Trainers
                .FirstOrDefaultAsync(t => t.FullName == dto.FullName);

            if (existingTrainer != null)
            {
                return BadRequest(new { success = false, message = "A trainer with this name already exists." });
            }

            var trainer = new Trainer
            {
                FullName = dto.FullName,
                CreatedAt = DateTime.UtcNow
            };

            _context.Trainers.Add(trainer);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Trainer created successfully",
                data = dto
            });
        }

        //[Authorize(Policy = "TrainerUpdate")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateTrainer(Guid id, [FromBody] TrainerDto dto)
        {
            var trainer = await _context.Trainers.FindAsync(id);
            if (trainer == null)
            {
                return NotFound(new { success = false, message = "Trainer not found" });
            }

            // Vérification si un trainer avec le même nom existe déjà (sauf pour l'entité actuelle)
            var existingTrainer = await _context.Trainers
                .Where(t => t.FullName == dto.FullName && t.TrainerId != id) // Exclure le formateur actuel
                .FirstOrDefaultAsync();

            if (existingTrainer != null)
            {
                return BadRequest(new { success = false, message = "A trainer with this name already exists." });
            }

            trainer.FullName = dto.FullName;
            trainer.UpdatedAt = DateTime.UtcNow;

            _context.Entry(trainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new 
            {
                success = true,
                message = "Trainer updated successfully",
                data = new TrainerDto
                {
                    FullName = trainer.FullName
                }
            });
        }
    }
}