using System.Text;
using AdPlatformsService.Contracts.Abstractions;
using AdPlatformsService.Contracts.DTOs;

namespace AdPlatformsService.Infrastructure.Parsers;

public sealed class FileParser : IFileParser
{
    public IEnumerable<PlatformLocations> Parse(Stream stream, Encoding? encoding = null)
    {
        encoding ??= Encoding.UTF8;
        using var reader = new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks: true, bufferSize: 4096, leaveOpen: true);

        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var idx = line.IndexOf(':');
            if (idx <= 0)
            {
                continue;
            }

            var name = line[..idx].Trim();
            var locsPart = line[(idx + 1)..];

            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            var rawLocs = locsPart.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var raw in rawLocs)
            {
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }
                unique.Add(raw.Trim());
            }

            yield return new PlatformLocations(name, unique.ToArray());
        }
    }
}


