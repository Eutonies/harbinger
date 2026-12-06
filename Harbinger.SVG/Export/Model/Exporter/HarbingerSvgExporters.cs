using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.Exporter;

public static class HarbingerSvgExporters
{
    internal static readonly IHarbingerSvgExporter<string> StringExporter = new HarbingerSvgWritingExporter();


}
