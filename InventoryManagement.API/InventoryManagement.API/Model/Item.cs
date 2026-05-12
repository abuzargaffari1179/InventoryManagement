namespace InventoryManagement.API.Model
{
    public class Item
    {
        public int Id { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public int CategoryId { get; set; }

        public int UnitId { get; set; }

        public bool Status { get; set; } = true;

        public int UserId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}