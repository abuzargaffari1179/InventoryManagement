using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Web.Controllers
{
    public class BrandMasterController : Controller
    {
        public IActionResult BrandDetails()
        {
            return View();
        }
    }
}
