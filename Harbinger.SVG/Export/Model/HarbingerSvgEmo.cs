using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgEmo(
    XYExt ViewPort,
    Option<int> WidthInPixels,
    Option<int> HeightInPixels
    
    )
{
}

public union HarbingerSvgContent(Emo)
