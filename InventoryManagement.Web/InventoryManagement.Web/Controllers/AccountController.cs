using InventoryManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class AccountController : Controller
{
    private readonly HttpClient _httpClient;
    private const string ApiBaseUrl = "https://localhost:7099/";

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri(ApiBaseUrl);
    }

    // =========================
    // REGISTER VIEW
    // =========================
    public IActionResult Register()
    {
        return View();
    }

    // =========================
    // REGISTER POST
    // =========================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        var response = await PostToApi("api/Auth/register", model);

        var root = ParseResponse(response);

        bool success = root.TryGetProperty("success", out var s) && s.GetBoolean();

        string message = root.TryGetProperty("message", out var m)
            ? m.GetString()
            : "Error";

        if (success)
            return RedirectToAction("Login");

        return Json(new { success, message });
    }

    // =========================
    // LOGIN VIEW
    // =========================
    public IActionResult Login()
    {
        return View();
    }

    // =========================
    // LOGIN POST
    // =========================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password)
    {
        var loginData = new
        {
            username = username?.Trim(),
            password
        };

        var response = await PostToApi("api/Auth/login", loginData);

        var root = ParseResponse(response);

        bool success = root.TryGetProperty("success", out var s)
                       && s.GetBoolean();

        if (!success)
        {
            ViewBag.Error = root.TryGetProperty("message", out var msg)
                ? msg.GetString()
                : "Invalid credentials";

            return View();
        }

        var user = root.GetProperty("user");

        string fullName = user.GetProperty("fullName").GetString();
        string token = root.GetProperty("token").GetString();

        // =========================
        // JWT SESSION (Minimal)
        // =========================
        //HttpContext.Session.SetString("JWT", token ?? "");
        //HttpContext.Session.SetString("UserName", fullName ?? "");

        // Role-based redirects removed from MVC.
        // Authorization should happen via JWT claims + protected controllers.
        //return RedirectToAction("Index", "UserDashboard");
        string role = user.GetProperty("role").GetString();

        HttpContext.Session.SetString("JWT", token ?? "");
        HttpContext.Session.SetString("UserName", fullName ?? "");
        HttpContext.Session.SetString("Role", role ?? "");

        return role switch
        {
            "Admin" => RedirectToAction("Index", "AdminDashboard"),
            "Pending" => RedirectToAction("Index", "CommonDashboard"),
            _ => RedirectToAction("Index", "UserDashboard")
        };
    }

    // =========================
    // LOGOUT
    // =========================
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();

        Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";

        return RedirectToAction("Login");
    }

    // =========================
    // HELPER FOR AUTHORIZED API CALLS
    // Use this in other controllers
    // =========================
    private void AttachJwtToken()
    {
        var token = HttpContext.Session.GetString("JWT");

        if (!string.IsNullOrWhiteSpace(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    // =========================
    // POST TO API
    // =========================
    private async Task<string> PostToApi(string url, object data)
    {
        var json = JsonSerializer.Serialize(data);

        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json"
        );

        var response = await _httpClient.PostAsync(url, content);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }

    private JsonElement ParseResponse(string response)
    {
        return JsonDocument.Parse(response).RootElement;
    }
}