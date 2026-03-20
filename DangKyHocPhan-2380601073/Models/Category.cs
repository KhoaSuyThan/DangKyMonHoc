using System.ComponentModel.DataAnnotations; 
using Microsoft.AspNetCore.Identity;

namespace DangKyHocPhan_2380601073.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        // Navigation property: Một Category có nhiều Course
        public List<Course>? Courses { get; set; }
    }
}
