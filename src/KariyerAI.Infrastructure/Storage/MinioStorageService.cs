using KariyerAI.Domain.Interfaces;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;

namespace KariyerAI.Infrastructure.Storage;

public class MinioStorageService : IFileStorageService
{
    private readonly IMinioClient _client;
    private readonly MinioOptions _options;

    public MinioStorageService(IOptions<MinioOptions> options)
    {
        _options = options.Value;
        _client = new MinioClient()
            .WithEndpoint(_options.Endpoint)
            .WithCredentials(_options.AccessKey, _options.SecretKey)
            .WithSSL(_options.UseSSL)
            .Build();
    }

    public async Task<string> UploadAsync(string bucketName, string objectName, Stream fileStream, string contentType)
    {
        // Ensure bucket exists
        var found = await _client.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucketName));
        if (!found)
            await _client.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucketName));

        await _client.PutObjectAsync(new PutObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName)
            .WithStreamData(fileStream)
            .WithObjectSize(fileStream.Length)
            .WithContentType(contentType));

        return $"{bucketName}/{objectName}";
    }

    public async Task DeleteAsync(string bucketName, string objectName)
    {
        await _client.RemoveObjectAsync(new RemoveObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName));
    }

    public async Task<string> GetPresignedUrlAsync(string bucketName, string objectName, int expiryInSeconds = 3600)
    {
        return await _client.PresignedGetObjectAsync(new PresignedGetObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName)
            .WithExpiry(expiryInSeconds));
    }
}
