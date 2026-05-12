namespace InventoryManagement.API.Model
{
    public class CategoryAssignMaster
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public int AssignedUserId { get; set; }
        public bool Status { get; set; } = true;
        public int UserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}