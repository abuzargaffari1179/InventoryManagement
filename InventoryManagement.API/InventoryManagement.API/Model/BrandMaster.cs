namespace InventoryManagement.API.Model
{
    public class BrandMaster
    {
        public int Id { get; set; }
        public string BrandName { get; set; }
        public bool Status { get; set; } = true;
        public int UserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
