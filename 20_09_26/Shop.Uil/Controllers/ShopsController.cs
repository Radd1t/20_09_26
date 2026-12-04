using Microsoft.AspNetCore.Mvc;
using Shop.Bll;
using Shop.Bll.Services;
using Shop.Uil.Dtos;

namespace Shop.Uil.Controllers;

/// <summary>
/// Управление магазинами торговой сети
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ShopsController : ControllerBase
{
    private readonly IShopService _shopService;

    public ShopsController(IShopService shopService)
    {
        _shopService = shopService;
    }

    /// <summary>
    /// Получить список всех магазинов
    /// </summary>
    /// <returns>Коллекция магазинов</returns>
    /// <response code="200">Список магазинов успешно получен</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ShopResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ShopResponseDto>> GetAll()
    {
        var shops = _shopService.GetAll();
        var response = shops.Select(s => new ShopResponseDto(s.Id, s.Name, s.Code));
        return Ok(response);
    }

    /// <summary>
    /// Получить магазин по идентификатору
    /// </summary>
    /// <param name="id">Уникальный идентификатор магазина</param>
    /// <response code="200">Магазин найден</response>
    /// <response code="404">Магазин с указанным ID не найден</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ShopResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ShopResponseDto> GetById(int id)
    {
        var shop = _shopService.GetById(id);
        if (shop is null)
            return NotFound($"Магазин с ID {id} не найден.");

        return Ok(new ShopResponseDto(shop.Id, shop.Name, shop.Code));
    }

    /// <summary>
    /// Создать новый магазин
    /// </summary>
    /// <param name="dto">Данные нового магазина</param>
    /// <response code="201">Магазин успешно создан</response>
    /// <response code="400">Нарушены бизнес-правила (например, пустое имя или код)</response>
    [HttpPost]
    [ProducesResponseType(typeof(ShopResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ShopResponseDto> Create([FromBody] ShopUpsertDto dto)
    {
        try
        {
            // Создаём сущность BLL: сработают проверки из ShopBlo.
            // Id = 0, настоящий Id присвоит сервис.
            var shopBlo = new ShopBlo(0, dto.Name, dto.Code);
            var created = _shopService.Add(shopBlo);

            var response = new ShopResponseDto(created.Id, created.Name, created.Code);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Обновить данные существующего магазина
    /// </summary>
    /// <param name="id">Идентификатор обновляемого магазина</param>
    /// <param name="dto">Новые данные магазина</param>
    /// <response code="204">Данные успешно обновлены</response>
    /// <response code="400">Ошибка валидации бизнес-логики</response>
    /// <response code="404">Магазин не найден</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] ShopUpsertDto dto)
    {
        try
        {
            var existing = _shopService.GetById(id);
            if (existing is null)
                return NotFound();

            existing.Name = dto.Name;
            existing.Code = dto.Code;
            _shopService.Update(existing);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Удалить магазин
    /// </summary>
    /// <param name="id">Идентификатор магазина</param>
    /// <response code="204">Магазин успешно удален</response>
    /// <response code="404">Магазин не найден</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var deleted = _shopService.Delete(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
