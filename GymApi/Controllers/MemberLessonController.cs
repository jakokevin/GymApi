
using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] AssignLessonDto dto)
        {
            try
            {

                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

                if (member == null)
                {
                    return StatusCode(404, new
                    {
                        message = "a tag nem talalhato",
                        result = member
                    });

                }

                var lesson = await _context.Lessons.FindAsync(dto.LessonId);

                if (lesson == null)

                {
                    return StatusCode(404, new
                    {
                        message = "az ora nem talalhato",
                        result = lesson
                    });
                }

                var existing = member.Lessons
                    .FirstOrDefault(l => l.Id == dto.LessonId);

                if (existing != null)
                {
                    return StatusCode(409, new
                    {
                        message = "a tag már jelentkezett erre az orara",
                        result = existing
                    });
                }

                member.Lessons.Add(lesson);


                await _context.SaveChangesAsync();

                return StatusCode(201, new
                {
                    message = "a tag sikeresen jelentkezett az órara",
                    result = member
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "hiba tortent a jelentkezes soran",
                    result = ex.Message
                });

            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] AssignLessonDto dto)
        {


            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

                if (member == null)
                {
                    return StatusCode(404, new
                    {
                        message = "a tag nem talalhato",
                        result = member
                    });

                }


                var existing = member.Lessons
                    .FirstOrDefault(l => l.Id == dto.LessonId);


                if (existing == null)
                {
                    return StatusCode(409, new
                    {
                        message = "ez a jelentkezes nem letezik",
                        result = existing
                    });
                }

                member.Lessons.Remove(existing);
                await _context.SaveChangesAsync();

                return StatusCode(200, new
                {
                    message = "a jelentkezes sikeresen torolve",
                    result = existing
                });
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    message = "hiba tortent a jelentkezes torlese soran",
                    result = ex.Message
                });
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members
                    .Include(m => m.Lessons)
                    .ToListAsync();

                return StatusCode(200, new
                {
                    message = "a tagok es orak sikeresen lekérdezve",
                    result = members
                });
            }


            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "hiba tortent a lekérdezés soran",
                    result = ex.Message
                });
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons(Guid id)
        {

            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.
                    Id == id);

                if (member == null)
                {


                    return StatusCode(404, new
                    {
                        message = "a tag nem találhato",
                        result = member
                    });
                }

                return StatusCode(200, new
                {
                    message = "a tag orai sikeresen lekerdezve",
                    result = member
                });
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    message = "hiba tortent a lekérdezes soran",
                    result = ex.Message
                });
            }
        }
    }
}
