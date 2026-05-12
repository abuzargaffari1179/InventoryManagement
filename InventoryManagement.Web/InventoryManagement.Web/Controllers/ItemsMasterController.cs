using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Web.Controllers
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class ItemsMasterController : Controller
    {
        public IActionResult ItemsDetails()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JWT")))
                return RedirectToAction("Login", "Account");

            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Account");

            return View();
        }
    }
}