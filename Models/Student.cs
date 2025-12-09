using System.ComponentModel.DataAnnotations;

namespace StudentMvcApp.Models
{
    public class Student : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Student Name must be between 2 and 50 characters")]
        [Display(Name = "Student Name")]
        public string StudentName { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(10, 20, ErrorMessage = "Age must be between 10 and 20")]
        public int Age { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        public string? Email { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(StudentName) && StudentName.Any(char.IsDigit))
            {
                yield return new ValidationResult(
                    "Student Name cannot contain numbers",
                    new[] { nameof(StudentName) }
                );
            }

            if (Age > 0 && Age < 10)
            {
                yield return new ValidationResult(
                    "Students under 10 years old cannot be enrolled",
                    new[] { nameof(Age) }
                );
            }
        }
    }
}
