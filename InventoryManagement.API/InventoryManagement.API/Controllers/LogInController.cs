using InventoryManagement.API.Data;
using InventoryManagement.API.Model;
using InventoryManagement.API.DTOs;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly InventoryDbContext _context;
    private readonly JwtService _jwt;

    public AuthController(InventoryDbContext context, JwtService jwt)
    {
        _context = context;
        _jwt = jwt;
    }

    // ================= PASSWORD CHECK =================
    private bool IsStrongPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        return password.Any(char.IsUpper)
            && password.Any(char.IsLower)
            && password.Any(char.IsDigit)
            && password.Any(ch => !char.IsLetterOrDigit(ch))
            && password.Length >= 8;
    }

    // ================= REGISTER =================
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // 🔥 Case-insensitive safe checks
        var emailExists = _context.Users.Any(x => x.Email.ToLower() == request.Email.ToLower());
        if (emailExists)
            return BadRequest(new { message = "Email already exists" });

        var mobileExists = _context.Users.Any(x => x.Mobile == request.Mobile);
        if (mobileExists)
            return BadRequest(new { message = "Mobile already exists" });

        var usernameExists = _context.Users.Any(x => x.Username.ToLower() == request.Username.ToLower());
        if (usernameExists)
            return BadRequest(new { message = "Username already exists" });

        if (!IsStrongPassword(request.Password))
            return BadRequest(new { message = "Weak password" });

        if (request.Password != request.ConfirmPassword)
            return BadRequest(new { message = "Passwords do not match" });

        var user = new UserDetails
        {
            FullName = request.FullName,
            Email = request.Email,
            Mobile = request.Mobile,
            Gender = request.Gender,
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "User",
            Status = true,
            CreatedDate = DateTime.UtcNow
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return Ok(new
        {
            success = true,
            message = "User registered successfully"
        });
    }

    // ================= LOGIN =================
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _context.Users
            .FirstOrDefault(x => x.Username.ToLower() == request.Username.ToLower());

        if (user == null)
            return Unauthorized(new { message = "Invalid credentials" });

        if (!user.Status)
            return Unauthorized(new { message = "Account inactive" });

        var isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (!isValidPassword)
            return Unauthorized(new { message = "Invalid credentials" });

        var token = _jwt.GenerateToken(
            user.Id.ToString(),
            user.Username,
            user.Role
        );

        return Ok(new
        {
            success = true,
            message = "Login successful",
            token,
            user = new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.Username,
                user.Role
            }
        });
    }
}