using Microsoft.AspNetCore.Mvc;

namespace WebAppCloudflareCaptcha.Models;

public class LoginViewModel
{
    public string? Email { get; set; } = null!;
    public string? Password { get; set; } = null!;

    [BindProperty(Name = "cf-turnstile-response")]
    [Turnstile(ErrorMessage = "Token Invalid")]
    public string TurnstileToken { get; set; } = null!;
}
