using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Elements;

public record HarbingerSvgGroupEmo(EmoElem[] Children, AttCommon CommonAttributes) : HarbingerSvgElementBaseEmo(CommonAttributes: CommonAttributes, Content: Children)
{
    protected override string ElementName => "g";

    protected override Atv[] Attributes => [];
    public static IReadOnlySet<EmcField> RelevantSnapshotFields = new HashSet<EmcField>();

    public override IReadOnlySet<EmcField> SnapshotContextFields => RelevantSnapshotFields;
}
