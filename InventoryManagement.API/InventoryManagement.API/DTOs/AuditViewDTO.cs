namespace InventoryManagement.API.DTOs
{
    public class AuditViewDto
    {
        public string TableName { get; set; }
        public string ActionType { get; set; }
        public string DoneBy { get; set; }
        public DateTime ActionDate { get; set; }

        public string ItemName { get; set; }
        public string BrandName { get; set; }

        public string OldItemName { get; set; }
        public string OldBrandName { get; set; }
    }
}
