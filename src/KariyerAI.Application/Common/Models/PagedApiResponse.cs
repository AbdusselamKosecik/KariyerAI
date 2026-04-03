namespace KariyerAI.Application.Common.Models;

public class PagedApiResponse<T> : ApiResponse<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalRecords { get; set; }

    public static PagedApiResponse<T> Ok(T data, int pageNumber, int pageSize, int totalRecords, string? message = null)
    {
        int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

        return new PagedApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages,
            TotalRecords = totalRecords
        };
    }
}
