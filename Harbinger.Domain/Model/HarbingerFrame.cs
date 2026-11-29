using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.Domain.Model;

public record HarbingerFrame(int MinX, int MinY, int MaxX, int MaxY) : IExtremed
{
    public HarbingerFrame(int width, int height) : this(MinX: 0, MinY: 0, MaxX: width, MaxY: height) { }

    public static HarFram From(int minX, int minY, int maxX, int maxY) => new HarFram(minX, minY, maxX, maxY);
    public static HarFram From(int width, int height) => new HarFram(width, height);

    public HarFram WithWidth(int width) => (width.ToDecimal() / WidthDecimal)
        .Pipe(fact => new HarFram(width: width, height: (HeightDecimal * fact).ToInt()));
    public HarFram WithHeight(int height) => (height.ToDecimal() / HeightDecimal)
        .Pipe(fact => new HarFram(width: (WidthDecimal * fact).ToInt(), height: height));



    public readonly XY TopLeft = new XY(MinX, MinY);
    public readonly XY TopRight = new XY(MaxX, MinY);
    public readonly XY BottomLeft = new XY(MinX, MaxY);
    public readonly XY BottomRight = new XY(MaxX, MaxX);

    public readonly int Width = MaxX - MinX;
    public readonly int Height = MaxY - MinY;

    private decimal? _widthDecimal;
    public decimal WidthDecimal => _widthDecimal ??= Width;

    private decimal? _heightDecimal;
    public decimal HeightDecimal => _heightDecimal ??= Height;

    /// <summary>
    /// At least for now, we assume that frame boundaries run parallel to X- and Y- axis respectively
    /// </summary>
    /// <param name="point"></param>
    /// <returns></returns>
    public bool IsWithinFrame(XY point) => IsWithinFrameOnX(point) && IsWithinFrameOnY(point);

    public bool IsWithinFrameOnX(XY point) => point.X >= MinX && point.X <= MaxX;
    public bool IsWithinFrameOnY(XY point) => point.Y >= MinY && point.Y <= MaxY;

    public bool IsSameAs(HarFram oth) => MinX == oth.MinX && MinY == oth.MinY && MaxX == oth.MaxX && MaxY == oth.MaxY;


    /// <summary>
    /// Mapping be: to frame / from frame
    /// </summary>
    /// <param name="framTo"></param>
    /// <param name="framFrom"></param>
    /// <returns></returns>
    public static HarMap operator /(HarFram framTo, HarFram framFrom) => new HarMap(From: framFrom, To: framTo);

    public static HarFram operator *(HarFram fram, decimal factor) => new HarFram(
        MinX: fram.MinX.MultiplyAndConvert(factor),
        MinY: fram.MinY.MultiplyAndConvert(factor),
        MaxX: fram.MaxX.MultiplyAndConvert(factor),
        MaxY: fram.MaxY.MultiplyAndConvert(factor)
        );
    public static HarFram operator +(HarFram fram, XY vector) => new HarFram(
        MinX: fram.MinX + vector.X,
        MinY: fram.MinY + vector.Y,
        MaxX: fram.MaxX + vector.X,
        MaxY: fram.MaxY + vector.Y
      );

    public HarFram Deform(int addToMinX = 0, int addToMinY = 0, int addToMaxX = 0, int addToMaxY = 0) =>
        new HarFram(MinX: MinX + addToMinX, MinY: MinY + addToMinY, MaxX: MaxX + addToMaxX, MaxY: MaxY + addToMaxY);




    public static HarFram Framing(IEnumerable<HarLED> leds, int marginX = 0, int marginY = 0)
    {
        var (minX, minY, maxX, maxY) = Tuples.InitTuple4(() => 0);
        foreach(var led in leds)
        {
            var (x, y) = led.Coordinate;
            if (x < minX)
                minX = x;
            else if (x > maxX)
                maxX = x;
            if (y < minY)
                minY = y;
            else if (y > maxY)
                maxY = y;
        }
        return new HarFram(MinX: minX - marginX, MinY: minY - marginY, MaxX: maxX + marginX, MaxY: maxY + marginY);

    }


}
