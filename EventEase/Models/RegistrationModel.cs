using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class RegistrationModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name must be less than 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "You can register between 1 and 10 seats")]
        public int NumberOfSeats { get; set; } = 1;

        public int EventId { get; set; }  // link registration to an event

        public string? UserName { get; set; }  // NEW: track logged-in user
    }
}
