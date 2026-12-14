using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Elements;

public record HarbingerSvgTextPathEmo(
    string Text,
    EmoTextPathPath Path,
    AttCommon CommonAttributes
    ) : EmoElem(CommonAttributes, new EmoElem[0])
{
    protected override string ElementName => "textPath";


    private Option<EmoRef> _pathReference = Path switch
    {
        EmoRef reffie => Option.Some(reffie),
        _ => Option.None<EmoRef>()
    };

    private Option<IPcbStatEnd> _command = Path switch
    {
        IPcbStatEnd st => Option.Some(st),
        _ => Option.None<IPcbStatEnd>()
    };

    protected override Att[] Attributes => _pathReference
        .Map(Atts.Reference)
        .Concat(
            _command.Map(_ => Atts.PathCommand(_))
        )
       .ToArray();

    public override IReadOnlySet<EmcField> SnapshotContextFields => RelevantSnapshotFields; 
    public static IReadOnlySet<EmcField> RelevantSnapshotFields = EmcFields.FontFields
        .Concat(EmcFields.DrawingFields)
        .ToHashSet();


}

public union HarbingerSvgTextPathPathEmo(IPcbStatEnd, EmoRef)
{

}

