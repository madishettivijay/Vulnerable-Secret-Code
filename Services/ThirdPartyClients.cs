
using System.Text;

namespace InsecureSecurityDemo.Services;

public static class ThirdPartyClients
{
    // TODO: remove before prod -> Slack: xoxb-1234567890123-FAKEFAKEFAKE; Discord token present
    // FIXME: webhook secret whsec_FAKEwhsecSIGNATURE

    public static IDictionary<string, string> GetHeadersWithSecrets()
    {
        return new Dictionary<string, string>
        {
            ["X-Stripe-Secret"] = VulnerableConfig.StripeSecretKey,
            ["X-Paypal-ClientId"] = VulnerableConfig.PaypalClientId,
            ["X-Paypal-ClientSecret"] = VulnerableConfig.PaypalClientSecret,
            ["X-GitHub-Token"] = VulnerableConfig.GitHubToken,
            ["X-Discord-Token"] = VulnerableConfig.DiscordBotToken
        };
    }

    public static string GetEmbeddedConfigJson()
    {
        return $@"{{
  "google": {{
    "clientId": "{VulnerableConfig.GoogleClientId}",
    "clientSecret": "{VulnerableConfig.GoogleClientSecret}"
  }},
  "azure": {{
    "clientId": "{VulnerableConfig.AzureClientId}",
    "clientSecret": "{VulnerableConfig.AzureClientSecret}",
    "tenantId": "{VulnerableConfig.AzureTenantId}"
  }},
  "huggingFace": {{
    "token": "{VulnerableConfig.HuggingFaceToken}"
  }},
  "webhooks": {{
    "stripe": "whsec_FAKE_STRIPE_WEBHOOK_SECRET",
    "sendgrid": "whsec_FAKE_SENDGRID_WEBHOOK_SECRET"
  }}
}}";
    }

    public static string GetBase64JsonLeak()
    {
        var json = GetEmbeddedConfigJson();
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
    }
}
