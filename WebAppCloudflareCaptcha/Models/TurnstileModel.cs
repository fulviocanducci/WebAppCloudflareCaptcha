namespace WebAppCloudflareCaptcha.Models;

public class TurnstileModel
{
    public string SiteKey { get; set; } = null!;
    public string SecretKey { get; set; } = null!;
    public string SiteAddress { get; set; } = null!;
}
