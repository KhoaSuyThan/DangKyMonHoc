using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using DangKyHocPhan_2380601073.Data;

namespace DangKyHocPhan_2380601073.Controllers
{
    [AllowAnonymous] // Ai cũng vào được
    [Route("courses")] // Đường dẫn sẽ là domain.com/courses
    public class CourseListController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseListController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses.Include(c => c.Category).ToListAsync();
            return View(courses);
        }
    }
}