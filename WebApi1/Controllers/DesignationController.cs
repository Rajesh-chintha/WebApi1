using Microsoft.AspNetCore.Mvc;

namespace WebApi1.Controllers
{
    public class DesignationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
