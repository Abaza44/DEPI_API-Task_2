using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Task_1.DB;
using WebAPI_Assignment.Models;

namespace Task_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CoursesController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Get()
        {
            var courses = _context.Courses.ToList();
            if (courses.Count == 0)
            {
                return NotFound("No courses found.");
            }
            return Ok(courses);
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }


        [HttpPost]
        public IActionResult Post(Course course)
        {
            if (course == null)
            {
                return BadRequest();
            }

            _context.Courses.Add(course);
            _context.SaveChanges();


            return StatusCode(201, course);
        }


        [HttpPut("{id}")]
        public IActionResult Put(int id, Course course)
        {
            if (id != course.ID)
            {
                return BadRequest(); 
            }

            var existingCourse = _context.Courses.Find(id);
            if (existingCourse == null)
            {
                return NotFound(); 
            }


            existingCourse.Crs_name = course.Crs_name;
            existingCourse.Duration = course.Duration;
            existingCourse.crs_desc = course.crs_desc;

            _context.SaveChanges();

            return NoContent(); 
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return Ok(_context.Courses.ToList());
        }


        [HttpGet("search/{name}")]
        public IActionResult CouseByName(string name)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Crs_name == name);

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }
    }
}