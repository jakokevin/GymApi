using GymApi.Models;
using GymApi.Models.DTOs;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{

    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto dto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.Now
                };
                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new
                {
                    message = "ora sikeresen hozzadva",
                    result = lesson
                });
            }
            catch(Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "hiba tortént az ora hozzaadasa soran"
                });
            }

        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> GetAllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();
                if(lessons.Count == 0)
                {
                    return StatusCode(404, new
                    {
                        message = "nincs egy ora sem az adatbazisban",
                        result = lessons
                    });

                }
                return StatusCode(200, new
                {
                    message = "sikeres lekérdezes",
                    result = lessons
                });
            }
            catch(Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "hiba tortent a lekérdezéskor",
                    result = ex.Message
                });
            }
        }
    }

}
