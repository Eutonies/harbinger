using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgGroupEmo(EmoElem[] Children, Option<EcoSpec> Style) : HarbingerSvgElementBaseEmo(Style, Content: Children)
{
    protected override string ElementName => "g";

}
