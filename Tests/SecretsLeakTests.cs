
namespace InsecureSecurityDemo.Tests;

public class SecretsLeakTests
{
    private const string TestJwt = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.FAKE_PAYLOAD.SIGNATURE_FAKE";
    private const string TestWebhookSecret = "whsec_FAKE_TEST_WEBHOOK_SECRET";

    public string BuildDemoHeader() => $"Authorization: Bearer {TestJwt}";
    public string GetWebhook() => TestWebhookSecret;
}
