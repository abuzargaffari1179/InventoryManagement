namespace InventoryManagement.API.DTOs
{
    public class ItemAssignDto
    {
        public int Id { get; set; }

        public int ItemId { get; set; }
        public string ItemName { get; set; }

        public int AssignedBrandId { get; set; }
        public string BrandName { get; set; }

        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
    }
}
