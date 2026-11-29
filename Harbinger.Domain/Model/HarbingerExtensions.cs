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

}
