namespace WebAppCloudflareCaptcha.Models;
public class TurnstileValidator(TurnstileModel config, HttpClient http)
{
    private readonly TurnstileModel _config = config;
    private readonly HttpClient _http = http;

    public async Task<bool> ValidateAsync(string token)
    {
        HttpResponseMessage response = await _http.PostAsync(_config.SiteAddress, CreateFormUrlEncodedContent(token));
        response.EnsureSuccessStatusCode();
        TurnstileResult? result = await response.Content.ReadFromJsonAsync<TurnstileResult>();
        if (result is not null)
        {
            return result.success;
        }
        return false;
    }

    private FormUrlEncodedContent CreateFormUrlEncodedContent(string token)
    {
        return new FormUrlEncodedContent(CreateDictionary(token));
    }

    private Dictionary<string, string> CreateDictionary(string token)
    {
        return new()
        {
            { "secret", _config.SecretKey },
            { "response", token }
        };
    }
}