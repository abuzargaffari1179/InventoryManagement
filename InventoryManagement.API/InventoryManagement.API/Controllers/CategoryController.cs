using InventoryManagement.API.Data;
using InventoryManagement.API.DTOs;
using InventoryManagement.API.Model;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InventoryManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly InventoryDbContext _context;
        private readonly IAuditService _auditService;

        public CategoryController(InventoryDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        // ================= USER =================
        private int GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(userId) ? 0 : Convert.ToInt32(userId);
        }

        private string GetIP()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        // ================= GET ALL =================
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = (from c in _context.Categories
                        join u in _context.Users on c.UserId equals u.Id into usr
                        from u in usr.DefaultIfEmpty()
                        where c.Status == true
                        orderby c.Id descending
                        select new CategoryDto
                        {
                            Id = c.Id,
                            CategoryName = c.CategoryName,
                            CreatedBy = u != null ? u.FullName : "Unknown",
                            CreatedDate = c.CreatedDate.ToString("dd/MM/yyyy HH:mm")
                        }).ToList();

            return Ok(data);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        // ================= CREATE =================
        [HttpPost]
        public IActionResult Create(CategoryMaster model)
        {
            if (string.IsNullOrWhiteSpace(model.CategoryName))
                return BadRequest("Category name is required");

            if (_context.Categories.Any(x => x.CategoryName == model.CategoryName))
                return BadRequest("Category already exists");

            model.UserId = GetUserId();
            model.Status = true;
            model.CreatedDate = DateTime.Now;

            _context.Categories.Add(model);
            _context.SaveChanges();

            _auditService.Save(
                "Categories",
                "INSERT",
                model.Id,
                GetUserId(),
                GetIP(),
                null,
                new
                {
                    model.Id,
                    model.CategoryName,
                    model.Status,
                    model.UserId
                }
            );

            _context.SaveChanges();

            return Ok(model);
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public IActionResult Update(int id, CategoryMaster updated)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(updated.CategoryName))
                return BadRequest("Category name is required");

            if (_context.Categories.Any(x =>
                x.CategoryName == updated.CategoryName && x.Id != id))
            {
                return BadRequest("Category already exists");
            }

            var oldData = new
            {
                category.Id,
                category.CategoryName,
                category.Status,
                category.UserId,
                category.CreatedDate
            };

            category.CategoryName = updated.CategoryName;
            category.Status = updated.Status;

            _context.SaveChanges();

            var newData = new
            {
                category.Id,
                category.CategoryName,
                category.Status,
                category.UserId,
                category.CreatedDate
            };

            _auditService.Save(
                "Categories",
                "UPDATE",
                category.Id,
                GetUserId(),
                GetIP(),
                oldData,
                newData
            );

            _context.SaveChanges();

            return Ok(category);
        }

        // ================= DELETE (SOFT) =================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            var oldData = new
            {
                category.Id,
                category.CategoryName,
                category.Status,
                category.UserId,
                category.CreatedDate
            };

            category.Status = false;

            _context.SaveChanges();

            _auditService.Save(
                "Categories",
                "DELETE",
                category.Id,
                GetUserId(),
                GetIP(),
                oldData,
                new { category.Status }
            );

            _context.SaveChanges();

            return Ok("Deleted Successfully");
        }
    }
}