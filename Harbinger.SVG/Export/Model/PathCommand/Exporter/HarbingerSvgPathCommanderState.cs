using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.PathCommand.Exporter;


public record HarbingerSvgPathCommanderEndState(IReadOnlyCollection<string> CommandStrings, EmoXY CurrentCoordinate) : IPcbStatEnd
{
    public PcoTyp[] SupportsTypes => [];

    public IPcbStatEnd Close() => this;

    public string CompleteCommandString(string margin) => CommandStrings
        .Select(_ => $"{margin}{_}")
        .MakeString("\n");

    public IPcbStatEnd Finish() => this;

    public void WriteCompleteCommandString(MargSB marginStringBuilder)
    {
        foreach (var str in CommandStrings)
            marginStringBuilder.AppendLine(str);
    }

   

}

public partial record HarbingerSvgPathCommanderState(Pco FirstCommand, Stack<Pco> PreviousCommands, IReadOnlyCollection<string> CommandStrings, EmoXY CurrentCoordinate) : IPcbStatAct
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



    public PcbStat With(Pco command) => command switch
    {
        PcoBezCub cub => WithCubicLast(cub),
        PcoBezQuad quad => WithQuadraticLast(quad),
        _ => WithOther(command)
    };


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



    public IPcbStatEnd Close()
    {
        if (PreviousCommands.TryPeek(out var comm) && comm is PcoClose cl)
            return new PcbStatEnd(CommandStrings, CurrentCoordinate);
        var closeCommand = new PcoClose(CoordinateBefore: CurrentCoordinate, FirstCommand: FirstCommand);
        var returnee = new PcbStatEnd(CommandStrings: AddCommandString(closeCommand), CurrentCoordinate: closeCommand.CoordinateAfter);
        return returnee;
    }

    public IPcbStatEnd Finish() => new PcbStatEnd(CommandStrings: CommandStrings, CurrentCoordinate: CurrentCoordinate);


    protected IReadOnlyCollection<string> AddCommandString(Pco command) => 
        CommandStrings.Prepend(command.AsCommandString).ToArray();

    protected Stack<Pco> AddPrevious(Pco command)
    {
        var returnee = PreviousCommands.CopyStack();
        returnee.Push(command);
        return returnee;
    }

}


public partial record HarbingerSvgPathCommanderStateLastCubic(Pco FirstCommand, Stack<Pco> PreviousCommands, PcoBezCubLike LastCommand, IReadOnlyCollection<string> CommandStrings, EmoXY CurrentCoordinate) : 
    PcbStat(FirstCommand, PreviousCommands, CommandStrings, CurrentCoordinate), IPcbStatCub
{
    private static readonly PcoTyp[] _supportsTypes = BaseSupportsTypes.Append(PcoTyp.CubicBezierContinued).ToArray();

    public override PcoTyp[] SupportsTypes => _supportsTypes;

    protected PcbStatCub WithContinued(PcoBezCubCont cub) => 
        new PcbStatCub(
            FirstCommand: FirstCommand,
            LastCommand: cub,
            CommandStrings: AddCommandString(cub),
            PreviousCommands: AddPrevious(cub),
            CurrentCoordinate: cub.CoordinateAfter
            );


}


public partial record HarbingerSvgPathCommanderStateLastQuadratic(Pco FirstCommand, Stack<Pco> PreviousCommands, PcoBezQuadLike LastCommand, IReadOnlyCollection<string> CommandStrings, EmoXY CurrentCoordinate) : 
    PcbStat(FirstCommand, PreviousCommands, CommandStrings, CurrentCoordinate), IPcbStatQuad
{
    public override PcoTyp[] SupportsTypes => _supportsTypes;
    private static readonly PcoTyp[] _supportsTypes = BaseSupportsTypes.Append(PcoTyp.QuadraticBezierContinued).ToArray();

    protected PcbStatQuad WithContinued(PcoBezQuadCont quad) =>
        new PcbStatQuad(
            FirstCommand: FirstCommand,
            LastCommand: quad,
            CommandStrings: AddCommandString(quad),
            PreviousCommands: AddPrevious(quad),
            CurrentCoordinate: quad.CoordinateAfter
            );


}


public static partial class HarbingerSvgPathCommanderStates
{
    public static PcbStat StartAt(EmoXY xy) =>
        StartWith(new PcoMoveAbs(MoveTo: xy));
    public static PcbStat StartWith(PcoMove command) => 
        new PcbStat(FirstCommand: command, PreviousCommands: new Stack<IHarbingerSvgPco>(), CommandStrings: new List<string>(), CurrentCoordinate: command.CoordinateAfter); 

}
