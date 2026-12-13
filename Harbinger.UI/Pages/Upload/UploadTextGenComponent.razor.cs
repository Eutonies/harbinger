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

    [CascadingParameter]
    public UploadSessionVmo Session { get; set; }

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

    private Option<MarkupString> _renderSvg = Option.None<MarkupString>();
    public Option<MarkupString> RenderSvg => _renderSvg;

    private Task UpdateUIAsync() => InvokeAsync(StateHasChanged);
    private void UpdateUI() => _ = UpdateUIAsync();
    private Task UpdateUIPageAsync() => Session.UpdateUiAsync();
    private void UpdateUIPage() => _ = Session.UpdateUiAsync();

    private Task? _loadFontsTask;

    private string SvgText
    {
        get => field;
        set
        {
            if (field == value)
                return;
            field = value;
            UpdateUI();
            UpdateOutput();
        }
    }

    private Option<HarFont> _selectedFontFamily = Option.None<HarFont>();
    private string FontFamily
    {
        get => field;
        set
        {
            if (field == value)
                return;
            field = value;
            _selectedFontFamily = FontMap.GetOption(field);
            UpdateUI();
            UpdateOutput();
        }
    }


    private Option<HarColor> _selectedFontColor = Option.None<HarColor>();
    private string FontColor
    {
        get => field;
        set
        {
            if (field == null)
                field = "";
            if (field == value)
                return;
            field = value;
            var parsedColor = field.ParseHexColor();
            var parsedAColor = field.ParseHexAColor();
            _selectedFontColor = Option.From(parsedAColor)
                .Or(() => Option.From(parsedColor));
            UpdateUI();
            UpdateOutput();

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

    private void OnRunRenderClicked()
    {
        _renderSvg = Option.From(CreateSvg());
    }

    private void UpdateOutput()
    {
        _renderSvg = Option.From(CreateSvg());
        UpdateUIPage();

    }

    private const string SvgId = "harbinger-uploader-text-render";

    private MarkupString CreateSvg()
    {
        EmbContext.Set(
            fontFamily: _selectedFontFamily.OptRef(), 
            fontSize: EcoFontSize.Rem(1m), 
            fontColor: _selectedFontColor.OptRef()
        );

        var viewBox = EmoVP.Long(EmoXY.Long(0, 0), EmoXY.Long(1000, 1000));
        var builder = EmbSvg.From(svgId: SvgId, viewBox)
            .WithClass(SvgId)
            .WithText("Suneste", at: EmoXY.Long(200,200));
        var buildet = builder.Build();
        var svgText = buildet.ExportToText(noOfSpaces: 0, defaultIncreaseInSpaces: 2);

        var text = svgText;
        return new MarkupString(text);
    }


}
