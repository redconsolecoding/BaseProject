namespace Application.DTOs;

public class PagedResponseModel<T>(List<T> data, int pageNumber, int pageSize, int totalCount)
{
    public List<T> Data { get; set; } = data;
    public int PageNumber { get; set; } = pageNumber;
    public int PageSize { get; set; } = pageSize;
    public int TotalCount { get; set; } = totalCount;
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class BaseResponse<T>
{
    public BaseResponse(List<T> data, int totalCount)
    {
        Data = data;
        TotalCount = totalCount;
    }

    public List<T> Data { get; set; }
    public int TotalCount { get; set; }
}