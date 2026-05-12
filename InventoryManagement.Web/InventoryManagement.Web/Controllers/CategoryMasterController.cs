using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Web.Controllers
{
    public class CategoryMasterController : Controller
    {
        public IActionResult CategoryDetails()
        {
            return View();
        }
    }
}
