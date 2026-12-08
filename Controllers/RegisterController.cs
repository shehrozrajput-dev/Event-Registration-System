using Microsoft.AspNetCore.Mvc;

namespace Evebt_Registration_System.Controllers
{
    public class RegisterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
