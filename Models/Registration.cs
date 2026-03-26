using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Registration
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please accept the terms and conditions")]
        public bool AcceptTerms { get; set; }

        public int EventId { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.Now;
    }
}
