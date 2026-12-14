using Harbinger.Domain.Model;
using Harbinger.Domain.Util;

using Microsoft.AspNetCore.Components;

namespace Harbinger.UI.Pages.Upload;

public partial record UploadSessionVmo
{
    private HarFont[] _availableFonts = [];
    public HarFont[] AvailableFonts => _availableFonts;
    private IReadOnlyDictionary<string, HarFont>? _fontMap;
    public IReadOnlyDictionary<string, HarFont> FontMap => (_fontMap ??= AvailableFonts
        .Cipe(_ => _.Length > 0)?
        .ToDictionarySafe(_ => _.Key)) ?? new Dictionary<string, HarFont>();

    public Option<HarFont> SelectedFont => Option.From(FontFamily)
        .WhereNot(string.IsNullOrWhiteSpace)
        .FlatMap(nam => FontMap.GetOption(nam));
    private Task? _loadFontsTask;

    private async Task InitAvailableFonts()
    {
        _loadFontsTask ??= Task.Run(async () =>
        {
            using var scope = ScopeFactory.CreateScope();
            var fontProvider = scope.ServiceProvider.GetRequiredService<HarFontProv>();
            _availableFonts = (await fontProvider.LoadAll())
                .OrderBy(_ => _.Key)
                .ToArray();
            await UpdateUiAsync();
        });

    }

}
