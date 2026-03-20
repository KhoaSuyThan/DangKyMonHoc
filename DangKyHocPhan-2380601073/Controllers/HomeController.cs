using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DangKyHocPhan_2380601073.Data;
using System.Linq;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly int _pageSize = 5; // Yêu cầu đề bài: 5 học phần/trang

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string searchString, int page = 1)
    {
        // 1. Lưu lại từ khóa để hiển thị lại trên ô nhập liệu
        ViewData["CurrentFilter"] = searchString;

        // 2. Lấy danh sách học phần
        var courses = from c in _context.Courses select c;

        // 3. Lọc theo tên nếu có từ khóa
        if (!string.IsNullOrEmpty(searchString))
        {
            courses = courses.Where(c => c.Name.Contains(searchString));
        }

        // 4. Phân trang (Giả sử 6 môn mỗi trang)
        int pageSize = 5;
        int totalItems = await courses.CountAsync();
        ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
        ViewBag.CurrentPage = page;

        var result = await courses.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return View(result);
    }
}       