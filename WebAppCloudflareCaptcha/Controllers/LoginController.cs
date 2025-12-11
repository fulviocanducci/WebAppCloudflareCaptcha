using Microsoft.AspNetCore.Mvc;
using WebAppCloudflareCaptcha.Models;

namespace WebAppCloudflareCaptcha.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index
        (
            [FromServices] TurnstileValidator turnstileValidator,
            LoginViewModel model
        )
        {
            ArgumentNullException.ThrowIfNull(turnstileValidator);
            ArgumentNullException.ThrowIfNull(model);
            ViewData["Status"] = ModelState.IsValid ? "success" : "error";
            return View("Index");
        }
    }
}