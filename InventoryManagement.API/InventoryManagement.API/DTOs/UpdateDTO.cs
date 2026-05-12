using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.DTOs
{
    public class UpdateUserRequest
    {
        [Required(ErrorMessage = "Full Name is required")]
        public string FullName { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter valid email address")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Mobile is required")]
        [RegularExpression(@"^[0-9]{10}$",
         ErrorMessage = "Mobile must be exactly 10 digits")]
        public string Mobile { get; set; }


        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }


        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }


        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; }
    }
}