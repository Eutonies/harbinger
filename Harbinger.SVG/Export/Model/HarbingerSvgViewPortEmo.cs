using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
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

    public static EmoVPDec Decimal(EmoXY upperLeft, EmoXY lowerRight) => new EmoVPDec(MinXDecimal: upperLeft.X, MinYDecimal: upperLeft.Y, MaxXDecimal: lowerRight.X, MaxYDecimal: lowerRight.Y);
    public static EmoVPDec Decimal(EmoXY upperLeft, decimal width, decimal height) => Decimal(upperLeft: upperLeft, lowerRight: upperLeft + (width, height));
    public static EmoVPLong Long(EmoXY upperLeft, EmoXY lowerRight) => new EmoVPLong(MinXLong: upperLeft.X.ToLong(), MinYLong: upperLeft.Y.ToLong(), MaxXLong: lowerRight.X.ToLong(), MaxYLong: lowerRight.Y.ToLong());
    public static EmoVPLong Long(EmoXY upperLeft, long width, long height) => Long(upperLeft: upperLeft, lowerRight: upperLeft + (width, height));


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
