namespace InventoryManagement.API.Model
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string TableName { get; set; }
        public string ActionType { get; set; }
        public int RecordId { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public string IPAddress { get; set; }
        public int UserId { get; set; }
        public DateTime ActionDate { get; set; } = DateTime.Now;
    }
}
