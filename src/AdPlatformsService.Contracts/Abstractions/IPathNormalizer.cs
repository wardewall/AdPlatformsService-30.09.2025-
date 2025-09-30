namespace AdPlatformsService.Contracts.Abstractions;

/// <summary>
/// Нормализует строку локации к каноническому виду.
/// Требования: ведущий "/", без завершающего "/", без пустых сегментов, нижний регистр.
/// </summary>
public interface IPathNormalizer
{
    /// <summary>
    /// Пытается нормализовать входную строку локации.
    /// </summary>
    /// <param name="input">Исходный путь локации.</param>
    /// <param name="normalized">Нормализованный путь (если успешен).</param>
    /// <returns>true, если нормализация успешна; иначе false.</returns>
    bool TryNormalize(string? input, out string normalized);
}


