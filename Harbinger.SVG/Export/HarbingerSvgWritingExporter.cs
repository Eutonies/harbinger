using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export;

public class HarbingerSvgWritingExporter : IHarbingerSvgExporter<string>
{
    public Option<string> Export(EmoSvg Svg, Option<HarbingerCssSpecEco> Css)
    {
        throw new NotImplementedException();
    }
}
