using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.PathCommand.Exporter;

public record HarbingerSvgPathCommanderState(Pco FirstCommand, Stack<Pco> PreviousCommands, IReadOnlyCollection<string> CommandStrings)
{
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
        CommandStrings: AddCommandString(cubicCommand)
        );

    private PcbStatQuad WithQuadraticLast(PcoBezQuad quadraticCommand) => new PcbStatQuad(
        FirstCommand: FirstCommand,
        PreviousCommands: AddPrevious(quadraticCommand),
        LastCommand: quadraticCommand,
        CommandStrings: AddCommandString(quadraticCommand)
        );

    private PcbStat WithOther(Pco command) => new PcbStat(
        FirstCommand: FirstCommand,
        PreviousCommands: AddPrevious(command),
        CommandStrings: AddCommandString(command)
        );


    public Option<PcbStat> Continue(Pco command) => command switch
    {
        PcoBezCubCont cont => Continue(cont).As<PcbStat>(),
        PcoBezQuadCont cont => Continue(cont).As<PcbStat>(),
        _ => Option.None<PcbStat>()
    };

    protected virtual Option<PcbStatCub> Continue(PcoBezCubCont cub) => Option.None<PcbStatCub>();
    protected virtual Option<PcbStatQuad> Continue(PcoBezQuadCont cub) => Option.None<PcbStatQuad>();

    protected IReadOnlyCollection<string> AddCommandString(Pco command) => CommandStrings.Prepend(command.AsCommandString).ToArray();

    protected Stack<Pco> AddPrevious(Pco command)
    {
        PreviousCommands.Push(command);
        return PreviousCommands;
    }

}

public record HarbingerSvgPathCommanderStateLastCubic(Pco FirstCommand, Stack<Pco> PreviousCommands, PcoBezCub LastCommand, IReadOnlyCollection<string> CommandStrings) : PcbStat(FirstCommand, PreviousCommands, CommandStrings)
{
    protected override Option<PcbStatCub> Continue(PcoBezCubCont cub) => Option.Some(
        new PcbStatCub(
            FirstCommand: FirstCommand,
            LastCommand: LastCommand,
            CommandStrings: AddCommandString(cub),
            PreviousCommands: AddPrevious(cub)
            ));


}


public record HarbingerSvgPathCommanderStateLastQuadratic(Pco FirstCommand, Stack<Pco> PreviousCommands, PcoBezQuad LastCommand, IReadOnlyCollection<string> CommandStrings) : PcbStat(FirstCommand, PreviousCommands, CommandStrings)
{
    protected override Option<PcbStatQuad> Continue(PcoBezQuadCont cub) => Option.Some(
        new PcbStatQuad(
            FirstCommand: FirstCommand,
            LastCommand: LastCommand,
            CommandStrings: AddCommandString(cub),
            PreviousCommands: AddPrevious(cub)
            )
        );

}


public static class HarbingerSvgPathCommanderStates
{


}
