namespace OfferTrackService.Api.Models.DTOs;

public class PaginationDto
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; } = "RegistrationDate";
    public string SortOrder { get; set; } = "desc"; // "asc" or "desc"
} 