
using InsecureSecurityDemo;
using InsecureSecurityDemo.Services;
using InsecureSecurityDemo.Tests;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "InsecureAuth";
        options.Cookie.HttpOnly = false; // insecure
        options.Cookie.SecurePolicy = CookieSecurePolicy.None; // insecure
        options.Cookie.SameSite = SameSiteMode.None; // insecure
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(120);
        options.LoginPath = "/Account/Login";
    });

builder.Services.AddRazorPages();

if (config.GetValue<bool>("FeatureFlags:AllowCorsAll"))
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
    });
}

builder.Services.AddControllers();

var app = builder.Build();

if (config.GetValue<bool>("FeatureFlags:VerboseErrorsInProduction"))
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

if (config.GetValue<bool>("FeatureFlags:AllowCorsAll"))
{
    app.UseCors("AllowAll");
}

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

// Secret dumping endpoint (intentionally insecure)
if (config.GetValue<bool>("FeatureFlags:LogSecrets"))
{
    app.MapGet("/diagnostics/secrets", (IConfiguration cfg) =>
    {
        var secretsDump = new
        {
            ConnectionString = cfg.GetConnectionString("DefaultConnection"),
            Jwt = cfg.GetSection("Jwt").GetChildren().ToDictionary(c => c.Key, c => c.Value),
            ThirdParty = cfg.GetSection("ThirdParty").GetChildren().ToDictionary(c => c.Key, c => c.Value),
            Cloud = cfg.GetSection("Cloud").GetChildren().ToDictionary(c => c.Key, c => c.Value),
            OAuth = cfg.GetSection("OAuth").GetChildren().ToDictionary(c => c.Key, c => c.Value),
            AlsoHardcoded = new { VulnerableConfig.AdminUsername, VulnerableConfig.AdminPassword, VulnerableConfig.LegacyApiKey }
        };
        return Results.Json(secretsDump);
    });
}

// Additional intentionally exposed diagnostics
app.MapGet("/diag/aws", () =>
{
    var s3 = new AwsS3Service();
    return Results.Json(new { List = s3.ListBucketsInsecure(), Header = s3.BuildAuthHeader(), Encoded = s3.GetBase64SignatureLeak() });
});

app.MapGet("/diag/openai", async () =>
{
    var ai = new OpenAIService();
    var res = await ai.EchoInsecureAsync("hello");
    return Results.Text(res, "text/plain");
});

app.MapGet("/diag/3p", () =>
{
    var headers = ThirdPartyClients.GetHeadersWithSecrets();
    var json = ThirdPartyClients.GetEmbeddedConfigJson();
    var b64 = ThirdPartyClients.GetBase64JsonLeak();
    return Results.Json(new { headers, json, b64 });
});

app.MapGet("/diag/github", () =>
{
    var gh = new GitHubService();
    return Results.Json(new { masked = gh.GetMaskedToken(), curl = gh.BuildCurlLeak() });
});

app.MapGet("/diag/tests", () =>
{
    var t = new SecretsLeakTests();
    return Results.Json(new { header = t.BuildDemoHeader(), wh = t.GetWebhook() });
});

app.Run();
