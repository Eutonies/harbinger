using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.Domain.Model;

public record HarbingerImage(uint WidthInPixels, uint HeightInPixels, IReadOnlyCollection<HarImPix> Pixels) : 
    IEnumerable<HarImPix>, IExtremed
{

    public IEnumerator<HarImPix> GetEnumerator() => Pixels.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public static HarIm operator *(HarIm im, decimal fact)
    {
        var (newWidth, newHeight) = (im.WidthInPixels, im.HeightInPixels)
            .Map(_ => _.MultiplyAndConvert(fact));
        var newPixels = im.Pixels
            .Select(pix => new HarImPix(Coordinate: pix.Coordinate * fact, Color: pix.Color))
            .ToReadOnly();
        var returnee = new HarIm(WidthInPixels: newWidth, HeightInPixels: newHeight, Pixels: newPixels);
        return returnee;
    }
    public static HarIm operator +(HarIm im, XY vector) => im.ShiftBy(vector);

    public HarIm ShiftBy(XY vector)
    {
        var newPixels = Pixels
            .Select(_ => _ + vector)
            .ToReadOnly();
        var returnee = new HarIm(WidthInPixels: WidthInPixels, HeightInPixels: HeightInPixels, Pixels: newPixels);
        return returnee;
    }

    private XYExt? _ext;
    private XYExt Extrems => _ext ??= this.ExtremesFromContained();
    public int MinX => Extrems.MinX;

    public int MinY => Extrems.MinY;

    public int MaxX => Extrems.MaxX;

    public int MaxY => Extrems.MaxY;

}

public record HarbingerImagePixel(XY Coordinate, HarbingerColor Color) : IPlaceable
{
    public static HarImPix operator +(HarImPix pix, XY vector) => new HarImPix(
        Coordinate: pix.Coordinate + vector,
        Color: pix.Color
        );
}

