using Microsoft.AspNetCore.Mvc;

namespace CategoryMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
