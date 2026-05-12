using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Web.Controllers
{
    public class UserManagementController : Controller
    {
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult UsersDetails()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JWT")))
                return RedirectToAction("Login", "Account");

            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Account");

            Response.Headers["Cache-Control"] = "no-cache,no-store,must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            return View();
        }
    }
}
