using InventoryManagement.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.API.DTOs;

namespace InventoryManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserManagementController : ControllerBase
    {
        private readonly InventoryDbContext _context;

        public UserManagementController(InventoryDbContext context)
        {
            _context = context;
        }

        // ================= GET ALL =================
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.Users
                .Where(x => x.Status)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.Mobile,
                    u.Role,
                    u.Gender,
                    u.Username
                })
                .ToList();

            return Ok(users);
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _context.Users
                .Where(x => x.Id == id && x.Status)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.Mobile,
                    u.Role,
                    u.Gender,
                    u.Username
                })
                .FirstOrDefault();

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, UpdateUserRequest model)
        {
            if (model == null)
                return BadRequest(new { message = "Invalid data" });

            var user = _context.Users.FirstOrDefault(x => x.Id == id && x.Status);

            if (user == null)
                return NotFound(new { message = "User not found" });

            // 🔥 DUPLICATE CHECKS
            if (_context.Users.Any(x => x.Email == model.Email && x.Id != id))
                return BadRequest(new { message = "Email already exists" });

            if (_context.Users.Any(x => x.Username.ToLower() == model.Username.ToLower() && x.Id != id))
                return BadRequest(new { message = "Username already exists" });

            user.FullName = model.FullName;
            user.Username = model.Username;
            user.Email = model.Email;
            user.Mobile = model.Mobile;
            user.Gender = model.Gender;
            user.Role = model.Role;

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "User updated successfully"
            });
        }

        // ================= SOFT DELETE =================
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.FirstOrDefault(x => x.Id == id && x.Status);

            if (user == null)
                return NotFound(new { message = "User not found" });

            user.Status = false;

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message = "User deleted successfully"
            });
        }
        [HttpGet("dropdown-users")]
        public IActionResult GetUsersForDropdown()
        {
            var users = _context.Users
                .Where(x => x.Status == true &&
                            !string.IsNullOrEmpty(x.Role) &&
                            x.Role.ToLower() != "pending")
                .Select(u => new
                {
                    u.Id,
                    Name = u.FullName + " (" + u.Role + ")"
                })
                .ToList();

            return Ok(users);
        }
    }
}