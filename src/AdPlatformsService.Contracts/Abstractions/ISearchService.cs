namespace AdPlatformsService.Contracts.Abstractions;

/// <summary>
/// Высокоуровневый сервис приложения для загрузки данных и поиска площадок.
/// </summary>
public interface ISearchService
{
    /// <summary>
    /// Полностью загружает данные из текстового потока, заменяя текущее состояние.
    /// </summary>
    void LoadFromStream(Stream stream);

    /// <summary>
    /// Возвращает площадки для запрошенной локации. Вход нормализуется внутри.
    /// </summary>
    IReadOnlyCollection<string> Search(string locationPath);
}


