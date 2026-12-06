using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand;

public enum HarbingerSvgTypePco
{
    MoveTo = 10,
    LineTo = 20,
    CubicBezier = 30,
    CubicBezierContinued = 35,
    QuadraticBezier = 40,
    QuadraticBezierContinued = 45,
    Arch = 50,
    Close = 60

}

public static class HarbingerSvgTypePcoExtensions
{
    public static HarbingerSvgTypePco PcoTypeOf(this Pco command) => command switch
    {
        PcoArc _ => PcoTyp.Arch,
        PcoBezCubCont _ => PcoTyp.CubicBezierContinued,
        PcoBezCub _ => PcoTyp.CubicBezier,
        HarbingerSvgContinuedQuadraticBezierPco _ => PcoTyp.QuadraticBezierContinued,
        PcoBezQuad _ => PcoTyp.QuadraticBezier,
        PcoLine _ => PcoTyp.LineTo,
        PcoMove _ => PcoTyp.MoveTo,
        PcoClose _ => PcoTyp.Close,
        _ => throw new ArgumentException($"Da hail is this???! {command.GetType().Name}")
    };
}