using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgTextEmo(string Text, EmoXY StartPoint, Option<EcoSpec> Style) : HarbingerSvgElementBaseEmo(Style, Content: Text)
{
    protected override string ElementName => "text";

    protected override Atv[] Attributes => [Atts.X(StartPoint), Atts.Y(StartPoint)];
}
