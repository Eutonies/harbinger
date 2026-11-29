using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Domain.Model;

public record HarbingerLED(XY Coordinate) : IPlaceable
{
    public HarLEDCol With(HarColor color) => new HarbingerColoredLED(Coordinate, color);

    public static HarLEDCol operator +(HarLED led, HarColor color) => led.With(color);

}

public record HarbingerColoredLED(XY Coordinate, HarColor Color) : HarLED(Coordinate)
{

}