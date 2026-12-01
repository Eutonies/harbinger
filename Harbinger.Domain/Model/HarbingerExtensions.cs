using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.Domain.Model;

public static class HarbingerExtensions
{
    public static HarFram Framing(this IEnumerable<HarLED> leds) => HarFram.Framing(leds);

    public static HarFram Framing(this HarStrip strip) => strip
        .Select(_ => _.LED)
        .Framing();

    public static HarStrip ScaleToWidth(this HarStrip str, int width) => str.Frame.WithWidth(width)
        .Pipe(str.ScaledTo);

    public static HarStrip ScaleToHeight(this HarStrip str, int height) => str.Frame.WithHeight(height)
        .Pipe(str.ScaledTo);

    public static HarLED ToLED(this XY xy) => new HarLED(xy);

    public static HarStripLinkCol ToStripColumn(this HarLED led, int index, int columnIndex) =>
        new HarStripLinkCol(led, LEDIndex: index, ColumnIndex: columnIndex);
    public static HarStripLinkTurn ToStripTurn(this HarLED led, int index, int turnIndex) =>
        new HarStripLinkTurn(led, LEDIndex: index, TurnIndex: turnIndex);

    public static XYExt Extremes(this IEnumerable<XY> xys) => XYExt.From(xys);
    public static XYExt ExtremesFromContained(this IEnumerable<IPlaceable> xys) => XYExt.From(xys);

    public static XYExt Extremes(this IExtremed extremed) => new XYExt(
        MinX: extremed.MinX,
        MinY: extremed.MinY,
        MaxX: extremed.MaxX,
        MaxY: extremed.MaxY);

    public static HarFram Frame(this XYExt extremed) => new HarFram(
        MinX: extremed.MinX,
        MinY: extremed.MinY,
        MaxX: extremed.MaxX,
        MaxY: extremed.MaxY
        );

    public static HarFram Frame(this IExtremed extremed) => extremed.Extremes().Frame();

    public static bool ContainsCoordinate(this IExtremed ex, XY point) => ex.ContainsCoordinateByX(point) && ex.ContainsCoordinateByY(point);

    public static bool ContainsCoordinateByX(this IExtremed ex, XY point) => point.X >= ex.MinX && point.X <= ex.MaxX;
    public static bool ContainsCoordinateByY(this IExtremed ex, XY point) => point.Y >= ex.MinY && point.Y <= ex.MaxY;



    public static HarStripColLnk ToLink(this HarLEDCol led, int index, HarFram frame) => new HarStripColLnk(led, index, frame);


    extension(IExtremed ext)
    {
        public XY TopLeft => new XY(X: ext.MinX, Y: ext.MinY);
        public XY TopRight => new XY(X: ext.MaxX, Y: ext.MinY);
        public XY BottomLeft => new XY(X: ext.MinX, Y: ext.MaxY);
        public XY BottomRight => new XY(X: ext.MaxX, Y: ext.MaxY);
    }
}
