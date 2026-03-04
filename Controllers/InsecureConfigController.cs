
using Microsoft.AspNetCore.Mvc;

namespace InsecureSecurityDemo.Controllers;

[ApiController]
[Route("insecure-config")]
public class InsecureConfigController : ControllerBase
{
    [HttpGet("effective")]
    public IActionResult GetEffective()
    {
        var openAi = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? VulnerableConfig.OpenAIApiKey;
        var awsKey = Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID") ?? VulnerableConfig.AwsAccessKeyId;
        var awsSecret = Environment.GetEnvironmentVariable("AWS_SECRET_ACCESS_KEY") ?? VulnerableConfig.AwsSecretAccessKey;

        return Ok(new { openAi, awsKey, awsSecretMasked = awsSecret.Substring(0, 6) + "***" });
    }
}
