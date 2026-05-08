using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task01Api.Data.Context;
using Task01Api.Entities;

namespace Task01Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        CourseDbContext _context;
        public CourseController(CourseDbContext context)
        {
            _context= context;
        }

        [HttpGet]
        public IActionResult get()
        {
            var CrsLis = _context.Courses.ToList();
            if (CrsLis.Count == 0)
            {
                return NotFound();
            }
            return Ok(CrsLis);
        }

        [HttpGet("id")]
        public IActionResult getById(int id)
        {
            var Crs = _context.Courses
                .FirstOrDefault(c=> c.Id ==id);
            if (Crs == null)
            {
                return NotFound();
            }
            return Ok(Crs);
        }

        [HttpGet("name")]
        public IActionResult couseByName(string name)
        {
            var Crs = _context.Courses
                .FirstOrDefault(c => c.Crs_name == name);

            if (Crs == null)
            {
                return NotFound();
            }

            return Ok(Crs);
        }

        [HttpPost]
        public IActionResult post(Course Crs)
        {
            _context.Add(Crs);
            _context.SaveChanges();
            // Res : URL , obj itself
            // return Created();
            return CreatedAtAction(nameof(getById), new { id = Crs.Id }, Crs);
        }

        [HttpPut("{id}")]
        public IActionResult put(int id, Course NewCrs)
        {
            var OldCrs = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (OldCrs != null)
            {
                OldCrs.Crs_name = NewCrs.Crs_name;
                OldCrs.Crs_desc = NewCrs.Crs_desc;
                OldCrs.Duration = NewCrs.Duration;
                _context.SaveChanges();
                return NoContent();
            }
            return NotFound();
        }

        [HttpDelete]
        public IActionResult deleteCourse(int id)
        {
            Course DelCrs = _context.Courses
                .FirstOrDefault(c => c.Id == id);
            if (DelCrs != null)
            {
                _context.Remove(DelCrs);
                _context.SaveChanges();
                return NoContent();
            }
            return NotFound();
        }


    }
}
