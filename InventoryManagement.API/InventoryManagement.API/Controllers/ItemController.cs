using InventoryManagement.API.Data;
using InventoryManagement.API.DTOs;
using InventoryManagement.API.Model;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace InventoryManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly InventoryDbContext _context;
        private readonly IAuditService _auditService;

        public ItemController(InventoryDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        private string GetIP()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
        // ================= JWT USER ID =================
        private int GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(userId) ? 0 : Convert.ToInt32(userId);
        }

        // ================= AUDIT =================
        //private void SaveAudit(string action, int recordId, object oldData = null, object newData = null)
        //{
        //    var log = new AuditLog
        //    {
        //        TableName = "Items",
        //        ActionType = action,
        //        RecordId = recordId,
        //        UserId = GetUserId(),
        //        IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
        //        OldValues = oldData == null ? "{}" : JsonSerializer.Serialize(oldData),
        //        NewValues = newData == null ? "{}" : JsonSerializer.Serialize(newData),
        //        ActionDate = DateTime.Now
        //    };

        //    _context.AuditLogs.Add(log);
        //}

        // ================= GET ALL =================
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = (from i in _context.Items
                        join u in _context.Users on i.UserId equals u.Id into usr
                        from u in usr.DefaultIfEmpty()

                        join c in _context.Categories on i.CategoryId equals c.Id into cat
                        from c in cat.DefaultIfEmpty()

                        join un in _context.Units on i.UnitId equals un.Id into unt
                        from un in unt.DefaultIfEmpty()

                        where i.Status == true
                        orderby i.Id descending
                        select new ItemDto
                        {
                            Id = i.Id,
                            ItemCode = i.ItemCode,
                            ItemName = i.ItemName,
                            CategoryName = c != null ? c.CategoryName : "",
                            UnitName = un != null ? un.UnitName : "",
                            Status = i.Status,
                            CreatedBy = u != null ? u.FullName : "Unknown",
                            CreatedDate = i.CreatedDate.ToString("dd/MM/yyyy HH:mm")
                        }).ToList();

            return Ok(data);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _context.Items.Find(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // ================= CREATE =================
        [HttpPost]
        public IActionResult Create(Item item)
        {
            if (_context.Items.Any(x => x.ItemCode == item.ItemCode))
                return BadRequest("Item Code already exists.");

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                item.UserId = GetUserId();
                item.Status = true;
                item.CreatedDate = DateTime.Now;

                _context.Items.Add(item);
                _context.SaveChanges(); // ✅ ID generate

                _auditService.Save(
                    "Items",
                    "INSERT",
                    item.Id,
                    GetUserId(),
                    GetIP(),
                    null,
                    new
                    {
                        item.Id,
                        item.ItemCode,
                        item.ItemName,
                        item.CategoryId,
                        item.UnitId
                    }
                );

                _context.SaveChanges(); // ✅ audit save

                transaction.Commit();

                return Ok(item);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, ex.Message);
            }
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public IActionResult Update(int id, Item updatedItem)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var item = _context.Items.Find(id);

                if (item == null)
                    return NotFound();

                if (_context.Items.Any(x =>
                    x.ItemCode == updatedItem.ItemCode && x.Id != id))
                {
                    return BadRequest("Item Code already exists.");
                }

                var oldData = new
                {
                    item.Id,
                    item.ItemCode,
                    item.ItemName,
                    item.CategoryId,
                    item.UnitId,
                    item.UserId,
                    item.Status,
                    item.CreatedDate
                };

                item.ItemCode = updatedItem.ItemCode;
                item.ItemName = updatedItem.ItemName;
                item.CategoryId = updatedItem.CategoryId;
                item.UnitId = updatedItem.UnitId;

                var newData = new
                {
                    item.Id,
                    item.ItemCode,
                    item.ItemName,
                    item.CategoryId,
                    item.UnitId,
                    item.UserId,
                    item.Status
                };

                _auditService.Save(
                    "Items",
                    "UPDATE",
                    item.Id,
                    GetUserId(),
                    GetIP(),
                    oldData,
                    newData
                );

                _context.SaveChanges();

                transaction.Commit();

                return Ok(item);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, ex.Message);
            }
        }

        // ================= DELETE (SOFT) =================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var item = _context.Items.Find(id);

                if (item == null)
                    return NotFound();

                var oldData = new
                {
                    item.Id,
                    item.ItemCode,
                    item.ItemName,
                    item.CategoryId,
                    item.UnitId,
                    item.UserId,
                    item.Status
                };

                item.Status = false;

                _auditService.Save(
                    "Items",
                    "DELETE",
                    item.Id,
                    GetUserId(),
                    GetIP(),
                    oldData,
                    new { item.Status }
                );

                _context.SaveChanges();

                transaction.Commit();

                return Ok("Deleted Successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, ex.Message);
            }
        }
    }
}