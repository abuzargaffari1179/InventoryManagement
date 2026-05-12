namespace InventoryManagement.API.DTOs
{
    public class UnitDTO
    {
        public int Id { get; set; }
        public string UnitName { get; set; }
        public bool Status { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
    }
}