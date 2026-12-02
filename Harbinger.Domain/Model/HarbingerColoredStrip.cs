using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Domain.Model;

public record HarbingerColoredStrip(IReadOnlyCollection<HarStripColLnk> LEDs) : IEnumerable<HarStripColLnk>, IExtremed
{

    private XYExt? _extremes;
    private XYExt Ext => _extremes ??= this.ExtremesFromContained();

    public int MinX => Ext.MinX;

    public int MinY => Ext.MinY;

    public int MaxX => Ext.MaxX;

    public int MaxY => Ext.MaxY;



    public IEnumerator<HarStripColLnk> GetEnumerator() => LEDs.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }


}

public record HarbingerColoredStripLink(HarLEDCol LED, int Index, HarFram Frame, int ColumnIndex, bool IsTurn) : IPlaceable
{
    public XY Coordinate => LED.Coordinate;
}