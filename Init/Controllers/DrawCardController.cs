using Microsoft.AspNetCore.Mvc;

namespace Init.Controllers
{
    public class DrawCardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
