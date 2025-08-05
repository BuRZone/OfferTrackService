namespace OfferTrackService.Api.Models.Entities;

public class Offer
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public DateTime RegistrationDate { get; set; }
    
    public virtual Supplier Supplier { get; set; } = null!;
} 