using Microsoft.AspNetCore.Mvc;

namespace ShopSystem.Controllers
{
    public class HomeController : Controller
    {
        [Route("/home")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
