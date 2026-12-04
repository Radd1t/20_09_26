using System.ComponentModel.DataAnnotations;

namespace Shop.Uil.Dtos;

/// <summary>
/// Модель клиента для отображения
/// </summary>
/// <param name="Id">Идентификатор клиента</param>
/// <param name="FirstName">Имя</param>
/// <param name="LastName">Фамилия</param>
/// <param name="Patronymic">Отчество (может отсутствовать)</param>
/// <param name="Birthday">Дата рождения</param>
public record ClientResponseDto(int Id, string FirstName, string LastName, string? Patronymic, DateTime Birthday);

/// <summary>
/// Модель для создания или обновления клиента
/// </summary>
public class ClientUpsertDto
{
    /// <summary>Имя (минимум 1 символ)</summary>
    /// <example>Иван</example>
    [Required(ErrorMessage = "Имя обязательно")]
    [MinLength(1)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Фамилия (минимум 1 символ)</summary>
    /// <example>Иванов</example>
    [Required(ErrorMessage = "Фамилия обязательна")]
    [MinLength(1)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>Отчество (необязательно)</summary>
    /// <example>Иванович</example>
    public string? Patronymic { get; set; }

    /// <summary>Дата рождения</summary>
    /// <example>1990-05-20T00:00:00</example>
    public DateTime Birthday { get; set; }
}
