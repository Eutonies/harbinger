using Harbinger.Domain.Fonts;
using Harbinger.Domain.Util;

using SixLabors.Fonts;

namespace Harbinger.UI.Services;

public record HarbingerFontProvider : HarbingerFontProviderBase
{
    protected override Task<IReadOnlyCollection<HarFont>> DoActualLoad() => Task.Run(async () => SystemFonts.Collection.Families
        .Select(_ => new HarFont(Name: _.Name))
        .ToReadOnly()
    );

    public void InitLoad()
    {
        _ = LoadAll();
    }

}

public static class HarbingerFontProviderExtensions
{
    public static IServiceCollection AddHarbingerFonts(this IServiceCollection services)
    {
        var oneAndOnly = new HarbingerFontProvider();
        oneAndOnly.InitLoad();
        services.AddSingleton(oneAndOnly);
        services.AddSingleton<IHarbingerFontProvider>(oneAndOnly);
        return services;
    }
}
