using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand;

public static class HarbingerSvgPcos
{
    public static PcoLine DrawLine(this EmoXY fromPoint, EmoXY vector) => new PcoLineRel(fromPoint, vector);
    public static PcoLine DrawLineTo(this EmoXY fromPoint, EmoXY toPoint) => new PcoLineAbs(fromPoint, toPoint);

    public static PcoArc DrawArch(this EmoXY fromPoint, EmoXY vector, decimal radiusX, decimal radiusY, decimal rotation, bool selectLargeCircle, bool sweepFlag) => 
        new PcoArcRel(
            CoordinateBefore: fromPoint,
            CoordinateTo: vector,
            RadiusX: radiusX,
            RadiusY: radiusY,
            Rotation: rotation,
            SelectLargeCircle: selectLargeCircle,
            SweepFlag: sweepFlag);
    public static PcoArc DrawArchTo(this EmoXY fromPoint, EmoXY toPoint, decimal radiusX, decimal radiusY, decimal rotation, bool selectLargeCircle, bool sweepFlag) =>
        new PcoArcAbs(
            CoordinateBefore: fromPoint,
            CoordinateTo: toPoint,
            RadiusX: radiusX,
            RadiusY: radiusY,
            Rotation: rotation,
            SelectLargeCircle: selectLargeCircle,
            SweepFlag: sweepFlag);

    public static PcoBezCub DrawCubicBezierCurve(this EmoXY fromPoint, EmoXY vector, EmoXY startControlPointOffset, EmoXY endControlPointOffset) =>
        new PcoBezCubRel(
            CoordinateBefore: fromPoint,
            StartControlPoint: startControlPointOffset,
            EndControlPoint: endControlPointOffset,
            MoveTo: vector
            );
    public static PcoBezCub DrawCubicBezierCurveTo(this EmoXY fromPoint, EmoXY toPoint, EmoXY startControlPoint, EmoXY endControlPoint) =>
        new PcoBezCubAbs(
            CoordinateBefore: fromPoint,
            StartControlPoint: startControlPoint,
            EndControlPoint: endControlPoint,
            MoveTo: toPoint
            );
    public static PcoBezCubCont ContinueCubicBezierCurve(this EmoXY fromPoint, EmoXY vector, EmoXY endControlPointOffsetLast, EmoXY endControlPointOffset) =>
        new PcoBezCubContRel(
            CoordinateBefore: fromPoint,
            EndControlPointLast: endControlPointOffsetLast,
            EndControlPoint: endControlPointOffset,
            MoveTo: vector
            );

    public static PcoBezCubCont ContinueCubicBezierCurveTo(this EmoXY fromPoint, EmoXY toPoint, EmoXY endControlPointLast, EmoXY endControlPoint) =>
        new PcoBezCubContAbs(
            CoordinateBefore: fromPoint,
            EndControlPointLast: endControlPointLast,
            EndControlPoint: endControlPoint,
            MoveTo: toPoint
            );



    public static PcoBezQuad DrawQuadraticBezierCurve(this EmoXY fromPoint, EmoXY vector, EmoXY controlPointOffset) =>
        new HarbingerSvgQuadraticBezierRelPco(
            CoordinateBefore: fromPoint,
            ControlPoint: controlPointOffset,
            MoveTo: vector
            );

    public static PcoBezQuad DrawQuadraticBezierCurveTo(this EmoXY fromPoint, EmoXY toPoint, EmoXY controlPointOffset) =>
        new HarbingerSvgQuadraticBezierAbsPco(
            CoordinateBefore: fromPoint,
            ControlPoint: controlPointOffset,
            MoveTo: toPoint
            );

    public static HarbingerSvgContinuedQuadraticBezierPco ContinueQuadraticBezierCurve(this EmoXY fromPoint, EmoXY vector, EmoXY controlPointOffsetLast, EmoXY controlPointOffset) =>
        new HarbingerSvgContinuedQuadraticBezierRelPco(
            CoordinateBefore: fromPoint,
            ControlPointLast: controlPointOffsetLast,
            ControlPoint: controlPointOffset,
            MoveTo: vector
            );

    public static HarbingerSvgContinuedQuadraticBezierPco ContinueQuadraticBezierCurveTo(this EmoXY fromPoint, EmoXY toPoint, EmoXY controlPointLast, EmoXY controlPoint) =>
        new HarbingerSvgContinuedQuadraticBezierAbsPco(
            CoordinateBefore: fromPoint,
            ControlPointLast: controlPointLast,
            ControlPoint: controlPoint,
            MoveTo: toPoint
            );
}
