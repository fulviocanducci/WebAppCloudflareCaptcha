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
            [FromServices] TurnstileValidator turnstileValidator, LoginViewModel model
        )
        {
            if (string.IsNullOrEmpty(model.TurnstileToken))
            {
                ModelState.AddModelError(string.Empty, "Captcha validation failed. Please try again.");
            }
            if (await turnstileValidator.ValidateAsync(model.TurnstileToken) == false)
            {
                ModelState.AddModelError(string.Empty, "Captcha validation failed. Please try again.");
            }
            return View("Index");
        }
    }
}