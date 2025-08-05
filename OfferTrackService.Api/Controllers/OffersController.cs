using MediatR;
using Microsoft.AspNetCore.Mvc;
using OfferTrackService.Api.Application.Commands;
using OfferTrackService.Api.Application.Queries;
using OfferTrackService.Api.Models.DTOs;

namespace OfferTrackService.Api.Controllers;

/// <summary>
/// Контроллер для управления офферами автомобилей
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OffersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OffersController> _logger;

    public OffersController(IMediator mediator, ILogger<OffersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Получает список офферов с возможностью поиска, пагинации и сортировки
    /// </summary>
    /// <param name="searchTerm">Поисковый запрос по марке, модели или поставщику</param>
    /// <param name="pageNumber">Номер страницы (по умолчанию: 1)</param>
    /// <param name="pageSize">Размер страницы (по умолчанию: 10)</param>
    /// <param name="sortBy">Поле для сортировки (brand, model, supplierName, registrationDate)</param>
    /// <param name="sortOrder">Порядок сортировки (asc, desc)</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список офферов с информацией о пагинации</returns>
    /// <response code="200">Успешно получен список офферов</response>
    /// <response code="400">Некорректные параметры запроса</response>
    [HttpGet]
    [ProducesResponseType(typeof(OfferSearchResultDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<ActionResult<OfferSearchResultDto>> GetOffers(
        [FromQuery] string? searchTerm,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sortBy = "RegistrationDate",
        [FromQuery] string sortOrder = "desc",
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Получение офферов. Поиск: {SearchTerm}, Страница: {PageNumber}, Размер: {PageSize}", 
            searchTerm, pageNumber, pageSize);

        var query = new GetOffersQuery(searchTerm, pageNumber, pageSize, sortBy, sortOrder);
        var result = await _mediator.Send(query, cancellationToken);
        
        _logger.LogInformation("Получено {Count} офферов из {TotalCount}", result.Offers.Count, result.TotalCount);
        return Ok(result);
    }

    /// <summary>
    /// Создает новый оффер
    /// </summary>
    /// <param name="createOfferDto">Данные для создания оффера</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Созданный оффер</returns>
    /// <response code="201">Оффер успешно создан</response>
    /// <response code="400">Некорректные данные оффера или ошибки валидации</response>
    /// <response code="404">Поставщик не найден</response>
    [HttpPost]
    [ProducesResponseType(typeof(OfferDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<OfferDto>> CreateOffer(
        [FromBody] CreateOfferDto createOfferDto,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Создание нового оффера: {Brand} {Model}, Поставщик ID: {SupplierId}", 
            createOfferDto.Brand, createOfferDto.Model, createOfferDto.SupplierId);

        var command = new CreateOfferCommand(createOfferDto);
        var result = await _mediator.Send(command, cancellationToken);
        
        _logger.LogInformation("Оффер успешно создан с ID: {Id}", result.Id);
        return CreatedAtAction(nameof(GetOffers), new { id = result.Id }, result);
    }

    /// <summary>
    /// Получает список популярных поставщиков по количеству офферов
    /// </summary>
    /// <param name="count">Количество поставщиков для возврата (по умолчанию: 3)</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список популярных поставщиков</returns>
    /// <response code="200">Успешно получен список поставщиков</response>
    [HttpGet("popular-suppliers")]
    [ProducesResponseType(typeof(IEnumerable<PopularSupplierDto>), 200)]
    public async Task<ActionResult<IEnumerable<PopularSupplierDto>>> GetPopularSuppliers(
        [FromQuery] int count = 3,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Получение популярных поставщиков. Количество: {Count}", count);

        var query = new GetPopularSuppliersQuery(count);
        var result = await _mediator.Send(query, cancellationToken);
        
        _logger.LogInformation("Получено {Count} популярных поставщиков", result.Count());
        return Ok(result);
    }
} 