using System.Text;
using AdPlatformsService.Infrastructure.Parsers;

namespace AdPlatformsService.UnitTests;

public class FileParserTests
{
    [Fact]
    public void Parse_SimpleLines_ParsesNamesAndLocations()
    {
        var text = "Яндекс.Директ:/ru\nКрутая реклама:/ru/svrd,/ru\n";
        using var ms = new MemoryStream(Encoding.UTF8.GetBytes(text));
        var p = new FileParser();

        var items = p.Parse(ms).ToArray();

        Assert.Equal(2, items.Length);
        Assert.Equal("Яндекс.Директ", items[0].PlatformName);
        Assert.Contains("/ru", items[0].Locations);
        Assert.Equal("Крутая реклама", items[1].PlatformName);
        Assert.Contains("/ru/svrd", items[1].Locations);
        Assert.Contains("/ru", items[1].Locations);
    }

    [Fact]
    public void Parse_DuplicatedLocations_Dedupes()
    {
        var text = "A:/ru,/ru,/ru/svrd,/ru\n";
        using var ms = new MemoryStream(Encoding.UTF8.GetBytes(text));
        var p = new FileParser();
        var items = p.Parse(ms).ToArray();
        Assert.Single(items);
        Assert.Equal(2, items[0].Locations.Count);
    }
}



