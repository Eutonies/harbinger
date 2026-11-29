using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.Domain.Model;

public record HarbingerCoordinateExtremes(int MinX, int MinY, int MaxX, int MaxY) : IExtremed
{
    public static XYExt From(IEnumerable<XY> xys)
    {
        if (!xys.Any())
            throw new ArgumentException("Will not calculate extremes on empty collection!");
        var (minX, minY, maxX, maxY) = Tuples.InitTuple4(() => 0);
        foreach (var xy in xys)
        {
            var (x, y) = xy;
            if (x < minX)
                minX = x;
            else if (x > maxX)
                maxX = x;
            if (y < minY)
                minY = y;
            else if (y > maxY)
                maxY = y;
        }
        var returnee = new XYExt(MinX: minX, MinY: minY, MaxX: maxX, MaxY: maxY);
        return returnee;
    }
    public static XYExt From(IEnumerable<IPlaceable> xys) => From(xys.Select(_ => _.Coordinate));
        

}