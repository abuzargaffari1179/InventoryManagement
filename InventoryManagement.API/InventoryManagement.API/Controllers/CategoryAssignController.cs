using InventoryManagement.API.Data;
using InventoryManagement.API.Model;
using InventoryManagement.API.DTOs;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InventoryManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryAssignController : ControllerBase
    {
        private readonly InventoryDbContext _context;
        private readonly IAuditService _auditService;

        public CategoryAssignController(InventoryDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        private int GetUserId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(userId) ? 0 : Convert.ToInt32(userId);
        }

        private string GetIP()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        // ================= GET =================
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = (from ca in _context.CategoryAssigns
                        join c in _context.Categories on ca.CategoryId equals c.Id
                        join u in _context.Users on ca.AssignedUserId equals u.Id
                        join cb in _context.Users on ca.UserId equals cb.Id

                        where ca.Status == true
                        orderby ca.Id descending

                        select new CategoryAssignDto
                        {
                            Id = ca.Id,
                            CategoryId = ca.CategoryId,
                            AssignedUserId = ca.AssignedUserId,
                            CategoryName = c.CategoryName,
                            UserName = u.FullName,
                            CreatedBy = cb.FullName,
                            CreatedDate = ca.CreatedDate.ToString("dd/MM/yyyy HH:mm")
                        }).ToList();

            return Ok(data);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var data = _context.CategoryAssigns
                .Where(x => x.Id == id)
                .Select(x => new CategoryAssignDto
                {
                    Id = x.Id,
                    CategoryId = x.CategoryId,
                    AssignedUserId = x.AssignedUserId,
                })
                .FirstOrDefault();

            if (data == null) return NotFound();

            return Ok(data);
        }

        // ================= CREATE =================
        [HttpPost]
        public IActionResult Create(CategoryAssignCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.CategoryId == null || dto.AssignedUserId == null)
                return BadRequest("Category and User are required");

            if (_context.CategoryAssigns.Any(x => x.CategoryId == dto.CategoryId &&
                x.AssignedUserId == dto.AssignedUserId &&
                x.Status == true))
            {
                return BadRequest("Already assigned");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var model = new CategoryAssignMaster
                {
                    CategoryId = dto.CategoryId,
                    AssignedUserId = dto.AssignedUserId,
                    UserId = GetUserId(),
                    Status = true,
                    CreatedDate = DateTime.Now
                };

                _context.CategoryAssigns.Add(model);
                _context.SaveChanges();

                _auditService.Save(
                    "CategoryAssign",
                    "INSERT",
                    model.Id,
                    GetUserId(),
                    GetIP(),
                    null,
                    model
                );

                _context.SaveChanges();
                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    message = "Category Assigned Successfully"
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, ex.Message);
            }
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public IActionResult Update(int id, CategoryAssignCreateDto dto)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (dto.CategoryId == null || dto.AssignedUserId == null)
                    return BadRequest("Category and User are required");

                if (_context.CategoryAssigns.Any(x => x.CategoryId == dto.CategoryId &&
                    x.AssignedUserId == dto.AssignedUserId && x.Id != id && x.Status))
                {
                    return BadRequest("Already assigned");
                }
                var item = _context.CategoryAssigns.Find(id);
                if (item == null) return NotFound();

                var oldData = new
                {
                    item.Id,
                    item.CategoryId,
                    item.AssignedUserId
                };

                item.CategoryId = dto.CategoryId;
                item.AssignedUserId = dto.AssignedUserId;

                var newData = new
                {
                    item.Id,
                    item.CategoryId,
                    item.AssignedUserId
                };

                _auditService.Save(
                    "CategoryAssign",
                    "UPDATE",
                    item.Id,
                    GetUserId(),
                    GetIP(),
                    oldData,
                    newData
                );

                _context.SaveChanges();
                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    message = "Category Assigned Successfully"
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, ex.Message);
            }
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var item = _context.CategoryAssigns.Find(id);
                if (item == null) return NotFound();

                var oldData = item;

                item.Status = false;

                _auditService.Save(
                    "CategoryAssign",
                    "DELETE",
                    item.Id,
                    GetUserId(),
                    GetIP(),
                    oldData,
                    new { item.Status }
                );

                _context.SaveChanges();
                transaction.Commit();

                return Ok("Deleted");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, ex.Message);
            }
        }
    }
}
