using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Web.NewFolder
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
