using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.DTOs
{
    public class ItemAssignCreateDto
    {
        [Required(ErrorMessage = "Item is required")]
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Brand is required")]
        public int AssignedBrandId { get; set; }
    }
}
