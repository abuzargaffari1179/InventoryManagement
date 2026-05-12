using System.ComponentModel.DataAnnotations;
namespace InventoryManagement.API.DTOs
{
    public class RegisterRequest
    {
        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, RegularExpression(@"^[0-9]{10}$")]
        public string Mobile { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public string Username { get; set; }

        [Required, MinLength(8)]
        public string Password { get; set; }

        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
