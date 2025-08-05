using OfferTrackService.Api.Data;
using OfferTrackService.Api.Models.Entities;

namespace OfferTrackService.Api.Infrastructure.Repositories;

public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
{
    public SupplierRepository(ApplicationDbContext context) : base(context)
    {
    }
} 