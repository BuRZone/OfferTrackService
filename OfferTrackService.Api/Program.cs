using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OfferTrackService.Api.Application.Behaviors;
using OfferTrackService.Api.Application.Handlers;
using OfferTrackService.Api.Application.Validators;
using OfferTrackService.Api.Data;
using OfferTrackService.Api.Infrastructure.Mapping;
using OfferTrackService.Api.Infrastructure.Middleware;
using OfferTrackService.Api.Infrastructure.Repositories;

namespace OfferTrackService.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new() { Title = "Offer Track Service API", Version = "v1" });
            
            // Настройка схем для ошибок
            c.MapType<ProblemDetails>(() => new()
            {
                Type = "object",
                Properties = new Dictionary<string, OpenApiSchema>
                {
                    ["type"] = new() { Type = "string", Description = "URI ссылка на тип ошибки" },
                    ["title"] = new() { Type = "string", Description = "Краткое описание ошибки" },
                    ["status"] = new() { Type = "integer", Description = "HTTP статус код" },
                    ["detail"] = new() { Type = "string", Description = "Подробное описание ошибки" },
                    ["instance"] = new() { Type = "string", Description = "URI запроса, вызвавшего ошибку" }
                }
            });


        });

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.")));

        builder.Services.AddAutoMapper(typeof(AutoMapperProfile));
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetOffersQueryHandler).Assembly));

        // Регистрация валидаторов FluentValidation
        builder.Services.AddValidatorsFromAssemblyContaining<CreateOfferDtoValidator>();

        // Регистрация поведения валидации в MediatR pipeline
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        builder.Services.AddScoped<IOfferRepository, OfferRepository>();
        builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Offer Track Service API v1");
                c.RoutePrefix = "swagger";
            });
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();
        
        // Добавляем middleware для обработки исключений
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.MapControllers();
        app.MapFallbackToFile("index.html");

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            
            try
            {
                DbInitializer.Initialize(context);
                logger.LogInformation("База данных успешно инициализирована");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при инициализации базы данных");
            }
        }

        app.Run();
    }
}
