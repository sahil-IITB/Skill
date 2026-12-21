using System.ComponentModel.DataAnnotations;

namespace ServerApp.Models
{
    public class Student
    {
        [Required]
        public string? Name {get; set;}
        [Range(18, 70)]
        public int Age {get; set;}
        [EmailAddress]
        public string? Email {get; set;}
        public string? Course {get; set;}
        public bool IsEnrolled {get; set;}
    }
}