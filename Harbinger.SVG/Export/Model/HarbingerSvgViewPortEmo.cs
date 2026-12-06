using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.SVG.Export.Model.Exporter;

namespace Harbinger.SVG.Export.Model;


public union HarbingerSvgViewPortEmo(HarbingerSvgViewPortEmoDecimal, HarbingerSvgViewPortEmoLong)
{
    public decimal MinX => Get(_ => _.MinXDecimal, _ => _.MinXLong);
    public decimal MinY => Get(_ => _.MinYDecimal, _ => _.MinYLong);
    public decimal MaxX => Get(_ => _.MaxXDecimal, _ => _.MaxXLong);
    public decimal MaxY => Get(_ => _.MaxYDecimal, _ => _.MaxYLong);

    public string PcoString => Get(
        dec => $"{dec.MinXDecimal.PcoFormat()} {dec.MinYDecimal.PcoFormat()} {dec.MaxXDecimal.PcoFormat()} {dec.MaxYDecimal.PcoFormat()}",
        lon => $"{lon.MinXLong.PcoFormat()} {lon.MinYLong.PcoFormat()} {lon.MaxXLong.PcoFormat()} {lon.MaxYLong.PcoFormat()}"
    );

    public bool IsInteger => Get(_ => false, _ => true);
    public bool HasIntegerAncestry => Get(_ => _.HasIntegerAncestry, _ => true);

    private TOut Get<TOut>(Func<EmoVPDec, TOut> decExt, Func<EmoVPLong, TOut> longExt) => this switch
    {
        EmoVPDec de => decExt(de),
        EmoVPLong lo => longExt(lo)
    };



}


public record HarbingerSvgViewPortEmoDecimal(
    decimal MinXDecimal,
    decimal MinYDecimal,
    decimal MaxXDecimal,
    decimal MaxYDecimal,
    bool HasIntegerAncestry = false
    )
{
}
public record HarbingerSvgViewPortEmoLong(
    long MinXLong,
    long MinYLong,
    long MaxXLong,
    long MaxYLong

    )
{
}
