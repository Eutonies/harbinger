using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Exporter;

public class HarbingerSvgWritingExporter : IHarbingerSvgExporter<string>
{
    public Option<string> Export(EmoSvg Svg, Option<EcoSpec> Css)
    {
        throw new NotImplementedException();
    }
}
