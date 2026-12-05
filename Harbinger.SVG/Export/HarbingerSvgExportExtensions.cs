using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export;

public static class HarbingerSvgExportExtensions
{

    extension(EmoSvg svg)
    {
        public Option<string> ExportToText(Option<HarbingerCssSpecEco> css) => Expers.StringExporter.Export(svg, css);
    }

}
