using InventoryManagement.API.Data;
using InventoryManagement.API.DTOs;
using InventoryManagement.API.Model;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ItemAssignController : ControllerBase
{
    private readonly InventoryDbContext _context;
    private readonly IAuditService _auditService;

    public ItemAssignController(InventoryDbContext context, IAuditService auditService)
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
        var data = (from ia in _context.ItemAssigns
                    join i in _context.Items on ia.ItemId equals i.Id
                    join b in _context.Brands on ia.AssignedBrandId equals b.Id
                    join u in _context.Users on ia.UserId equals u.Id

                    where ia.Status == true
                    orderby ia.Id descending

                    select new ItemAssignDto
                    {
                        Id = ia.Id,
                        ItemId = ia.ItemId,
                        AssignedBrandId = ia.AssignedBrandId,
                        ItemName = i.ItemName,
                        BrandName = b.BrandName,
                        CreatedBy = u.FullName,
                        CreatedDate = ia.CreatedDate.ToString("dd/MM/yyyy HH:mm")
                    }).ToList();

        return Ok(data);
    }

    // ================= GET BY ID =================
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var data = _context.ItemAssigns
            .Where(x => x.Id == id)
            .Select(x => new ItemAssignDto
            {
                Id = x.Id,
                ItemId = x.ItemId,
                AssignedBrandId = x.AssignedBrandId
            })
            .FirstOrDefault();

        if (data == null) return NotFound();

        return Ok(data);
    }

    // ================= CREATE =================
    [HttpPost]
    public IActionResult Create(ItemAssignCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (_context.ItemAssigns.Any(x =>
            x.ItemId == dto.ItemId &&
            x.AssignedBrandId == dto.AssignedBrandId &&
            x.Status))
        {
            return BadRequest("Already assigned");
        }

        using var transaction = _context.Database.BeginTransaction();

        try
        {
            var model = new ItemAssignMaster
            {
                ItemId = dto.ItemId,
                AssignedBrandId = dto.AssignedBrandId,
                UserId = GetUserId(),
                Status = true,
                CreatedDate = DateTime.Now
            };

            _context.ItemAssigns.Add(model);
            _context.SaveChanges();

            _auditService.Save(
                "ItemAssign",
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
                message = "Item Assigned Successfully"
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
    public IActionResult Update(int id, ItemAssignCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        using var transaction = _context.Database.BeginTransaction();

        try
        {
            if (_context.ItemAssigns.Any(x =>
                x.ItemId == dto.ItemId &&
                x.AssignedBrandId == dto.AssignedBrandId &&
                x.Id != id &&
                x.Status))
            {
                return BadRequest("Already assigned");
            }

            var item = _context.ItemAssigns.Find(id);
            if (item == null) return NotFound();

            var oldData = new
            {
                item.Id,
                item.ItemId,
                item.AssignedBrandId
            };

            item.ItemId = dto.ItemId;
            item.AssignedBrandId = dto.AssignedBrandId;

            var newData = new
            {
                item.Id,
                item.ItemId,
                item.AssignedBrandId
            };

            _auditService.Save(
                "ItemAssign",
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
                message = "Item Updated Successfully"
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
            var item = _context.ItemAssigns.Find(id);
            if (item == null) return NotFound();

            var oldData = item;

            item.Status = false;

            _auditService.Save(
                "ItemAssign",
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