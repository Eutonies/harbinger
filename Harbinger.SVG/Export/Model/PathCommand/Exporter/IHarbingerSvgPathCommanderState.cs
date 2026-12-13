using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand.Exporter;

public interface IHarbingerSvgPathCommanderState
{
    public IReadOnlyCollection<string> CommandStrings { get; }
    public EmoXY CurrentCoordinate { get; }
    public PcoTyp[] SupportsTypes { get; }
    public IPcbStatEnd Close();
    public IPcbStatEnd Finish();
}

public interface IHarbingerSvgPathCommanderStateEnd : IHarbingerSvgPathCommanderState
{
    string CompleteCommandString(string margin);
    void WriteCompleteCommandString(MargSB marginStringBuilder);
}

public interface IHarbingerSvgPathCommanderActiveState : IHarbingerSvgPathCommanderState
{
    PcbStat DrawLine(EmoXY vector);
    PcbStat DrawLineTo(EmoXY endPoint);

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

    PcbStat DrawArc(EmoXY vector, decimal radiusX, decimal radiusY, decimal rotation = 0m, bool selectLarge = true, bool takeCounterClockwise = false);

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
    PcbStat DrawArcTo(EmoXY toPoint, decimal radiusX, decimal radiusY, decimal rotation = 0m, bool selectLarge = true, bool takeCounterClockwise = false);

    /// <summary>
    /// Cubic <b>Bezier</b> curve even!
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="startControlOffset"></param>
    /// <param name="endControlOffset"></param>
    /// <returns></returns>
    PcbStatCub DrawCubicCurve(EmoXY vector, EmoXY startControlOffset, EmoXY endControlOffset);


    /// <summary>
    /// <inheritdoc cref="DrawCubicCurve(HarbingerSvgCoordinateEmo, HarbingerSvgCoordinateEmo, HarbingerSvgCoordinateEmo)"/>
    /// </summary>
    /// <param name="toPoint"></param>
    /// <param name="startControlPoint"></param>
    /// <param name="endControlPoint"></param>
    /// <returns></returns>
    PcbStatCub DrawCubicCurveTo(EmoXY toPoint, EmoXY startControlPoint, EmoXY endControlPoint);

    /// <summary>
    /// Quadratic <b>Bezier</b> curve even!
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="controlOffset"></param>
    /// <returns></returns>
    PcbStatQuad DrawQuadraticCurve(EmoXY vector, EmoXY controlOffset);

    /// <summary>
    /// <inheritdoc cref="DrawQuadraticCurve(HarbingerSvgCoordinateEmo, HarbingerSvgCoordinateEmo)"/>
    /// </summary>
    /// <param name="toPoint"></param>
    /// <param name="controlOffset"></param>
    /// <returns></returns>
    PcbStatQuad DrawQuadraticCurveTo(EmoXY toPoint, EmoXY controlOffset);

}


public interface IHarbingerSvgPathCommanderCubicContinuingState : IHarbingerSvgPathCommanderActiveState
{
    PcbStatCub ContinueCubicCurve(EmoXY vector, EmoXY controlPointOffset);
    PcbStatCub ContinueCubicCurveTo(EmoXY toPoint, EmoXY controlPoint);
}

public interface IHarbingerSvgPathCommanderQuadraticContinuingState : IHarbingerSvgPathCommanderActiveState
{
    PcbStatQuad ContinueQuadraticCurve(EmoXY vector, EmoXY controlPointOffset);
    PcbStatQuad ContinueQuadraticCurveTo(EmoXY toPoint, EmoXY controlPoint);
}
