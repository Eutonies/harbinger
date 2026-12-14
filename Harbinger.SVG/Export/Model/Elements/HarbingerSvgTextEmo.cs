using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.Elements;

public record HarbingerSvgTextEmo(string Text, EmoXY StartPoint, AttCommon CommonAttributes) : HarbingerSvgElementBaseEmo(CommonAttributes: CommonAttributes, Content: Text)
{
    protected override string ElementName => "text";

    protected override Atv[] Attributes => [Atts.X(StartPoint), Atts.Y(StartPoint)];

    public override IReadOnlySet<EmcField> SnapshotContextFields => RelevantSnapshotFields;

    public static IReadOnlySet<EmcField> RelevantSnapshotFields = EmcFields.FontFields.Concat(EmcFields.DrawingFields).ToHashSet();

}
