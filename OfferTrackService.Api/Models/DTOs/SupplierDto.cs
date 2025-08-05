namespace OfferTrackService.Api.Models.DTOs;

public class SupplierDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}

public class PopularSupplierDto
{
    public string Name { get; set; } = string.Empty;
    public int OffersCount { get; set; }
} 