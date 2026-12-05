using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgTextPathElementEmo(
    string Text,
    )
{
}

public union HarbingerSvgTextPathPathEmo(EmoPath, HarbingerSvgReferenceEmo<EmoPath>)