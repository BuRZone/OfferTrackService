using OfferTrackService.Api.Models.Entities;

namespace OfferTrackService.Api.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Suppliers.Any())
        {
            return;
        }

        var suppliers = new List<Supplier>
        {
            new() { Name = "АвтоВАЗ", CreatedDate = DateTime.Now.AddDays(-30) },
            new() { Name = "BMW Group", CreatedDate = DateTime.Now.AddDays(-25) },
            new() { Name = "Mercedes-Benz", CreatedDate = DateTime.Now.AddDays(-20) },
            new() { Name = "Toyota Motor", CreatedDate = DateTime.Now.AddDays(-15) },
            new() { Name = "Volkswagen Group", CreatedDate = DateTime.Now.AddDays(-10) }
        };

        context.Suppliers.AddRange(suppliers);
        context.SaveChanges();

        var offers = new List<Offer>
        {
            new() { Brand = "Lada", Model = "Granta", SupplierId = 1, RegistrationDate = DateTime.Now.AddDays(-5) },
            new() { Brand = "Lada", Model = "Vesta", SupplierId = 1, RegistrationDate = DateTime.Now.AddDays(-4) },
            new() { Brand = "Lada", Model = "Niva", SupplierId = 1, RegistrationDate = DateTime.Now.AddDays(-3) },
            new() { Brand = "BMW", Model = "X5", SupplierId = 2, RegistrationDate = DateTime.Now.AddDays(-6) },
            new() { Brand = "BMW", Model = "3 Series", SupplierId = 2, RegistrationDate = DateTime.Now.AddDays(-5) },
            new() { Brand = "BMW", Model = "5 Series", SupplierId = 2, RegistrationDate = DateTime.Now.AddDays(-4) },
            new() { Brand = "BMW", Model = "X3", SupplierId = 2, RegistrationDate = DateTime.Now.AddDays(-3) },
            new() { Brand = "Mercedes", Model = "C-Class", SupplierId = 3, RegistrationDate = DateTime.Now.AddDays(-7) },
            new() { Brand = "Mercedes", Model = "E-Class", SupplierId = 3, RegistrationDate = DateTime.Now.AddDays(-6) },
            new() { Brand = "Mercedes", Model = "S-Class", SupplierId = 3, RegistrationDate = DateTime.Now.AddDays(-5) },
            new() { Brand = "Toyota", Model = "Camry", SupplierId = 4, RegistrationDate = DateTime.Now.AddDays(-8) },
            new() { Brand = "Toyota", Model = "Corolla", SupplierId = 4, RegistrationDate = DateTime.Now.AddDays(-7) },
            new() { Brand = "Volkswagen", Model = "Passat", SupplierId = 5, RegistrationDate = DateTime.Now.AddDays(-9) },
            new() { Brand = "Volkswagen", Model = "Golf", SupplierId = 5, RegistrationDate = DateTime.Now.AddDays(-8) },
            new() { Brand = "Audi", Model = "A4", SupplierId = 5, RegistrationDate = DateTime.Now.AddDays(-7) }
        };

        context.Offers.AddRange(offers);
        context.SaveChanges();
    }
} 