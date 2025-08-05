namespace OfferTrackService.Api.Models.Entities;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    
    public virtual ICollection<Offer> Offers { get; set; } = new List<Offer>();
} 