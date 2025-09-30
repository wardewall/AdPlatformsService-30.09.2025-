using System.Text;
using AdPlatformsService.Contracts.Abstractions;
using AdPlatformsService.Contracts.DTOs;

namespace AdPlatformsService.Application.Services;

public sealed class SearchService : ISearchService
{
    private readonly IFileParser _fileParser;
    private readonly IPathNormalizer _pathNormalizer;
    private readonly IPlatformsStore _store;

    public SearchService(IFileParser fileParser, IPathNormalizer pathNormalizer, IPlatformsStore store)
    {
        _fileParser = fileParser;
        _pathNormalizer = pathNormalizer;
        _store = store;
    }

    public void LoadFromStream(Stream stream)
    {
        var raw = _fileParser.Parse(stream, Encoding.UTF8);

        var normalized = new List<PlatformLocations>();
        foreach (var item in raw)
        {
            var normalizedLocs = new List<string>();
            foreach (var loc in item.Locations)
            {
                if (_pathNormalizer.TryNormalize(loc, out var norm))
                {
                    normalizedLocs.Add(norm);
                }
            }

            if (normalizedLocs.Count > 0)
            {
                normalized.Add(new PlatformLocations(item.PlatformName, normalizedLocs));
            }
        }

        _store.Replace(normalized);
    }

    public IReadOnlyCollection<string> Search(string locationPath)
    {
        if (!_pathNormalizer.TryNormalize(locationPath, out var normalized))
        {
            return Array.Empty<string>();
        }

        return _store.Search(normalized);
    }
}


