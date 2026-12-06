using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.PathCommand.Exporter;

public partial record HarbingerSvgPathCommanderState
{

    public PcbStat DrawLine(EmoXY vector) => With(Pcos.DrawLine(CurrentCoordinate, vector));
    public PcbStat DrawLineTo(EmoXY endPoint) => With(Pcos.DrawLineTo(CurrentCoordinate, endPoint));

    /// <summary>
    /// <b>sweepFlag/takeCounterClockWise:</b> <br/>
    /// <i>the sweep flag picks which direction the curve turns from the start point to the end point:</i>
    /// <list type="bullet">
    /// <item><b>sweep-flag = 0:</b> counterclockwise <i>(in standard SVG coordinates where +x is right and +y is down)</i></item>
    /// <item><b>sweep-flag = 1:</b> clockwise</item>
    /// </list>
    /// So says my homie <b>G</b>
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="radiusX"></param>
    /// <param name="radiusY"></param>
    /// <param name="rotation"></param>
    /// <param name="selectLarge"></param>
    /// <param name="takeCounterClockwise"></param>
    /// <returns></returns>

    public PcbStat DrawArc(EmoXY vector, decimal radiusX, decimal radiusY, decimal rotation = 0m, bool selectLarge = true, bool takeCounterClockwise = false) => 
        With(Pcos.DrawArch(CurrentCoordinate, vector, radiusX: radiusX, radiusY: radiusY, rotation: rotation, selectLargeCircle: selectLarge, sweepFlag: takeCounterClockwise));


    /// <summary>
    /// <inheritdoc cref="DrawArc(HarbingerSvgCoordinateEmo, decimal, decimal, decimal, bool, bool)"/>
    /// </summary>
    /// <param name="toPoint"></param>
    /// <param name="radiusX"></param>
    /// <param name="radiusY"></param>
    /// <param name="rotation"></param>
    /// <param name="selectLarge"></param>
    /// <param name="takeCounterClockwise"></param>
    /// <returns></returns>
    public PcbStat DrawArcTo(EmoXY toPoint, decimal radiusX, decimal radiusY, decimal rotation = 0m, bool selectLarge = true, bool takeCounterClockwise = false) =>
        With(Pcos.DrawArchTo(CurrentCoordinate, toPoint, radiusX: radiusX, radiusY: radiusY, rotation: rotation, selectLargeCircle: selectLarge, sweepFlag: takeCounterClockwise));

    /// <summary>
    /// Cubic <b>Bezier</b> curve even!
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="startControlOffset"></param>
    /// <param name="endControlOffset"></param>
    /// <returns></returns>
    public PcbStatCub DrawCubicCurve(EmoXY vector, EmoXY startControlOffset, EmoXY endControlOffset) =>
        WithCubicLast(Pcos.DrawCubicBezierCurve(CurrentCoordinate, vector: vector, startControlPointOffset: startControlOffset, endControlPointOffset: endControlOffset));


    /// <summary>
    /// <inheritdoc cref="DrawCubicCurve(HarbingerSvgCoordinateEmo, HarbingerSvgCoordinateEmo, HarbingerSvgCoordinateEmo)"/>
    /// </summary>
    /// <param name="toPoint"></param>
    /// <param name="startControlPoint"></param>
    /// <param name="endControlPoint"></param>
    /// <returns></returns>
    public PcbStatCub DrawCubicCurveTo(EmoXY toPoint, EmoXY startControlPoint, EmoXY endControlPoint) =>
        WithCubicLast(Pcos.DrawCubicBezierCurveTo(CurrentCoordinate, toPoint: toPoint, startControlPoint: startControlPoint, endControlPoint: endControlPoint));

    /// <summary>
    /// Quadratic <b>Bezier</b> curve even!
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="controlOffset"></param>
    /// <returns></returns>
    public PcbStatQuad DrawQuadraticCurve(EmoXY vector, EmoXY controlOffset) =>
        WithQuadraticLast(Pcos.DrawQuadraticBezierCurve(CurrentCoordinate, vector: vector, controlPointOffset: controlOffset));

    /// <summary>
    /// <inheritdoc cref="DrawQuadraticCurve(HarbingerSvgCoordinateEmo, HarbingerSvgCoordinateEmo)"/>
    /// </summary>
    /// <param name="toPoint"></param>
    /// <param name="controlOffset"></param>
    /// <returns></returns>
    public PcbStatQuad DrawQuadraticCurveTo(EmoXY toPoint, EmoXY controlOffset) =>
        WithQuadraticLast(Pcos.DrawQuadraticBezierCurveTo(CurrentCoordinate, toPoint: toPoint, controlPointOffset: controlOffset));

}

public partial record HarbingerSvgPathCommanderStateLastCubic
{
    public PcbStatCub ContinueCubicCurve(EmoXY vector, EmoXY controlPointOffset) =>
        WithContinued(Pcos.ContinueCubicBezierCurve(CurrentCoordinate, vector: vector, endControlPointOffsetLast: LastCommand.LastControlPoint, endControlPointOffset: controlPointOffset));
    public PcbStatCub ContinueCubicCurveTo(EmoXY toPoint, EmoXY controlPoint) =>
        WithContinued(Pcos.ContinueCubicBezierCurveTo(CurrentCoordinate, toPoint: toPoint, endControlPointLast: LastCommand.LastControlPoint, endControlPoint: controlPoint));

}


public partial record HarbingerSvgPathCommanderStateLastQuadratic
{
    public PcbStatQuad ContinueQuadraticCurve(EmoXY vector, EmoXY controlPointOffset) =>
        WithContinued(Pcos.ContinueQuadraticBezierCurve(CurrentCoordinate, vector: vector, controlPointOffsetLast: LastCommand.LastControlPoint, controlPointOffset: controlPointOffset));
    public PcbStatQuad ContinueQuadraticCurveTo(EmoXY toPoint, EmoXY controlPoint) =>
        WithContinued(Pcos.ContinueQuadraticBezierCurveTo(CurrentCoordinate, toPoint: toPoint, controlPointLast: LastCommand.LastControlPoint, controlPoint: controlPoint));

}


