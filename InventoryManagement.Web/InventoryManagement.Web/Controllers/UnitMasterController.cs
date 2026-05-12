using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Web.Controllers
{
    public class UnitMasterController : Controller
    {
        public IActionResult UnitDetails()
        {
            return View();
        }
    }
}
