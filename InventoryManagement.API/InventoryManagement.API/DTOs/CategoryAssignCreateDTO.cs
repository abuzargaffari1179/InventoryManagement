using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.DTOs
{
    public class CategoryAssignCreateDto
    {
        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "User is required")]
        public int AssignedUserId { get; set; }
    }
}
