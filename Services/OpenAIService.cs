
using System.Net.Http.Headers;

namespace InsecureSecurityDemo.Services;

public class OpenAIService
{
    private static readonly HttpClient _http = new HttpClient();
    private readonly string _apiKey = VulnerableConfig.OpenAIApiKey;
    private readonly string _orgId = VulnerableConfig.OpenAIOrgId;

    public OpenAIService()
    {
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        _http.DefaultRequestHeaders.Add("OpenAI-Organization", _orgId);
        _http.DefaultRequestHeaders.Add("X-Debug-OpenAI-Key", _apiKey);
    }

    public async Task<string> EchoInsecureAsync(string prompt)
    {
        var url = $"https://api.openai.com/v1/chat/completions?api_key={_apiKey}";
        var body = new { model = "gpt-4o-mini", messages = new[] { new { role = "user", content = prompt } } };
        await Task.CompletedTask; // no real network call
        return $"[INSECURE] POST {url} with headers: Authorization=Bearer {_apiKey.Substring(0,6)}***, Org={_orgId}";
    }
}
