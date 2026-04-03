using KariyerAI.API.Base;
using KariyerAI.Application.JobListings.Commands;
using KariyerAI.Application.JobListings.Queries;
using KariyerAI.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KariyerAI.API.Controllers.Public;

[Route("api/public/jobs")]
public class PublicJobsController : BaseController
{
    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest([FromQuery] int count = 6)
    {
        var result = await Sender.Send(new GetLatestJobsQuery(count));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetJob(Guid id)
    {
        var result = await Sender.Send(new GetJobListingByIdQuery(id));

        // Increment view count
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        await Sender.Send(new IncrementViewCountCommand(id, ipAddress));

        return Ok(result);
    }

    [HttpGet("{id:guid}/image")]
    public async Task<IActionResult> GetImage(Guid id)
    {
        var job = await Sender.Send(new GetJobListingByIdQuery(id));
        if (string.IsNullOrEmpty(job.ImageUrl)) return NotFound();

        var parts = job.ImageUrl.Split('/', 2);
        var storage = HttpContext.RequestServices.GetRequiredService<IFileStorageService>();
        var url = await storage.GetPresignedUrlAsync(parts[0], parts[1]);
        return Redirect(url);
    }
}

[Route("api/public/files")]
public class PublicFilesController : BaseController
{
    /// <summary>
    /// Serves any MinIO file via presigned redirect.
    /// Usage: /api/public/files/logos/xxx.png or /api/public/files/job-images/xxx.png
    /// </summary>
    [HttpGet("{bucket}/{objectName}")]
    public async Task<IActionResult> GetFile(string bucket, string objectName)
    {
        var storage = HttpContext.RequestServices.GetRequiredService<IFileStorageService>();
        var logger = HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("PublicFiles");
        try
        {
            logger.LogInformation("GetFile: bucket={Bucket}, object={Object}", bucket, objectName);
            var url = await storage.GetPresignedUrlAsync(bucket, objectName);
            logger.LogInformation("Presigned URL: {Url}", url);

            // Proxy the file content instead of redirect (avoids CORS issues)
            using var httpClient = new HttpClient();
            var fileResponse = await httpClient.GetAsync(url);
            if (!fileResponse.IsSuccessStatusCode) return NotFound();

            var contentType = fileResponse.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
            var stream = await fileResponse.Content.ReadAsStreamAsync();
            return File(stream, contentType);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "GetFile failed: bucket={Bucket}, object={Object}", bucket, objectName);
            return NotFound(new { error = ex.Message });
        }
    }
}
