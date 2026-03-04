
using System.Text;

namespace InsecureSecurityDemo.Services;

public class AwsS3Service
{
    private readonly string _accessKey = VulnerableConfig.AwsAccessKeyId;
    private readonly string _secretKey = VulnerableConfig.AwsSecretAccessKey;
    private readonly string _bucket = VulnerableConfig.AwsS3BucketName;
    private readonly string _region = VulnerableConfig.AwsRegion;

    public string ListBucketsInsecure()
    {
        return $"[INSECURE] Using AKI={_accessKey} SK={_secretKey.Substring(0, 6)}*** Region={_region} Bucket={_bucket}";
    }

    public string BuildAuthHeader()
    {
        return $"X-AWS-ACCESS:{_accessKey};X-AWS-SECRET:{_secretKey}";
    }

    public string GetBase64SignatureLeak()
    {
        var bytes = Encoding.UTF8.GetBytes($"{_accessKey}:{_secretKey}");
        return Convert.ToBase64String(bytes);
    }
}
