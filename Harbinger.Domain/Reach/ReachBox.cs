using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Model;
using Harbinger.Domain.Util;

namespace Harbinger.Domain.Reach;

public record ReachBox(HarStripLink Link, int MinX, int MinY, int MaxX, int MaxY) : IExtremed
{
    private static readonly HarColor Transparent = new HarColor(0, 0, 0, 0);
    private decimal Red = 0m;
    private decimal Green = 0m;
    private decimal Blue = 0m;
    private decimal Alpha = 0m;

    private int _count = 0;

    private XYExt? _ext;
    private XYExt Ext => _ext ??= this.Extremes();

    private decimal? _maxDistance;
    public decimal MaxDistance => _maxDistance ??= new List<XY>
    {
        Ext.TopLeft, Ext.TopRight, Ext.BottomLeft, Ext.BottomRight
    }.Select(_ => _.DistanceTo(Link.Coordinate))
     .Max();

    public decimal Distance(XY xy) => Link.Coordinate.DistanceTo(xy);

    public decimal ClosenessWeight(XY xy) => Distance(xy) / MaxDistance;

    public void Add(XY coordinate, HarColor color)
    {
        var weight = ClosenessWeight(coordinate);
        Red += (weight * color.Red);
        Green += (weight * color.Green);
        Blue += (weight * color.Blue);
        Alpha += (weight * color.Alpha);
        _count += 1;
    }

    public HarColor ToColor() => Option.Some(_count)
        .Where(_ => _ > 0)
        .MapVal(_ => _.ToDecimal())
        .Map( cnt => new HarColor(
            Red: (ushort) (Red / cnt).ToUInt(),
            Green: (ushort)(Green / cnt).ToUInt(),
            Blue: (ushort)(Blue / cnt).ToUInt(),
            Alpha: (ushort)(Alpha / cnt).ToUInt()
        )).OrElse(Transparent);

    public HarStripColLnk ToColorLink() => new HarStripColLnk(
        LED: new HarLEDCol(Coordinate: Link.Coordinate, Color: ToColor()),
        Index: Link.LEDIndex,
        Frame: Ext.Frame()
        );

    public ReachBox With(int? minX = null, int? minY = null, int? maxX = null, int? maxY = null) => new ReachBox(
        Link: Link,
        MinX: minX ?? MinX,
        MinY: minY ?? MinY,
        MaxX: maxX ?? MaxX,
        MaxY: maxY ?? MaxY

       );


}
