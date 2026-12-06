using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.PathCommand.Exporter;

public partial record HarbingerSvgPathCommanderState(Pco FirstCommand, Stack<Pco> PreviousCommands, IReadOnlyCollection<string> CommandStrings, EmoXY CurrentCoordinate)
{
    protected static readonly PcoTyp[] BaseSupportsTypes = [
        PcoTyp.Arch,
        PcoTyp.Close,
        PcoTyp.CubicBezier,
        PcoTyp.LineTo,
        PcoTyp.MoveTo,
        PcoTyp.QuadraticBezier
        ];

    public virtual PcoTyp[] SupportsTypes => BaseSupportsTypes;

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
    public PcbStat DrawCubicCurve(EmoXY vector, EmoXY startControlOffset, EmoXY endControlOffset) =>
        With(Pcos.DrawCubicBezierCurve(CurrentCoordinate, vector: vector, startControlPointOffset: startControlOffset, endControlPointOffset: endControlOffset));


    /// <summary>
    /// <inheritdoc cref="DrawCubicCurve(HarbingerSvgCoordinateEmo, HarbingerSvgCoordinateEmo, HarbingerSvgCoordinateEmo)"/>
    /// </summary>
    /// <param name="toPoint"></param>
    /// <param name="startControlPoint"></param>
    /// <param name="endControlPoint"></param>
    /// <returns></returns>
    public PcbStat DrawCubicCurveTo(EmoXY toPoint, EmoXY startControlPoint, EmoXY endControlPoint) =>
        With(Pcos.DrawCubicBezierCurveTo(CurrentCoordinate, toPoint: toPoint, startControlPoint: startControlPoint, endControlPoint: endControlPoint));

    /// <summary>
    /// Quadratic <b>Bezier</b> curve even!
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="controlOffset"></param>
    /// <returns></returns>
    public PcbStat DrawQuadraticCurve(EmoXY vector, EmoXY controlOffset) =>
        With(Pcos.DrawQuadraticBezierCurve(CurrentCoordinate, vector: vector, controlPointOffset: controlOffset));


    public PcbStat With(Pco command) => Continue(command).OrElse(() => command switch
    {
        PcoBezCub cub => WithCubicLast(cub),
        PcoBezQuad quad => WithQuadraticLast(quad),
        _ => WithOther(command)
    });


    private PcbStatCub WithCubicLast(PcoBezCub cubicCommand) => new PcbStatCub(
        FirstCommand: FirstCommand,
        PreviousCommands: AddPrevious(cubicCommand),
        LastCommand: cubicCommand,
        CommandStrings: AddCommandString(cubicCommand),
        CurrentCoordinate: cubicCommand.CoordinateAfter
        );

    private PcbStatQuad WithQuadraticLast(PcoBezQuad quadraticCommand) => new PcbStatQuad(
        FirstCommand: FirstCommand,
        PreviousCommands: AddPrevious(quadraticCommand),
        LastCommand: quadraticCommand,
        CommandStrings: AddCommandString(quadraticCommand),
        CurrentCoordinate: quadraticCommand.CoordinateAfter
        );

    private PcbStat WithOther(Pco command) => new PcbStat(
        FirstCommand: FirstCommand,
        PreviousCommands: AddPrevious(command),
        CommandStrings: AddCommandString(command),
        CurrentCoordinate: command.CoordinateAfter
        );


    public Option<PcbStat> Continue(Pco command) => command switch
    {
        PcoBezCubCont cont => Continue(cont).As<PcbStat>(),
        PcoBezQuadCont cont => Continue(cont).As<PcbStat>(),
        _ => Option.None<PcbStat>()
    };

    public string BuildCommandString(string margin)
    {
        var closed = ClosedOrClose();
        var sb = new StringBuilder();
        sb.Append("\n");
        var allCommands = PreviousCommands
            .Reverse()
            .ToReadOnly();
        foreach (var com in allCommands)
            sb.Append($"{margin}{com.AsCommandString}\n");
        return sb.ToString();
    }

    public PcbStat Close() => With(new PcoClose(CurrentCoordinate, FirstCommand));

    protected PcbStat ClosedOrClose() => PreviousCommands.TryPeek(out var comm) && comm is PcoClose cl ? 
        this : 
        Close();


    protected virtual Option<PcbStatCub> Continue(PcoBezCubCont cub) => Option.None<PcbStatCub>();
    protected virtual Option<PcbStatQuad> Continue(PcoBezQuadCont cub) => Option.None<PcbStatQuad>();

    protected IReadOnlyCollection<string> AddCommandString(Pco command) => CommandStrings.Prepend(command.AsCommandString).ToArray();

    protected Stack<Pco> AddPrevious(Pco command)
    {
        PreviousCommands.Push(command);
        return PreviousCommands;
    }

}

public partial record HarbingerSvgPathCommanderStateLastCubic(Pco FirstCommand, Stack<Pco> PreviousCommands, PcoBezCub LastCommand, IReadOnlyCollection<string> CommandStrings, EmoXY CurrentCoordinate) : PcbStat(FirstCommand, PreviousCommands, CommandStrings, CurrentCoordinate)
{
    private static readonly PcoTyp[] _supportsTypes = BaseSupportsTypes.Append(PcoTyp.CubicBezierContinued).ToArray();

    public override PcoTyp[] SupportsTypes => _supportsTypes;

    protected override Option<PcbStatCub> Continue(PcoBezCubCont cub) => Option.Some(
        new PcbStatCub(
            FirstCommand: FirstCommand,
            LastCommand: LastCommand,
            CommandStrings: AddCommandString(cub),
            PreviousCommands: AddPrevious(cub),
            CurrentCoordinate: cub.CoordinateAfter
            ));


}


public partial record HarbingerSvgPathCommanderStateLastQuadratic(Pco FirstCommand, Stack<Pco> PreviousCommands, PcoBezQuad LastCommand, IReadOnlyCollection<string> CommandStrings, EmoXY CurrentCoordinate) : PcbStat(FirstCommand, PreviousCommands, CommandStrings, CurrentCoordinate)
{
    public override PcoTyp[] SupportsTypes => _supportsTypes;
    private static readonly PcoTyp[] _supportsTypes = BaseSupportsTypes.Append(PcoTyp.QuadraticBezierContinued).ToArray();
    protected override Option<PcbStatQuad> Continue(PcoBezQuadCont cub) => Option.Some(
        new PcbStatQuad(
            FirstCommand: FirstCommand,
            LastCommand: LastCommand,
            CommandStrings: AddCommandString(cub),
            PreviousCommands: AddPrevious(cub),
            CurrentCoordinate: cub.CoordinateAfter
           )
        );

}


public static partial class HarbingerSvgPathCommanderStates
{
    public static PcbStat StartWith(PcoMove command) => new PcbStat(FirstCommand: command, PreviousCommands: new Stack<IHarbingerSvgPco>(), CommandStrings: new List<string>(), CurrentCoordinate: command.CoordinateAfter); 

}
