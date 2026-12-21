namespace DevTrack.Shared;

public class PaginationRequest
{
    public const int MaximumPageSize = 1000;

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
