namespace InventoryManagement.API.Model
{
    public class ItemAssignMaster
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int AssignedBrandId { get; set; }
        public bool Status { get; set; } = true;
        public int UserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
