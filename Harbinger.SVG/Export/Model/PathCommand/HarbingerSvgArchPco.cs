using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Exporter;

namespace Harbinger.SVG.Export.Model.PathCommand;

public abstract record HarbingerSvgArchPco(
    EmoXY CoordinateBefore,
    bool IsRelative,
    EmoXY CoordinateTo,
    decimal RadiusX,
    decimal RadiusY,
    decimal Rotation,
    bool SelectLargeCircle,
    bool SweepFlag) : PcoBase(CoordinateBefore, Symbol: "A", IsRelative: IsRelative)
{
    protected override EmoXY CalculateAfter() => CoordinateTo;

    protected override string CalculateCommandString() => $"{ShapeCommandSymbol} {RadiusX.PcoFormat()} {RadiusY.PcoFormat()} {Rotation.PcoFormat()} {(1.CipeVal(_ => SelectLargeCircle) ?? 0)} {(1.CipeVal(_ => SweepFlag) ?? 0)} {CoordinateTo.X.PcoFormat()} {CoordinateTo.Y.PcoFormat()}";

    protected override EmoXY[] CommandCoordinates => [CoordinateTo];
}

public record HarbingerSvgArchAbsPco(
    EmoXY CoordinateBefore,
    EmoXY CoordinateTo,
    decimal RadiusX,
    decimal RadiusY,
    decimal Rotation,
    bool SelectLargeCircle,
    bool SweepFlag) : PcoArc(
        CoordinateBefore: CoordinateBefore,
        IsRelative: false,
        CoordinateTo: CoordinateTo,
        RadiusX: RadiusX,
        RadiusY: RadiusY,
        Rotation: Rotation,
        SelectLargeCircle: SelectLargeCircle,
        SweepFlag: SweepFlag
        ) { }


public record HarbingerSvgArchRelPco(
    EmoXY CoordinateBefore,
    EmoXY CoordinateTo,
    decimal RadiusX,
    decimal RadiusY,
    decimal Rotation,
    bool SelectLargeCircle,
    bool SweepFlag) : PcoArc(
        CoordinateBefore: CoordinateBefore,
        IsRelative: true,
        CoordinateTo: CoordinateTo,
        RadiusX: RadiusX,
        RadiusY: RadiusY,
        Rotation: Rotation,
        SelectLargeCircle: SelectLargeCircle,
        SweepFlag: SweepFlag
        )
{

}
