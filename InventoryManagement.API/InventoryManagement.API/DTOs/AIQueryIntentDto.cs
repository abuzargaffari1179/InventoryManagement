namespace InventoryManagement.API.DTOs
{
    public class AIQueryIntentDto

    {
        public string Table { get; set; }
        public string Action { get; set; }
        public string UserName { get; set; }
        public DateTime? Date { get; set; }
        public int Take { get; set; } = 5;
        public bool IsLast { get; set; }
    }
}