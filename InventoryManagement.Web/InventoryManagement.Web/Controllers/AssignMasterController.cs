using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Web.Controllers
{
    public class AssignMasterController : Controller
    {
        public IActionResult AssignMasterDetails()
        {
            return View();
        }
    }
}
