using Harbinger.Domain.Model;
using Harbinger.Domain.Util;

using Microsoft.AspNetCore.Components;

namespace Harbinger.UI.Pages.Upload;

public partial record UploadSessionVmo
{
    private Option<MarkupString> _renderSvg = Option.None<MarkupString>();
    public Option<MarkupString> RenderSvg => _renderSvg;
    private Option<HarColor> _selectedFontColor = Option.None<HarColor>();

    public const string SvgId = "harbinger-uploader-text-render";

    private MarkupString CreateSvg()
    {
        Emc.Set(
            fontFamily: _selectedFontFamily.OptRef(),
            fontSize: EcoFontSize.Rem(1m),
            fontColor: _selectedFontColor.OptRef(),
            stroke: _selectedFontColor.OptRef(),
            fill: _selectedFontColor.OptRef()
        );

        var viewBox = EmoVP.Long(EmoXY.Long(0, 0), EmoXY.Long(720, 240));
        var builder = EmbSvg.From(svgId: SvgId, viewBox)
            .WithPosition(EcoPos.Relative)
            .WithZIndex(10)
            .WithWidth(EcoLength.Percent(100))
            .WithHeight(EcoLength.Percent(100))
            .WithClass(SvgId)
            .WithText(SvgText, at: EmoXY.Long(200, 40));
        var buildet = builder.Build();
        var svgText = buildet.ExportToText(noOfSpaces: 0, defaultIncreaseInSpaces: 2);

        var text = svgText;
        return new MarkupString(text);
    }

    public string SvgText
    {
        get => field;
        set
        {
            if (field == value)
                return;
            field = value;
            UpdateUi();
            UpdateOutput();
        }
    }

    private Option<HarFont> _selectedFontFamily = Option.None<HarFont>();
    public string FontFamily
    {
        get => field;
        set
        {
            if (field == value)
                return;
            field = value;
            _selectedFontFamily = FontMap.GetOption(field);
            UpdateUi();
            UpdateOutput();
        }
    }


    public string FontColor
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
            Console.WriteLine($"Parseds: {parsedAColor}, {parsedColor}, {field}");
            _selectedFontColor = Option.From(parsedAColor)
                .Or(() => Option.From(parsedColor));
            UpdateUi();
            UpdateOutput();

        }
    }

    private void UpdateOutput()
    {
        _renderSvg = Option.From(CreateSvg());
        UpdateUi();

    }

}
