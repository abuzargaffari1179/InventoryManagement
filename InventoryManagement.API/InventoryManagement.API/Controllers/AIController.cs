using InventoryManagement.API.Data;
using InventoryManagement.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AIController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly InventoryDbContext _context;
    private readonly string _apiKey;

    public AIController(IHttpClientFactory httpClientFactory, InventoryDbContext context, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _context = context;
        _apiKey = config["Groq:ApiKey"];
    }

    // 🔐 USER ID
    private int GetUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return string.IsNullOrEmpty(userId) ? 0 : Convert.ToInt32(userId);
    }

    // ✅ SAFE JSON PARSER
    private AIQueryIntentDto SafeParse(string content)
    {
        try
        {
            return JsonSerializer.Deserialize<AIQueryIntentDto>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch
        {
            return new AIQueryIntentDto { Take = 5 };
        }
    }

    // ✅ CLEAN JSON EXTRACTOR (AI garbage fix)
    private string ExtractJson(string content)
    {
        var start = content.IndexOf("{");
        var end = content.LastIndexOf("}");

        if (start >= 0 && end > start)
            return content.Substring(start, end - start + 1);

        return content;
    }

    // 🔥 AI INTENT
    private async Task<AIQueryIntentDto> GetIntentFromAI(string question)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);

            var prompt = $@"
Convert user question into JSON.

Fields:
- table (Items, Brands, Categories, Units, ItemAssign)
- action (INSERT, UPDATE, DELETE or null)
- userName
- date (YYYY-MM-DD)
- take (default 5)
- isLast (true/false)

Return ONLY JSON.

Question:
{question}
";

            var body = new
            {
                model = "llama-3.1-8b-instant",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                }
            };

            var response = await client.PostAsync(
                "https://api.groq.com/openai/v1/chat/completions",
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(result);

            var content = json["choices"]?[0]?["message"]?["content"]?.ToString();

            if (string.IsNullOrEmpty(content))
                return new AIQueryIntentDto { Take = 5 };

            var clean = ExtractJson(content);

            return SafeParse(clean);
        }
        catch
        {
            return new AIQueryIntentDto { Take = 5 };
        }
    }

    // 🔥 NAME RESOLVER (optimized later with cache)
    private string ResolveName(string table, JObject newVal, JObject oldVal,
        Dictionary<int, string> items,
        Dictionary<int, string> brands)
    {
        switch (table)
        {
            case "Items":
                return newVal?["ItemName"]?.ToString() ?? oldVal?["ItemName"]?.ToString();

            case "Brands":
                return newVal?["BrandName"]?.ToString() ?? oldVal?["BrandName"]?.ToString();

            case "Categories":
                return newVal?["CategoryName"]?.ToString() ?? oldVal?["CategoryName"]?.ToString();

            case "Units":
                return newVal?["UnitName"]?.ToString() ?? oldVal?["UnitName"]?.ToString();

            case "ItemAssign":
                var itemId = newVal?["ItemId"]?.Value<int>() ?? oldVal?["ItemId"]?.Value<int>();
                var brandId = newVal?["AssignedBrandId"]?.Value<int>() ?? oldVal?["AssignedBrandId"]?.Value<int>();

                var item = items.GetValueOrDefault(itemId ?? 0);
                var brand = brands.GetValueOrDefault(brandId ?? 0);

                return $"{item} → {brand}";
        }

        return "Unknown";
    }

    // 🔥 DB FILTER (optimized)
    private List<object> GetData(AIQueryIntentDto intent)
    {
        var query = _context.AuditLogs.AsQueryable();

        // 🔐 USER SECURITY
        var currentUserId = GetUserId();
        if (currentUserId != 0)
        {
            query = query.Where(x => x.UserId == currentUserId);
        }

        if (!string.IsNullOrEmpty(intent.Table))
            query = query.Where(x => x.TableName == intent.Table);

        if (!string.IsNullOrEmpty(intent.Action))
            query = query.Where(x => x.ActionType == intent.Action);

        if (!string.IsNullOrEmpty(intent.UserName))
        {
            var userId = _context.Users
                .Where(x => x.FullName.ToLower().Contains(intent.UserName.ToLower()))
                .Select(x => x.Id)
                .FirstOrDefault();

            if (userId != 0)
                query = query.Where(x => x.UserId == userId);
        }

        if (intent.Date.HasValue)
        {
            var date = intent.Date.Value.Date;
            query = query.Where(x => x.ActionDate.Date == date);
        }

        query = query.OrderByDescending(x => x.ActionDate)
                     .Take(intent.IsLast ? 1 : intent.Take);

        var logs = query.ToList();

        // 🚀 PERFORMANCE FIX (no multiple DB hits)
        var users = _context.Users.ToDictionary(x => x.Id, x => x.FullName);
        var items = _context.Items.ToDictionary(x => x.Id, x => x.ItemName);
        var brands = _context.Brands.ToDictionary(x => x.Id, x => x.BrandName);

        return logs.Select(log =>
        {
            var newVal = string.IsNullOrEmpty(log.NewValues) ? null : JObject.Parse(log.NewValues);
            var oldVal = string.IsNullOrEmpty(log.OldValues) ? null : JObject.Parse(log.OldValues);

            return new
            {
                Table = log.TableName,
                Action = log.ActionType,
                Name = ResolveName(log.TableName, newVal, oldVal, items, brands),
                DoneBy = users.GetValueOrDefault(log.UserId),
                Time = log.ActionDate
            };
        }).ToList<object>();
    }

    // 🔥 FINAL API
    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] string question)
    {
        if (string.IsNullOrEmpty(_apiKey))
            return BadRequest("API Key missing");

        try
        {
            var intent = await GetIntentFromAI(question);

            var data = GetData(intent);

            var client = _httpClientFactory.CreateClient();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);

            var prompt = $@"
Convert into short human readable sentences.

Rules:
- Use only given data
- Keep short

Data:
{JsonSerializer.Serialize(data)}
";

            var body = new
            {
                model = "llama-3.1-8b-instant",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                }
            };

            var response = await client.PostAsync(
                "https://api.groq.com/openai/v1/chat/completions",
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(result);

            var answer = json["choices"]?[0]?["message"]?["content"]?.ToString();

            if (string.IsNullOrEmpty(answer))
                return Ok(new { reply = "No data found." });

            return Ok(new { reply = answer });
        }
        catch
        {
            return Ok(new { reply = "AI service error. Try again." });
        }
    }
}