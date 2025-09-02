using System.ComponentModel.DataAnnotations;
public class CustomerContactViewModel 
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

    [MinLength(5, ErrorMessage = "Address must be at least 5 characters long.")]
    public string Address { get; set; }

    [Required(ErrorMessage = "Please input message.")]
    [MinLength(10, ErrorMessage = "Message must be at least 10 characters long.")]
    public string Message { get; set; }

    [Required(ErrorMessage = "Please select a service.")]
    public string Service { get; set; }

     [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree before submitting.")]
    public bool Accept { get; set; }
}


