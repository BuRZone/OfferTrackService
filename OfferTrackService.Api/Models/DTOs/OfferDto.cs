using System.ComponentModel.DataAnnotations;

namespace OfferTrackService.Api.Models.DTOs;

public class OfferDto
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
}

public class CreateOfferDto
{
    [Required(ErrorMessage = "Марка автомобиля обязательна")]
    [StringLength(100, ErrorMessage = "Марка не может быть длиннее 100 символов")]
    public string Brand { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Модель автомобиля обязательна")]
    [StringLength(100, ErrorMessage = "Модель не может быть длиннее 100 символов")]
    public string Model { get; set; } = string.Empty;
    
    [Range(1, int.MaxValue, ErrorMessage = "ID поставщика должен быть больше 0")]
    public int SupplierId { get; set; }
}

public class OfferSearchResultDto
{
    public List<OfferDto> Offers { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
} 