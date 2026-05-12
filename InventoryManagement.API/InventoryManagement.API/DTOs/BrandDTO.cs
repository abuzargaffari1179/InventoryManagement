namespace InventoryManagement.API.DTOs
{
    public class BrandDTO
    {
        public int Id { get; set; }
        public string BrandName { get; set; }
        public bool Status { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
    }
}
