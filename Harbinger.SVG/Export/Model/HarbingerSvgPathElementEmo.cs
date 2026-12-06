using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgPathElementEmo(string CommandString, Option<EcoSpec> Style) : EmoElem(Style)
{
    protected override void FillInSvgText(MargSB stringBuilder)
    {

    }
}
