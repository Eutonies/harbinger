using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Elements;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgTextEmo(string Text, EmoXY StartPoint, AttCommon CommonAttributes) : HarbingerSvgElementBaseEmo(CommonAttributes: CommonAttributes, Content: Text)
{
    protected override string ElementName => "text";

    protected override Atv[] Attributes => [Atts.X(StartPoint), Atts.Y(StartPoint)];
}
