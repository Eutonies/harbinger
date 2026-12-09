using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgTextPathEmo(
    string Text,
    EmoTextPathPath Path,
    Option<EcoSpec> Style
    ) : EmoElem(Style, new EmoElem[0])
{
    protected override string ElementName => "textPath";

    protected override Atv[] Attributes => throw new NotImplementedException();
}

public union HarbingerSvgTextPathPathEmo(HarbingerSvgPathEmo, EmoRefPath)
{

}

