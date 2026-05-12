namespace InventoryManagement.API.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public bool Status { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
    }
}