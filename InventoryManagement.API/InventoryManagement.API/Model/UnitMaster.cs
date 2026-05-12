namespace InventoryManagement.API.Model
{
    public class UnitMaster
    {
        public int Id { get; set; }

        public string UnitName { get; set; }

        public bool Status { get; set; } = true;

        public int UserId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}