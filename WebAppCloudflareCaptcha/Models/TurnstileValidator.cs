namespace WebAppCloudflareCaptcha.Models;
public class TurnstileValidator(IConfiguration config, HttpClient http)
{
    private readonly IConfiguration _config = config;
    private readonly HttpClient _http = http;

    public async Task<bool> ValidateAsync(string token)
    {
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "secret", _config["Turnstile:SecretKey"]! },
            { "response", token }
        });
        var response = await _http.PostAsync(_config["Turnstile:SiteAddress"], form);
        var result = await response.Content.ReadFromJsonAsync<TurnstileResult>();
        return result?.success ?? false;
    }
}

