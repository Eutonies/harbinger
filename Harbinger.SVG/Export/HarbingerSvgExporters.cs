using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export;

public static class HarbingerSvgExporters
{
    internal static readonly IHarbingerSvgExporter<string> StringExporter = new HarbingerSvgWritingExporter();


}
