using Microsoft.AspNetCore.Mvc;

namespace WebAppCloudflareCaptcha.Models;
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}

public class LoginViewModel
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;

    [BindProperty(Name = "cf-turnstile-response")]
    public string TurnstileToken { get; set; } = null!;
}