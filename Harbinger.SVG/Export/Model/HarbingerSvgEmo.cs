using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgEmo(
    EmoVP ViewPort,
    string SvgId,
    Option<int> WidthInPixels,
    Option<int> HeightInPixels,
    Option<EcoSpec> Style,
    EmoElem[] Elements
    ) : EmoElem(Style: Style, Content: Elements)
{


    public string ExportToText(int noOfSpaces = 0, int defaultIncreaseInSpaces = 2)
    {
        var sb = MargSB.New(defaultIncreaseSpaces: defaultIncreaseInSpaces, startSpaces: noOfSpaces);
        sb.AppendLine($"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"no\" ?>\n");
        FillInSvgText(sb);
        return sb.ToString();
    }

    protected override Atv[] Attributes => [
        Atts.String("xmlns", "http://www.w3.org/2000/svg"),
        Atts.String("xmlns:svg", "http://www.w3.org/2000/svg"),
        Atts.String("version", "1.1"),
        Atts.Id(SvgId),
     ];

    protected override Att[] OptionalAttributes => [
        Atts.Height(HeightInPixels.MapVal(_ => _.ToDecimal())),
        Atts.Width(WidthInPixels.MapVal(_ => _.ToDecimal()))
        ];

    protected override string ElementName => "svg";
}
