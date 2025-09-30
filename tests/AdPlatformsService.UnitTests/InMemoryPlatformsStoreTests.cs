using AdPlatformsService.Contracts.DTOs;
using AdPlatformsService.Infrastructure.Storage;

namespace AdPlatformsService.UnitTests;

public class InMemoryPlatformsStoreTests
{
    [Fact]
    public void Search_PrefixAggregation_ReturnsExpected()
    {
        var store = new InMemoryPlatformsStore();
        store.Replace(new[]
        {
            new PlatformLocations("Яндекс.Директ", new[]{"/ru"}),
            new PlatformLocations("Крутая реклама", new[]{"/ru/svrd"}),
            new PlatformLocations("Ревдинский рабочий", new[]{"/ru/svrd/revda","/ru/svrd/pervik"}),
            new PlatformLocations("Газета уральских москвичей", new[]{"/ru/msk","/ru/permobl","/ru/chelobl"}),
        });

        var atRu = store.Search("/ru").ToArray();
        Assert.Single(atRu);
        Assert.Contains("Яндекс.Директ", atRu);

        var atSvrd = store.Search("/ru/svrd").ToArray();
        Assert.Equal(2, atSvrd.Length);
        Assert.Contains("Яндекс.Директ", atSvrd);
        Assert.Contains("Крутая реклама", atSvrd);

        var atRevda = store.Search("/ru/svrd/revda").ToArray();
        Assert.Equal(3, atRevda.Length);
        Assert.Contains("Яндекс.Директ", atRevda);
        Assert.Contains("Крутая реклама", atRevda);
        Assert.Contains("Ревдинский рабочий", atRevda);
    }
}



