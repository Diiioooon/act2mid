using System.ComponentModel.DataAnnotations;

namespace act2mid.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Please select a Course")]
        public string Course { get; set; } = "";

        [Required(ErrorMessage = "Please select a Year")]
        public string Year { get; set; } = "";

        [Required(ErrorMessage = "Age is required")]
        [Range(1, 100, ErrorMessage = "Age must be between 1 and 100")]
        public int Age { get; set; }
    }
}
