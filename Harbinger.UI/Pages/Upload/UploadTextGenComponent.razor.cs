using System.Runtime.InteropServices;
using System.Text;

using Harbinger.Domain.Fonts;
using Harbinger.Domain.Model;
using Harbinger.Domain.Util;
using Harbinger.UI.Persistence.Strip;
using Harbinger.UI.Util;

using Microsoft.AspNetCore.Components;

using SixLabors.Fonts;

namespace Harbinger.UI.Pages.Upload;

public partial class UploadTextGenComponent
{
    private const string DefaultFontFamily = "Bodoni";

    [Inject]
    public IHarbingerFontProvider FontProvider { get; set; }

    private const string InputClassBase = "upload-text-gen-input";
    private static readonly string InputGroupClassBase = InputClassBase.CssConcat("grp");
    private static readonly string InputLabelClassBase = InputClassBase.CssConcat("label");
    private string InputClass(string inputName) => InputClassBase.CssSplitPer(inputName);
    private string InputGrpClass(string inputName) => InputGroupClassBase.CssSplitPer(inputName);
    private string InputLabelClass(string inputName) => InputLabelClassBase.CssSplitPer(inputName);
    private HarFont[] _availableFonts = [];
    private HarFont[] AvailableFonts => _availableFonts;
    private IReadOnlyDictionary<string, HarFont>? _fontMap;
    private IReadOnlyDictionary<string, HarFont> FontMap => (_fontMap ??= AvailableFonts
        .Cipe(_ => _.Length > 0)?
        .ToDictionarySafe(_ => _.Key)) ?? new Dictionary<string, HarFont>();

    private Option<HarFont> SelectedFont => Option.From(FontFamily)
        .WhereNot(string.IsNullOrWhiteSpace)
        .FlatMap(nam => FontMap.GetOption(nam));

    private Task UpdateUIAsync() => InvokeAsync(StateHasChanged);
    private void UpdateUI() => _ = UpdateUIAsync();

    private Task? _loadFontsTask;

    private string SvgText
    {
        get => field;
        set
        {
            if (field == value)
                return;
            field = value;
        }
    }

    private string FontFamily
    {
        get => field;
        set
        {
            if (field == value)
                return;
            field = value;
            UpdateUI();
        }
    }


    protected override void OnParametersSet()
    {
        _loadFontsTask ??= Task.Run(async () =>
        {
            _availableFonts = (await FontProvider.LoadAll())
                .OrderBy(_ => _.Key)
                .ToArray();
            await UpdateUIAsync();
        });
    }

    private MarkupString CreateSvg()
    {
        var text = SvgText;
        return new MarkupString(text);
        


    }


}
