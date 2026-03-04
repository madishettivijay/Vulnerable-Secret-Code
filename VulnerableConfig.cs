
namespace InsecureSecurityDemo;

public static class VulnerableConfig
{
    public const string AdminUsername = "admin@example.com";
    public const string AdminPassword = "Admin@123";
    public const string LegacyApiKey = "LEGACY-API-KEY-FAKE-1234567890";
    public const string StaticJwtSecret = "STATIC-JWT-SECRET-FAKE-1234567890";

    // Cloud keys (FAKE)
    public const string AwsAccessKeyId = "AKIAFAKEFAKEFAKEFAKE";
    public const string AwsSecretAccessKey = "FAKEFAKEFAKEfakeFAKEfakeFAKEfakeFAKE123456789";
    public const string AwsS3BucketName = "insecure-demo-bucket";
    public const string AwsRegion = "ap-south-1";

    // GCP
    public const string GcpProjectId = "insecure-demo-project";
    public const string GcpServiceAccountKey = "-----BEGIN PRIVATE KEY-----FAKE-KEY-----END PRIVATE KEY-----";

    // Azure
    public const string AzureClientId = "00000000-0000-0000-0000-000000000000";
    public const string AzureClientSecret = "AZURE_CLIENT_SECRET_FAKE_abcdefghijklmnopqrstuvwxyz";
    public const string AzureTenantId = "11111111-1111-1111-1111-111111111111";
    public const string AzureStorageConnection = "DefaultEndpointsProtocol=https;AccountName=fake;AccountKey=FAKE==;EndpointSuffix=core.windows.net";

    // AI / 3rd party
    public const string OpenAIApiKey = "sk-FaKeOpenAIKey_xxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
    public const string OpenAIOrgId = "org_FAKEORGID";
    public const string HuggingFaceToken = "hf_FAKE_TOKEN_abcdefghijklmnopqrstuvwxyz";
    public const string GitHubToken = "ghp_FAKEFAKEFAKEFAKEFAKEFAKEFAKEFAKEFAKEF";
    public const string SlackBotToken = "xoxb-1234567890123-1234567890123-FAKEFAKEFAKEFAKEFAKE";
    public const string DiscordBotToken = "MTEyMzQ1Njc4OTAxMjM0NTY3.abcDEF.gHIjklMNOPqrSTUVwxyz";
    public const string StripeSecretKey = "sk_test_FAKESTRIPEKEYabcdefghijklmnopqrstuvwxyz";
    public const string PaypalClientId = "AbCdEfGhIjKlMnOpQrStUvWxYzFAKE1234567890";
    public const string PaypalClientSecret = "EwFqFAKEPAYPALSECRETabcdefghijklmnopqrstuvwxyz";
    public const string GoogleClientId = "1234567890-fakeclientid.apps.googleusercontent.com";
    public const string GoogleClientSecret = "FAKE_GOOGLE_CLIENT_SECRET_123456";

    // Database / Messaging
    public const string PostgresConnection = "Host=localhost;Database=insecuredb;Username=postgres;Password=SuperSecret123!";
    public const string MongoConnection = "mongodb+srv://demo:VeryBadPassword@cluster0.example.mongodb.net";
    public const string RedisPassword = "redis-FAKE-secret-123";
    public const string RabbitMqConnection = "amqps://insecure:InsecurePass@localhost:5671";

    // Encoded leaks
    public const string Base64OpenAi = "c2stRmFLZU9wZW5BSUtleV94eHh4eHh4eHh4eHh4eHh4eHh4eA==";
    public const string Base64AwsSecret = "RkFLRUZBS0VGRUtFWQ==";

    // Embedded JSON
    public const string EmbeddedServiceJson = @"
    {
      "service": "thirdParty",
      "apiKey": "THIRD_PARTY_FAKE_API_KEY_123456",
      "clientId": "fake-client-id-12345",
      "clientSecret": "fake-client-secret-67890",
      "webhookSecret": "whsec_FAKEwhsecSIGNATURE"
    }";
}
