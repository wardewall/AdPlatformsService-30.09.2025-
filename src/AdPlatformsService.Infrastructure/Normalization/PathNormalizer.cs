using AdPlatformsService.Contracts.Abstractions;

namespace AdPlatformsService.Infrastructure.Normalization;

public sealed class PathNormalizer : IPathNormalizer
{
    public bool TryNormalize(string? input, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var s = input.Trim();
        if (s.Length == 0)
        {
            return false;
        }

        s = s.Replace('\\', '/').ToLowerInvariant();

        // Ensure leading slash
        if (s[0] != '/')
        {
            s = "/" + s;
        }

        // Split and remove empty segments
        var parts = s.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // Rebuild path
        normalized = "/" + string.Join('/', parts);
        return normalized.Length > 0;
    }
}


