using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.Domain.Model;

public record HarbingerStrip(HarFram Frame, IReadOnlyCollection<HarbingerStripLink> Links) : IEnumerable<HarStripLink>, IExtremed
{
    public int MinX => Frame.MinX;

    public int MinY => Frame.MinY;

    public int MaxX => Frame.MaxX;

    public int MaxY => Frame.MaxY;

    public static HarStripLinkTurn Turn(int index, XY xy, int turnIndex) => new HarStripLinkTurn(
        LED: new HarbingerLED(xy),
        LEDIndex: index,
        TurnIndex: turnIndex
        );
    public static HarStripLinkCol Col(int index, XY xy, int columnIndex) => new HarStripLinkCol(
        LED: new HarbingerLED(xy),
        LEDIndex: index,
        ColumnIndex: columnIndex
        );

    public IEnumerator<HarStripLink> GetEnumerator() => Links.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public HarbingerStrip ScaledTo(HarFram newFrame)
    {
        var mapping = newFrame / Frame;
        var mappedLinks = Links
          .Select(_ => mapping[_])
          .ToArray();
        var returnee = new HarStrip(
            Frame: HarFram.Framing(mappedLinks.Select(_ => _.LED), marginX: 10, marginY: 10), 
            Links: mappedLinks);
        return returnee;
    }

    public HarStrip ShiftBy(XY vector)
    {
        var newFrame = Frame + vector;
        var newLinks = Links
            .Select(_ => _ + vector)
            .ToReadOnly();
        var returnee = new HarStrip(newFrame, newLinks);
        return returnee;
    }



}




public closed record HarbingerStripLink(HarbingerLED LED, int LEDIndex, int ColumnIndex) : IPlaceable
{
    public XY Coordinate => LED.Coordinate;

    public static HarStripLink operator +(HarStripLink lnk, XY deltaVector) => (lnk.Coordinate + deltaVector)
        .ToLED()
        .Pipe(led => lnk.With(led));

    public static HarStripLink operator *(HarStripLink lnk, decimal adjFactor) => (lnk.Coordinate * adjFactor)
        .ToLED()
        .Pipe(lnk.With);


    public HarStripLink With(HarLED led) => this switch
    {
        HarStripLinkCol col => new HarStripLinkCol(LED: led, LEDIndex: col.LEDIndex, ColumnIndex: col.ColumnIndex),
        HarStripLinkTurn turn => new HarStripLinkTurn(LED: led, LEDIndex: turn.LEDIndex, TurnIndex: turn.TurnIndex)
    };


}

public record HarbingerStripVerticalLink(HarbingerLED LED, int LEDIndex, int ColumnIndex) : HarbingerStripLink(LED, LEDIndex: LEDIndex, ColumnIndex: ColumnIndex);

public record HarbingerStripTurnLink(HarbingerLED LED, int LEDIndex, int TurnIndex) : HarbingerStripLink(LED, LEDIndex, ColumnIndex: TurnIndex)
{
}

