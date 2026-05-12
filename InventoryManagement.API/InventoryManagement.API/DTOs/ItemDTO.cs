namespace InventoryManagement.API.DTOs
{
    public class ItemDto
    {
        public int Id { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }

        public string CategoryName { get; set; }
        public string UnitName { get; set; }

        public bool Status { get; set; }

        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
    }
}
