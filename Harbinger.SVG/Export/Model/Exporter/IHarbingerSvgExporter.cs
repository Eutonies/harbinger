using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Exporter;

public interface IHarbingerSvgExporter<TExp> 
{
    Option<TExp> Export(EmoSvg Svg, Option<EcoSpec> Css);

}
