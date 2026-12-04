using System.ComponentModel.DataAnnotations;

namespace Shop.Uil.Dtos;

/// <summary>
/// Модель товара для отображения клиенту
/// </summary>
/// <param name="Id">Идентификатор товара</param>
/// <param name="Name">Название товара</param>
/// <param name="Code">Код товара</param>
public record GoodResponseDto(int Id, string Name, string Code);

/// <summary>
/// Модель для создания или обновления товара
/// </summary>
public class GoodUpsertDto
{
    /// <summary>Название товара (минимум 1 символ)</summary>
    /// <example>Молоко</example>
    [Required(ErrorMessage = "Название товара обязательно")]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Код товара (минимум 1 символ)</summary>
    /// <example>MLK-01</example>
    [Required(ErrorMessage = "Код товара обязателен")]
    [MinLength(1)]
    public string Code { get; set; } = string.Empty;
}
