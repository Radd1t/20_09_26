using Microsoft.AspNetCore.Mvc;
using Shop.Bll;
using Shop.Bll.Services;
using Shop.Uil.Dtos;

namespace Shop.Uil.Controllers;

/// <summary>
/// Управление товарами
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class GoodsController : ControllerBase
{
    private readonly IGoodService _goodService;

    public GoodsController(IGoodService goodService)
    {
        _goodService = goodService;
    }

    /// <summary>
    /// Получить список всех товаров
    /// </summary>
    /// <returns>Коллекция товаров</returns>
    /// <response code="200">Список товаров успешно получен</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GoodResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<GoodResponseDto>> GetAll()
    {
        var goods = _goodService.GetAll();
        var response = goods.Select(g => new GoodResponseDto(g.Id, g.Name, g.Code));
        return Ok(response);
    }

    /// <summary>
    /// Получить товар по идентификатору
    /// </summary>
    /// <param name="id">Уникальный идентификатор товара</param>
    /// <response code="200">Товар найден</response>
    /// <response code="404">Товар с указанным ID не найден</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GoodResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<GoodResponseDto> GetById(int id)
    {
        var good = _goodService.GetById(id);
        if (good is null)
            return NotFound($"Товар с ID {id} не найден.");

        return Ok(new GoodResponseDto(good.Id, good.Name, good.Code));
    }

    /// <summary>
    /// Создать новый товар
    /// </summary>
    /// <param name="dto">Данные нового товара</param>
    /// <response code="201">Товар успешно создан</response>
    /// <response code="400">Нарушены бизнес-правила (например, пустое имя или код)</response>
    [HttpPost]
    [ProducesResponseType(typeof(GoodResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<GoodResponseDto> Create([FromBody] GoodUpsertDto dto)
    {
        try
        {
            var goodBlo = new GoodBlo(0, dto.Name, dto.Code);
            var created = _goodService.Add(goodBlo);

            var response = new GoodResponseDto(created.Id, created.Name, created.Code);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Обновить данные существующего товара
    /// </summary>
    /// <param name="id">Идентификатор обновляемого товара</param>
    /// <param name="dto">Новые данные товара</param>
    /// <response code="204">Данные успешно обновлены</response>
    /// <response code="400">Ошибка валидации бизнес-логики</response>
    /// <response code="404">Товар не найден</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, [FromBody] GoodUpsertDto dto)
    {
        try
        {
            var existing = _goodService.GetById(id);
            if (existing is null)
                return NotFound();

            existing.Name = dto.Name;
            existing.Code = dto.Code;
            _goodService.Update(existing);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Удалить товар
    /// </summary>
    /// <param name="id">Идентификатор товара</param>
    /// <response code="204">Товар успешно удален</response>
    /// <response code="404">Товар не найден</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var deleted = _goodService.Delete(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
