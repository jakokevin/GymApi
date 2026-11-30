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

        [HttpGet("byId")]
        public async Task<IActionResult> ById(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);
                if (lesson == null)
                {
                    return StatusCode(404, new
                    {
                        message = "az ora nem talalhato",
                        result = lesson
                    });
                }

                return StatusCode(200, new
                {
                    message = "ora sikeresen lekerdezve",
                    result = lesson
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "hiba törétnt  a lekerdezes soran",
                    result = ex.Message
                });
            }
        }



        [HttpPut("update")]

        public async Task<IActionResult> Update (Guid id , [FromBody] UpdateLessonDto dto)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);
                if(lesson == null)
                {
                    return StatusCode(404, new
                    {
                        message = "az ora nem talalhato",
                        result = lesson
                    });
                }

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();


                return StatusCode(200, new
                {
                    message = "ora iskeresen modositva",
                    result = lesson
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "hiba tortént a modositás során",
                    result = ex.Message
                });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);
                if(lesson == null)
                {
                    return StatusCode(404, new
                    {
                        message = "az ora nem talalhato",
                        result = lesson
                    });

                }
                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
                return StatusCode(200, new
                {
                    message = "ora sikeresen torolve",
                    result = lesson

                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "hiba tortént a torlés soran",
                    result = ex.Message
                });
            }
        }

    }

}
