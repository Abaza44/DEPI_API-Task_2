using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_1.DB;
using Task_1.DTOs;
using Task_1.Models;

namespace Task_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DepartmentsController(AppDbContext context)
        {
            _context = context;

        }
        [HttpGet("GetStats_Serialization")]
        public IActionResult GetStats_Serialization()
        {
            var data = _context.Departments
                .Include(d => d.Courses)
                .Select(d => new
                {
                    DeptName = d.Name,
                    NumberOfCourses = d.Courses.Count
                })
                .ToList();
            return Ok(data);
        }


        [HttpGet("GetStats_DTO")]
        public IActionResult GetStats_DTO()
        {
            var data = _context.Departments
                .Include(d => d.Courses)
                .Select(d => new DepartmentDTO
                {
                    DepartmentName = d.Name,
                    CourseCount = d.Courses.Count
                })
                .ToList();

            return Ok(data);
        }
    }
}