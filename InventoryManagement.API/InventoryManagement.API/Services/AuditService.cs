using InventoryManagement.API.Data;
using InventoryManagement.API.Model;
using InventoryManagement.API.Services;
using System.Text.Json;

public class AuditService : IAuditService
{
    private readonly InventoryDbContext _context;

    public AuditService(InventoryDbContext context)
    {
        _context = context;
    }

    public void Save(string tableName, string action, int recordId, int userId, string ipAddress,
                     object oldData = null, object newData = null)
    {
        var log = new AuditLog
        {
            TableName = tableName,
            ActionType = action,
            RecordId = recordId,
            UserId = userId,
            IPAddress = ipAddress,
            OldValues = oldData == null ? "{}" : JsonSerializer.Serialize(oldData),
            NewValues = newData == null ? "{}" : JsonSerializer.Serialize(newData),
            ActionDate = DateTime.Now
        };

        _context.AuditLogs.Add(log);
    }
}