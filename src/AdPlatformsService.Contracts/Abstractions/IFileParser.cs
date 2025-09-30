using AdPlatformsService.Contracts.DTOs;

namespace AdPlatformsService.Contracts.Abstractions;

/// <summary>
/// Парсит текстовый файл площадок формата: "Площадка:loc1,loc2,...".
/// Нормализация локаций должна выполняться отдельно (через IPathNormalizer).
/// </summary>
public interface IFileParser
{
    /// <summary>
    /// Разбирает поток построчно. Некорректные строки пропускаются с отчётом.
    /// </summary>
    /// <param name="stream">Входной поток текста в кодировке UTF-8 по умолчанию.</param>
    /// <param name="encoding">Необязательная кодировка.</param>
    /// <returns>Перечисление PlatformLocations без нормализации путей.</returns>
    IEnumerable<PlatformLocations> Parse(Stream stream, System.Text.Encoding? encoding = null);
}


