using System.ComponentModel.DataAnnotations;

namespace DangKyHocPhan_2380601073.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Image { get; set; } // Lưu đường dẫn ảnh

        [Range(1, 10)]
        public int Credits { get; set; }

        public string Lecturer { get; set; }

        // Khóa ngoại đến Category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Navigation property cho Enrollment
        public List<Enrollment>? Enrollments { get; set; }
    }
}
