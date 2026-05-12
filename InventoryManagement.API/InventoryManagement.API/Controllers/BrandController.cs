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
    public class BrandController : ControllerBase
    {
        private readonly InventoryDbContext _context;
        private readonly IAuditService _auditService;

        public BrandController(InventoryDbContext context, IAuditService auditService)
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
            var data = (from b in _context.Brands
                        join u in _context.Users on b.UserId equals u.Id into usr
                        from u in usr.DefaultIfEmpty()
                        where b.Status == true
                        orderby b.Id descending
                        select new BrandDTO
                        {
                            Id = b.Id,
                            BrandName = b.BrandName,
                            CreatedBy = u != null ? u.FullName : "Unknown",
                            CreatedDate = b.CreatedDate.ToString("dd/MM/yyyy HH:mm")
                        }).ToList();
            return Ok(data);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var brand = _context.Brands.Find(id);

            if (brand == null)
                return NotFound();

            return Ok(brand);
        }

        // ================= CREATE =================
        [HttpPost]
        public IActionResult Create(BrandMaster brand)
        {
            if (string.IsNullOrWhiteSpace(brand.BrandName))
                return BadRequest("Brand name is required");

            if (_context.Brands.Any(x => x.BrandName == brand.BrandName && x.Status == true))
                return BadRequest("Brand already exists");

            brand.UserId = GetUserId();
            brand.Status = true;
            brand.CreatedDate = DateTime.Now;

            _context.Brands.Add(brand);
            _context.SaveChanges(); // ID generate

            _auditService.Save(
                "Brands",
                "INSERT",
                brand.Id,
                GetUserId(),
                GetIP(),
                null,
                new
                {
                    brand.Id,
                    brand.BrandName,
                    brand.Status,
                    brand.UserId
                }
            );

            _context.SaveChanges();

            return Ok(brand);
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public IActionResult Update(int id, BrandMaster updatedBrand)
        {
            var brand = _context.Brands.Find(id);

            if (brand == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(updatedBrand.BrandName))
                return BadRequest("Brand name is required");

            if (_context.Brands.Any(x =>
                x.BrandName.ToLower() == updatedBrand.BrandName.ToLower()
                && x.Id != id))
            {
                return BadRequest("Brand already exists");
            }

            var oldData = new
            {
                brand.Id,
                brand.BrandName,
                brand.Status,
                brand.UserId,
                brand.CreatedDate
            };

            brand.BrandName = updatedBrand.BrandName;

            var newData = new
            {
                brand.Id,
                brand.BrandName,
                brand.Status,
                brand.UserId,
                brand.CreatedDate
            };

            _context.SaveChanges();

            _auditService.Save(
                "Brands",
                "UPDATE",
                brand.Id,
                GetUserId(),
                GetIP(),
                oldData,
                newData
            );

            _context.SaveChanges();

            return Ok(brand);
        }

        // ================= DELETE (SOFT) =================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var brand = _context.Brands.Find(id);

            if (brand == null)
                return NotFound();

            var oldData = new
            {
                brand.Id,
                brand.BrandName,
                brand.Status,
                brand.UserId,
                brand.CreatedDate
            };

            brand.Status = false;

            _auditService.Save(
                "Brands",
                "DELETE",
                brand.Id,
                GetUserId(),
                GetIP(),
                oldData,
                new { brand.Status }
            );

            _context.SaveChanges();

            return Ok("Deleted Successfully");
        }
    }
}