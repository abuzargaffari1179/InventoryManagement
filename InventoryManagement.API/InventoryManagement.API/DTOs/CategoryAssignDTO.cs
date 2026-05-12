namespace InventoryManagement.API.DTOs
{
    public class CategoryAssignDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int AssignedUserId { get; set; }
        public string UserName { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
    }
}
