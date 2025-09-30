using System.Collections.Immutable;
using System.Threading;
using AdPlatformsService.Contracts.Abstractions;

namespace AdPlatformsService.Infrastructure.Storage;

/// <summary>
/// Хранение на основе префиксного обхода: словарь точных локаций → списки площадок,
/// поиск собирает префиксы запроса и объединяет результаты. Атомарная замена снапшота.
/// </summary>
public sealed class InMemoryPlatformsStore : IPlatformsStore
{
    private ImmutableDictionary<string, ImmutableArray<string>> _locationToPlatforms = ImmutableDictionary<string, ImmutableArray<string>>.Empty;

    public void Replace(IEnumerable<Contracts.DTOs.PlatformLocations> items)
    {
        var dict = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        foreach (var item in items)
        {
            foreach (var loc in item.Locations)
            {
                if (!dict.TryGetValue(loc, out var list))
                {
                    list = new List<string>();
                    dict[loc] = list;
                }
                if (!list.Contains(item.PlatformName, StringComparer.Ordinal))
                {
                    list.Add(item.PlatformName);
                }
            }
        }

        // Стабилизируем порядок по алфавиту
        var immutable = dict.ToImmutableDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value.OrderBy(x => x, StringComparer.Ordinal).ToImmutableArray(),
            StringComparer.Ordinal);

        Interlocked.Exchange(ref _locationToPlatforms, immutable);
    }

    public IReadOnlyCollection<string> Search(string location)
    {
        var snapshot = Volatile.Read(ref _locationToPlatforms);
        if (snapshot.Count == 0)
        {
            return Array.Empty<string>();
        }

        // Собираем все префиксы: /ru/svrd/revda -> /ru, /ru/svrd, /ru/svrd/revda
        var result = new HashSet<string>(StringComparer.Ordinal);
        var parts = location.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var current = string.Empty;
        for (int i = 0; i < parts.Length; i++)
        {
            current = current.Length == 0 ? "/" + parts[i] : current + "/" + parts[i];
            if (snapshot.TryGetValue(current, out var list))
            {
                foreach (var p in list)
                {
                    result.Add(p);
                }
            }
        }

        if (result.Count == 0)
        {
            return Array.Empty<string>();
        }

        var ordered = result.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        return ordered;
    }
}


