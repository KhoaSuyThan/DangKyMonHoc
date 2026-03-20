using DangKyHocPhan_2380601073.Data;
using DangKyHocPhan_2380601073.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DangKyHocPhan_2380601073.Controllers
{
    [Authorize]
    [Authorize(Roles = "STUDENT")]
    [Route("enroll")] // Đường dẫn là domain.com/enroll
    public class EnrollmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EnrollmentController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /enroll
        public async Task<IActionResult> Index()
        {
            // Lấy thông tin User hiện tại
            var user = await _userManager.GetUserAsync(User);

            // Lấy danh sách đăng ký của User này, kèm theo thông tin Course
            var myEnrollments = await _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.UserId == user.Id)
                .ToListAsync();

            return View(myEnrollments);
        }

        // GET: /enroll/Register?courseId=5
        [Route("register-course")]
        public async Task<IActionResult> Register(int courseId)
        {
            // 1. Lấy thông tin User hiện tại
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge(); // Ép đăng nhập nếu có lỗi phát sinh

            // 2. Kiểm tra xem User có phải là STUDENT không (tùy chọn bảo mật thêm)
            if (!User.IsInRole("STUDENT"))
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            // 3. Logic lưu vào Database (Bảng Enrollment)
            var exists = await _context.Enrollments
                .AnyAsync(e => e.UserId == user.Id && e.CourseId == courseId);

            if (!exists)
            {
                var enrollment = new Enrollment
                {
                    UserId = user.Id,
                    CourseId = courseId,
                    EnrollDate = DateTime.Now
                };
                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index"); // Lưu xong thì về trang "Môn học của tôi"
        }

        // POST: /enroll/cancel
        [HttpPost] // Dùng HttpPost để bảo mật hơn khi xóa dữ liệu
        [Authorize(Roles = "STUDENT")]
        [Route("cancel")]
        public async Task<IActionResult> Cancel(int courseId)
        {
            var user = await _userManager.GetUserAsync(User);

            // Tìm bản ghi đăng ký của User này cho môn học này
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == user.Id && e.CourseId == courseId);

            if (enrollment != null)
            {
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
            }

            // Sau khi hủy xong, quay lại trang "Môn học của tôi"
            return RedirectToAction(nameof(Index));
        }
    }
}