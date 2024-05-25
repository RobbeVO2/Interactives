using Google;
using Google.Cloud.Storage.V1;
using IA.BL;

namespace UI_MVC.Services;

public class CloudStorageService
{
    private readonly string _projectId;
    private readonly string _bucketName;

    /// <summary>
    /// Check the documentation:
    ///   https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-8.0
    /// </summary>
    public CloudStorageService(IConfiguration configuration)
    {
        if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
        {
            _projectId = configuration["GCloud:ProjectId"];
            _bucketName = configuration["GCloud:Storage:BucketName"];
            
        }
        else
        {
            _projectId = Environment.GetEnvironmentVariable("project_id");
            _bucketName = Environment.GetEnvironmentVariable("bucket_name");
        }
        
    }

    /// <summary>
    /// Check the sample code from Google:
    ///   https://cloud.google.com/dotnet/docs/reference/Google.Cloud.Storage.V1/latest#sample-code
    /// </summary>
    public string UploadFileToBucket(MemoryStream memoryStream, string objectName)
    {
        var client = StorageClient.Create();
        string mimeType = GetMimeType(objectName);
        var storageObject = client.UploadObject(_bucketName, objectName, mimeType, memoryStream);
        return storageObject.MediaLink;
    }

    public byte[] GetFileFromBucket(string objectName)
    {
        var client = StorageClient.Create();
        using var memoryStream = new MemoryStream();
        try
        {
            client.DownloadObject(_bucketName, objectName, memoryStream);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
        return memoryStream.ToArray();
    }
    
    public bool DeleteFileFromBucket(string objectName)
    {
        var client = StorageClient.Create();
        try
        {
            client.DeleteObject(_bucketName, objectName);
            return true;
        }
        catch (GoogleApiException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    public string GetMimeType(string fileName)
    {
        string extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => "application/octet-stream",
        };
    }
}