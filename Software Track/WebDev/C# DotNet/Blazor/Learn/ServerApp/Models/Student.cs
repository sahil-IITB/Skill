using System.ComponentModel.DataAnnotations;

namespace ServerApp.Models
{
    public class Student
    {
        [Required]
        [StringLength(50,MinimumLength = 3, ErrorMessage = "Name must be between 3 to 50 characters")]
        public string? Name {get; set;}
        [Range(18, 70, ErrorMessage = "Age Must be between 18 and 70")]
        public int Age {get; set;}
        [Required(ErrorMessage = "Enter Email Address")]
        [EmailAddress(ErrorMessage = "Enter valid Email address")]
        public string? Email {get; set;}
        [Required(ErrorMessage = "Course is Required")]
        public string? Course {get; set;}
        public bool IsEnrolled {get; set;}
    }
}