using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Elements;

public record HarbingerSvgPathEmo(string CommandString, AttCommon CommonAttributes) : EmoElem(CommonAttributes: CommonAttributes, CommandString)
{
    protected override string ElementName => "path";

    protected override Att[] Attributes => [Atts.PathCommand(CommandString)];

    public override IReadOnlySet<EmcField> SnapshotContextFields => RelevantSnapshotFields;

    public static IReadOnlySet<EmcField> RelevantSnapshotFields = EmcFields.DrawingFields;
}
