using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgEmo(
    EmoVP ViewPort,
    Option<int> WidthInPixels,
    Option<int> HeightInPixels,
    Option<EcoSpec> Style,
    Option<string> InputIdOverride,
    IReadOnlyCollection<EmoElem> Elements
    ) : EmoElem(Style: Style)
{


    public string ExportToText(int noOfSpaces = 0, int defaultIncreaseInSpaces = 2)
    {
        var sb = MargSB.New(defaultIncreaseSpaces: defaultIncreaseInSpaces, startSpaces: noOfSpaces);
        sb.AppendLine($"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"no\" ?>\n");
        FillInSvgText(sb);
        return sb.ToString();
    }

    protected override void FillInSvgText(MargSB sb)
    {
        var svgElementOpen = SvgElementStartString(viewPort: ViewPort, elementId: ElementId, width: WidthInPixels, height: HeightInPixels, margin: sb.Margin);

        foreach (var elm in Elements) 
            FillerUp(sb, elm);
        sb.AppendLine($"</svg>");
    }


    private static string SvgElementStartString(EmoVP viewPort, string elementId, Option<int> width, Option<int> height, string margin = "")
    {
        var elements = new List<(string Name, Option<string> ValueOpt)>
        {
            ("viewBox", Option.Some(viewPort.PcoString)),
            ("preserveAspectRatio", Option.Some("xMidYMid meet")),
            ("id", Option.Some(elementId)),
            ("width", width.Map(_ => _.ToString())),
            ("height", height.Map(_ => _.ToString()))
        };
        var elemStrings = elements
            .Select(_ => _.ValueOpt.Map(val => $"  {margin}{_.Name}=\"{val}\""))
            .WhereNotNone();
        var attributesString = elemStrings.MakeString("\n");
        var returnee = SvgElementString(attributesString: attributesString, margin: margin);
        return returnee;
    }


    private static string SvgElementString(string attributesString, string margin) => 
$@"{margin}<?xml version=""1.0"" encoding=""UTF-8"" standalone=""no"" ?>
{margin}<svg xmlns=""http://www.w3.org/2000/svg""
{margin}  xmlns:svg=""http://www.w3.org/2000/svg""
{margin}  version=""1.1""
{attributesString}>";

}
