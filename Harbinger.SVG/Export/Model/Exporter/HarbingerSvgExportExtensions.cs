using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Exporter;

public static class HarbingerSvgExportExtensions
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");

    public static string PcoFormat(this decimal dec, int noOfDecimals = 4) => dec.ToString($"F{noOfDecimals}", EnUs);
    public static string PcoFormat(this long lon) => lon.ToString("D", EnUs);



    extension(EmoSvg svg)
    {
        public Option<string> ExportToText(Option<EcoSpec> css) => Expers.StringExporter.Export(svg, css);
    }


}
