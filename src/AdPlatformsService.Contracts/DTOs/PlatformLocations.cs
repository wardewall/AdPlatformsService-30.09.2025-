namespace AdPlatformsService.Contracts.DTOs;

/// <summary>
/// Описывает соответствие рекламной площадки набору локаций.
/// Локации должны быть уже нормализованы (ведущий "/", без завершающего "/", без пустых сегментов).
/// </summary>
public sealed class PlatformLocations
{
    public PlatformLocations(string platformName, IReadOnlyCollection<string> locations)
    {
        if (string.IsNullOrWhiteSpace(platformName))
        {
            throw new ArgumentException("Platform name must be non-empty", nameof(platformName));
        }

        PlatformName = platformName;
        Locations = locations ?? throw new ArgumentNullException(nameof(locations));
    }

    public string PlatformName { get; }

    public IReadOnlyCollection<string> Locations { get; }
}


