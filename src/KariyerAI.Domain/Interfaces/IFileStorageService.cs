namespace KariyerAI.Domain.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadAsync(string bucketName, string objectName, Stream fileStream, string contentType);
    Task DeleteAsync(string bucketName, string objectName);
    Task<string> GetPresignedUrlAsync(string bucketName, string objectName, int expiryInSeconds = 3600);
}
