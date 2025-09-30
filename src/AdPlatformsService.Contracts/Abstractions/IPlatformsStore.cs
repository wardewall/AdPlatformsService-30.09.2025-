using AdPlatformsService.Contracts.DTOs;

namespace AdPlatformsService.Contracts.Abstractions;

/// <summary>
/// In-memory хранилище площадок и локаций с атомарной заменой данных.
/// </summary>
public interface IPlatformsStore
{
    /// <summary>
    /// Полностью заменяет данные на основе перечисления соответствий площадка → локации.
    /// </summary>
    /// <param name="items">Набор платформ с их локациями (нормализованными).</param>
    void Replace(IEnumerable<PlatformLocations> items);

    /// <summary>
    /// Возвращает список площадок, подходящих для локации (учитывая все её префиксы).
    /// </summary>
    /// <param name="location">Нормализованный путь локации.</param>
    /// <returns>Детерминированный набор имён площадок.</returns>
    IReadOnlyCollection<string> Search(string location);
}


