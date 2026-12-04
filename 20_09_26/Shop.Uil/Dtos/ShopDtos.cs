using System.ComponentModel.DataAnnotations;

namespace Shop.Uil.Dtos;

/// <summary>
/// Модель магазина для отображения клиенту
/// </summary>
/// <param name="Id">Идентификатор магазина</param>
/// <param name="Name">Название магазина</param>
/// <param name="Code">Код магазина</param>
public record ShopResponseDto(int Id, string Name, string Code);

/// <summary>
/// Модель для создания или обновления магазина
/// </summary>
public class ShopUpsertDto
{
    /// <summary>Название магазина (минимум 1 символ)</summary>
    /// <example>Продукты 24</example>
    [Required(ErrorMessage = "Название магазина обязательно")]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Уникальный код магазина (минимум 1 символ)</summary>
    /// <example>PRD-24</example>
    [Required(ErrorMessage = "Код магазина обязателен")]
    [MinLength(1)]
    public string Code { get; set; } = string.Empty;
}
