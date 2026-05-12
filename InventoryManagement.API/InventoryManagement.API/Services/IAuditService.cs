namespace InventoryManagement.API.Services
{
    public interface IAuditService
    {
        void Save(
            string tableName,
            string action,
            int recordId,
            int userId,
            string ipAddress,
            object oldData = null,
            object newData = null
        );
    }
}
