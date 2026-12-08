using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgPathElementEmo(string CommandString, Option<EcoSpec> Style) : EmoElem(Style, CommandString)
{
    protected override string ElementName => throw new NotImplementedException();

    protected override Atv[] Attributes => throw new NotImplementedException();
}
