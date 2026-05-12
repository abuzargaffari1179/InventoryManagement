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
    public class UnitController : ControllerBase
    {
        private readonly InventoryDbContext _context;
        private readonly IAuditService _auditService;

        public UnitController(InventoryDbContext context, IAuditService auditService)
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
            var data = (from un in _context.Units
                        join u in _context.Users on un.UserId equals u.Id into usr
                        from u in usr.DefaultIfEmpty()
                        where un.Status == true
                        orderby un.Id descending
                        select new UnitDTO
                        {
                            Id = un.Id,
                            UnitName = un.UnitName,
                            CreatedBy = u != null ? u.FullName : "Unknown",
                            CreatedDate = un.CreatedDate.ToString("dd/MM/yyyy HH:mm")
                        }).ToList();

            return Ok(data);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var unit = _context.Units.Find(id);

            if (unit == null)
                return NotFound();

            return Ok(unit);
        }

        // ================= CREATE =================
        [HttpPost]
        public IActionResult Create(UnitMaster unit)
        {
            if (string.IsNullOrWhiteSpace(unit.UnitName))
                return BadRequest("Unit name is required");

            if (_context.Units.Any(x => x.UnitName == unit.UnitName))
                return BadRequest("Unit already exists");

            unit.UserId = GetUserId();
            unit.Status = true;
            unit.CreatedDate = DateTime.Now;

            _context.Units.Add(unit);
            _context.SaveChanges(); // ID generate

            _auditService.Save(
                "Units",
                "INSERT",
                unit.Id,
                GetUserId(),
                GetIP(),
                null,
                new
                {
                    unit.Id,
                    unit.UnitName,
                    unit.Status,
                    unit.UserId
                }
            );

            _context.SaveChanges();

            return Ok(unit);
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public IActionResult Update(int id, UnitMaster updatedUnit)
        {
            var unit = _context.Units.Find(id);

            if (unit == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(updatedUnit.UnitName))
                return BadRequest("Unit name is required");

            if (_context.Units.Any(x =>
                x.UnitName.ToLower() == updatedUnit.UnitName.ToLower()
                && x.Id != id))
            {
                return BadRequest("Unit already exists");
            }

            var oldData = new
            {
                unit.Id,
                unit.UnitName,
                unit.Status,
                unit.UserId,
                unit.CreatedDate
            };

            unit.UnitName = updatedUnit.UnitName;

            var newData = new
            {
                unit.Id,
                unit.UnitName,
                unit.Status,
                unit.UserId,
                unit.CreatedDate
            };

            _context.SaveChanges();

            _auditService.Save(
                "Units",
                "UPDATE",
                unit.Id,
                GetUserId(),
                GetIP(),
                oldData,
                newData
            );

            _context.SaveChanges();

            return Ok(unit);
        }

        // ================= DELETE (SOFT) =================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var unit = _context.Units.Find(id);

            if (unit == null)
                return NotFound();

            var oldData = new
            {
                unit.Id,
                unit.UnitName,
                unit.Status,
                unit.UserId,
                unit.CreatedDate
            };

            unit.Status = false;

            _auditService.Save(
                "Units",
                "DELETE",
                unit.Id,
                GetUserId(),
                GetIP(),
                oldData,
                new { unit.Status }
            );

            _context.SaveChanges();

            return Ok("Deleted Successfully");
        }
    }
}