using InventoryManagement.API.Data;
using InventoryManagement.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Security.Claims;

namespace InventoryManagement.API.Controllers
{
    [Authorize] // 🔐 AUTH ENABLE
    [ApiController]
    [Route("api/[controller]")]
    public class AuditController : ControllerBase
    {
        private readonly InventoryDbContext _context;

        public AuditController(InventoryDbContext context)
        {
            _context = context;
        }

        // ✅ USER ID (future use ke liye)
        private int GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(userId) ? 0 : Convert.ToInt32(userId);
        }

        // ================= ITEM ASSIGN =================
        [HttpGet("itemassign")]
        public IActionResult GetItemAssignAudit()
        {
            var auditData = _context.AuditLogs
                .Where(x => x.TableName == "ItemAssign")
                .OrderByDescending(x => x.ActionDate)
                .Take(20)
                .ToList();

            var result = new List<AuditViewDto>();

            foreach (var log in auditData)
            {
                var newVal = SafeParse(log.NewValues);
                var oldVal = SafeParse(log.OldValues);

                int? itemId = newVal?["ItemId"]?.Value<int>();
                int? brandId = newVal?["AssignedBrandId"]?.Value<int>();

                int? oldItemId = oldVal?["ItemId"]?.Value<int>();
                int? oldBrandId = oldVal?["AssignedBrandId"]?.Value<int>();

                var itemName = _context.Items.FirstOrDefault(x => x.Id == itemId)?.ItemName;
                var brandName = _context.Brands.FirstOrDefault(x => x.Id == brandId)?.BrandName;

                var oldItemName = _context.Items.FirstOrDefault(x => x.Id == oldItemId)?.ItemName;
                var oldBrandName = _context.Brands.FirstOrDefault(x => x.Id == oldBrandId)?.BrandName;

                var user = _context.Users.FirstOrDefault(x => x.Id == log.UserId)?.FullName;

                result.Add(new AuditViewDto
                {
                    TableName = log.TableName,
                    ActionType = log.ActionType,
                    DoneBy = user,
                    ActionDate = log.ActionDate,

                    ItemName = itemName,
                    BrandName = brandName,

                    OldItemName = oldItemName,
                    OldBrandName = oldBrandName
                });
            }

            return Ok(result);
        }

        // ================= ALL AUDIT =================
        [HttpGet("all")]
        public IActionResult GetAllAudit()
        {
            var auditData = _context.AuditLogs
                .OrderByDescending(x => x.ActionDate)
                .Take(50)
                .ToList();

            var result = new List<object>();

            foreach (var log in auditData)
            {
                var newVal = SafeParse(log.NewValues);
                var oldVal = SafeParse(log.OldValues);

                var user = _context.Users.FirstOrDefault(x => x.Id == log.UserId)?.FullName;

                object data = log.TableName switch
                {
                    "ItemAssign" => HandleItemAssign(newVal, oldVal),
                    "Items" => HandleItems(newVal, oldVal),
                    "Categories" => HandleCategories(newVal, oldVal),
                    "Brands" => HandleBrands(newVal, oldVal),
                    "Units" => HandleUnits(newVal, oldVal),
                    "CategoryAssign" => HandleCategoryAssign(newVal, oldVal),
                    _ => null
                };

                result.Add(new
                {
                    Table = log.TableName,
                    Action = log.ActionType,
                    DoneBy = user,
                    Time = log.ActionDate,
                    Data = data
                });
            }

            return Ok(result);
        }

        // ================= SAFE JSON =================
        private JObject SafeParse(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;

            try
            {
                return JObject.Parse(json);
            }
            catch
            {
                return null;
            }
        }

        // ================= HANDLERS =================

        private object HandleItemAssign(JObject newVal, JObject oldVal)
        {
            int? itemId = newVal?["ItemId"]?.Value<int>() ?? oldVal?["ItemId"]?.Value<int>();
            int? brandId = newVal?["AssignedBrandId"]?.Value<int>() ?? oldVal?["AssignedBrandId"]?.Value<int>();

            var item = _context.Items.FirstOrDefault(x => x.Id == itemId)?.ItemName;
            var brand = _context.Brands.FirstOrDefault(x => x.Id == brandId)?.BrandName;

            return new { Item = item, Brand = brand };
        }

        private object HandleItems(JObject newVal, JObject oldVal)
        {
            var name = newVal?["ItemName"]?.ToString() ?? oldVal?["ItemName"]?.ToString();
            return new { ItemName = name };
        }

        private object HandleCategories(JObject newVal, JObject oldVal)
        {
            var name = newVal?["CategoryName"]?.ToString() ?? oldVal?["CategoryName"]?.ToString();
            return new { CategoryName = name };
        }

        private object HandleBrands(JObject newVal, JObject oldVal)
        {
            var name = newVal?["BrandName"]?.ToString() ?? oldVal?["BrandName"]?.ToString();
            return new { BrandName = name };
        }

        private object HandleUnits(JObject newVal, JObject oldVal)
        {
            var name = newVal?["UnitName"]?.ToString() ?? oldVal?["UnitName"]?.ToString();
            return new { UnitName = name };
        }

        private object HandleCategoryAssign(JObject newVal, JObject oldVal)
        {
            int? catId = newVal?["CategoryId"]?.Value<int>() ?? oldVal?["CategoryId"]?.Value<int>();
            int? userId = newVal?["AssignedUserId"]?.Value<int>() ?? oldVal?["AssignedUserId"]?.Value<int>();

            var category = _context.Categories.FirstOrDefault(x => x.Id == catId)?.CategoryName;
            var user = _context.Users.FirstOrDefault(x => x.Id == userId)?.FullName;

            return new { Category = category, AssignedTo = user };
        }
    }
}