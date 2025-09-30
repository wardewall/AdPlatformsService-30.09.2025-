using System.Text;
using AdPlatformsService.Application.Services;
using AdPlatformsService.Infrastructure.Normalization;
using AdPlatformsService.Infrastructure.Parsers;
using AdPlatformsService.Infrastructure.Storage;

namespace AdPlatformsService.UnitTests;

public class SearchServiceTests
{
    [Fact]
    public void E2E_LoadAndSearch_Works()
    {
        var svc = new SearchService(new FileParser(), new PathNormalizer(), new InMemoryPlatformsStore());
        var text = "Яндекс.Директ:/ru\nКрутая реклама:/ru/svrd\nРевдинский рабочий:/ru/svrd/revda,/ru/svrd/pervik\n";
        using var ms = new MemoryStream(Encoding.UTF8.GetBytes(text));
        svc.LoadFromStream(ms);

        var atMsk = svc.Search("/ru/msk");
        Assert.Contains("Яндекс.Директ", atMsk);

        var atRevda = svc.Search("/ru/svrd/revda");
        Assert.Contains("Яндекс.Директ", atRevda);
        Assert.Contains("Крутая реклама", atRevda);
        Assert.Contains("Ревдинский рабочий", atRevda);
    }
}



