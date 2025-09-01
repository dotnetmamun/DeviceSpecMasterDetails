using Microsoft.AspNetCore.Mvc;

namespace DeviceSpecMasterDetails.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
