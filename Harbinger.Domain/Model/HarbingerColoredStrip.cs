using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Domain.Model;

public record HarbingerColoredStrip(IReadOnlyCollection<HarStripColLnk> LEDs) : IEnumerable<HarStripColLnk>, IExtremed
{

    private XYExt? _extremes;

    public int MinX => Ext.MinX;

    public int MinY => Ext.MinY;

    public int MaxX => MaxX;

    public int MaxY => MaxY;

    private XYExt Ext => _extremes ??= this.Extremes();


    public IEnumerator<HarStripColLnk> GetEnumerator() => LEDs.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }


}

public record HarbingerColoredStripLink(HarLEDCol LED, int Index) : IPlaceable
{
    public XY Coordinate => LED.Coordinate;
}