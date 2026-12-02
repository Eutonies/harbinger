using System.Text;

using Harbinger.Domain.Model;

namespace Harbinger.UI.Util;

public static class SVGExtensions
{


    public static string ToCoordinateString(this XY xy) => $"{xy.X} {xy.Y}";

    public static string ToCoordinateString(this IPlaceable pl) => pl.Coordinate.ToCoordinateString();


    public static string ToLineCommand(this XY xy) => $"L {xy.ToCoordinateString()}";
    public static string ToLineCommand(this IPlaceable pl) => pl.Coordinate.ToLineCommand();

    public static string ToMoveCommand(this XY xy) => $"M {xy.ToCoordinateString()}";
    public static string ToMoveCommand(this IPlaceable pl) => pl.Coordinate.ToMoveCommand();


    public static string ToCircle(this XY xy, HarColor col, int radius) => 
        $"<circle cx={xy.X} cy={xy.Y} r={radius} fill=\"rgba({col.Red},{col.Green},{col.Blue},{col.Alpha})\"/>";
    public static string ToCircle(this IPlaceable pl, HarColor col, int radius) => 
        pl.Coordinate.ToCircle(col, radius: radius);

    public static string ToRGBString(this HarColor col) => $"rgba({col.Red},{col.Green},{col.Blue},{col.Alpha})";


}
