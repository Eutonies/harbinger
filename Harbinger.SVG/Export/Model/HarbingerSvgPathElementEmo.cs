using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgPathElementEmo(IReadOnlyCollection<Pco> Commands, Option<EcoSpec> Style) : EmoElem(Style)
{
    protected override void FillInSvgText(MargSB stringBuilder)
    {
        var pathDAttr = Commands.

    }
}
