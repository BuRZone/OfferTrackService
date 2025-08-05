using Microsoft.EntityFrameworkCore;
using OfferTrackService.Api.Data;
using OfferTrackService.Api.Models.DTOs;
using OfferTrackService.Api.Models.Entities;

namespace OfferTrackService.Api.Infrastructure.Repositories;

public class OfferRepository : BaseRepository<Offer>, IOfferRepository
{
    public OfferRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<OfferSearchResultDto> SearchOffersAsync(
        string? searchTerm,
        int pageNumber = 1,
        int pageSize = 10,
        string? sortBy = "RegistrationDate",
        string sortOrder = "desc",
        CancellationToken cancellationToken = default)
    {
        var query = _context.Offers
            .Include(o => o.Supplier)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchLower = searchTerm.ToLower();
            query = query.Where(o => 
                o.Brand.ToLower().Contains(searchLower) ||
                o.Model.ToLower().Contains(searchLower) ||
                o.Supplier.Name.ToLower().Contains(searchLower));
        }

        // Применяем сортировку
        query = sortBy?.ToLower() switch
        {
            "brand" => sortOrder.ToLower() == "asc" 
                ? query.OrderBy(o => o.Brand) 
                : query.OrderByDescending(o => o.Brand),
            "model" => sortOrder.ToLower() == "asc" 
                ? query.OrderBy(o => o.Model) 
                : query.OrderByDescending(o => o.Model),
            "suppliername" => sortOrder.ToLower() == "asc" 
                ? query.OrderBy(o => o.Supplier.Name) 
                : query.OrderByDescending(o => o.Supplier.Name),
            _ => sortOrder.ToLower() == "asc" 
                ? query.OrderBy(o => o.RegistrationDate) 
                : query.OrderByDescending(o => o.RegistrationDate)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var skip = (pageNumber - 1) * pageSize;

        var offers = await query
            .Skip(skip)
            .Take(pageSize)
            .Select(o => new OfferDto
            {
                Id = o.Id,
                Brand = o.Brand,
                Model = o.Model,
                SupplierName = o.Supplier.Name,
                RegistrationDate = o.RegistrationDate
            })
            .ToListAsync(cancellationToken);

        return new OfferSearchResultDto
        {
            Offers = offers,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages,
            HasPreviousPage = pageNumber > 1,
            HasNextPage = pageNumber < totalPages
        };
    }

    public async Task<IEnumerable<PopularSupplierDto>> GetPopularSuppliersAsync(
        int count = 3,
        CancellationToken cancellationToken = default)
    {
        return await _context.Offers
            .GroupBy(o => new { o.Supplier.Id, o.Supplier.Name })
            .Select(g => new PopularSupplierDto
            {
                Name = g.Key.Name,
                OffersCount = g.Count()
            })
            .OrderByDescending(s => s.OffersCount)
            .Take(count)
            .ToListAsync(cancellationToken);
    }
} 