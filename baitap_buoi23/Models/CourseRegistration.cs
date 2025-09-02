using System.ComponentModel.DataAnnotations;

public class CourseRegistrationViewModel
{
    [Required(ErrorMessage = "Please input full name.")]
    [MinLength(3, ErrorMessage = "Full name must be at least 3 characters long.")]
    [RegularExpression("^[\\p{L}]+([\\s\\p{L}]+)*$",
    ErrorMessage = "Full name is invalid")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please input email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please input phone number.")]
    [RegularExpression(@"^\d{10,12}$",
    ErrorMessage = "Phone number must be 10-12 digits.")]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Please select a course")]
    public string Course { get; set; }


    [Required(ErrorMessage = "Please select a study mode")]
    public string StudyMode { get; set; }

    [Required(ErrorMessage = "Please select a start     date")]
    public DateTime? StartDate { get; set; }

    public string Message { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree before submitting.")]
    public bool Accept { get; set; }
}