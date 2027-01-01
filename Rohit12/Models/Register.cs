using System.ComponentModel.DataAnnotations;

namespace Rohit12.Models
{
    public class Register
    {
        public int StudentID { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string? StudentName { get; set; }
        [EmailAddress(ErrorMessage = "Email is required")]
        public string? StudentEmail { get; set; }
        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^[6-9]\d{9}")]
        public string? StudentPhone { get; set; }
        public int? CourseID { get; set; }
        public string? CoursesName { get; set; }
    }
}
