namespace InventoryManagement.API.Model
{
    public class CategoryMaster
    {
        public int Id { get; set; }

        public string CategoryName { get; set; }

        public bool Status { get; set; } = true;

        public int UserId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}