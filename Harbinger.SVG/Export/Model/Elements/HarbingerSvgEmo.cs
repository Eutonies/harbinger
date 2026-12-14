using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Elements;

public record HarbingerSvgEmo(
    EmoVP ViewBox,
    string SvgId,
    Option<int> WidthInPixels,
    Option<int> HeightInPixels,
    EmoElem[] Elements,
    AttCommon CommonAttributes
    ) : EmoElem(
        CommonAttributes: CommonAttributes,
        Content: Elements)
{


    public string ExportToText(int noOfSpaces = 0, int defaultIncreaseInSpaces = 2)
    {
        var sb = MargSB.New(defaultIncreaseSpaces: defaultIncreaseInSpaces, startSpaces: noOfSpaces);
        sb.AppendLine($"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"no\" ?>\n");
        FillInSvgText(sb);
        return sb.ToString();
    }

    protected override Att[] Attributes => [
        Atts.String("xmlns", "http://www.w3.org/2000/svg"),
        Atts.String("xmlns:svg", "http://www.w3.org/2000/svg"),
        Atts.String("version", "1.1"),
        Atts.ViewBox(ViewBox),
        Atts.Width(WidthInPixels),
        Atts.Height(HeightInPixels)
     ];

    protected override string ElementName => "svg";

    public static IReadOnlySet<EmcField> RelevantSnapshotFields = EmcFields.AllFields;
    public override IReadOnlySet<EmcField> SnapshotContextFields => RelevantSnapshotFields;
}
