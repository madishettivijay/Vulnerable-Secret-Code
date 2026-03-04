
namespace InsecureSecurityDemo.Services;

public class GitHubService
{
    private readonly string _token = VulnerableConfig.GitHubToken;

    public string GetMaskedToken() => $"{_token.Substring(0, 5)}***";

    public string BuildCurlLeak()
    {
        return $"curl -H "Authorization: token {_token}" https://api.github.com/user";
    }
}
