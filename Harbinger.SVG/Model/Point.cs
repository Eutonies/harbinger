using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Model;

namespace Harbinger.SVG.Model;

public abstract record Point<TNum>(TNum X, TNum Y) : ICoordinate2d<TNum> where TNum : INumber<TNum>
{

}

public record DecimalPoint(decimal X, decimal Y) : Point<decimal>(X,Y)
{

}

public record IntegerPoint(int X, int Y) : Point<int>(X, Y)
{
    public IntegerPoint(HarbingerCoordinate xy) : this(xy.X, xy.Y) { }

    public static implicit operator IntegerPoint(HarbingerCoordinate xy) => new IntegerPoint(xy);
    public static implicit operator HarbingerCoordinate(IntegerPoint xy) => new HarbingerCoordinate(xy.X, xy.Y);


}
