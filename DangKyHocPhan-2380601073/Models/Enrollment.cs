using Microsoft.AspNetCore.Identity;

namespace DangKyHocPhan_2380601073.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        // Khóa ngoại liên kết với IdentityUser (AspNetUsers)
        public string UserId { get; set; }
        public IdentityUser? User { get; set; }

        // Khóa ngoại liên kết với Course
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public DateTime EnrollDate { get; set; } = DateTime.Now;
    }
}
