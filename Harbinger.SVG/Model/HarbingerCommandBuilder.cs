using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.SVG.Model.Commands;

namespace Harbinger.SVG.Model;



public abstract record HarbingerCommandBuilder<TNum>(IEnumerable<PathCommand> Commands) where TNum : INumber<TNum>
{
    /*public Point<TNum>? LastEndOpt => Commands.ToReverse().FirstOrDefault()?.EndsIn;
    public Point<TNum> LastEnd => LastEndOpt!.Value;
    private static MegaCorpSvgDrawCommand M(Point<TNum> coord, Point<TNum>? start) => new MegaCorpSvgMoveCommand(coord, StartsIn: start);
    private static MegaCorpSvgDrawCommand L(Point<TNum> coord, Point<TNum>? start) => new MegaCorpSvgDrawLineCommand(coord, StartsIn: start);
    private static MegaCorpSvgDrawCommand LRel(Point<TNum> coord, Point<TNum> start) => new MegaCorpSvgDrawLineRelativeCommand(coord, StartsAt: start);
    private static MegaCorpSvgDrawCommand C(Point<TNum> to, Point<TNum> ctrlStart, Point<TNum> ctrlEnd, Point<TNum>? start) =>
        new MegaCorpSvgCubicBezierCommand(End: to, StartCtrl: ctrlStart, EndCtrl: ctrlEnd, StartsIn: start);

    private static MegaCorpSvgDrawCommand CRel(Point<TNum> to, Point<TNum> ctrlStart, Point<TNum> ctrlEnd, Point<TNum> start) =>
        new MegaCorpSvgCubicBezierRelativeCommand(End: to, StartCtrl: ctrlStart, EndCtrl: ctrlEnd, StartsAt: start);
    private static MegaCorpSvgDrawCommand Q(Point<TNum> to, Point<TNum> ctrl, Point<TNum>? start) =>
        QSpec(to, ctrl, start);
    private static MegaCorpSvgDrawCommand QRel(Point<TNum> to, Point<TNum> ctrl, Point<TNum> start) =>
        QRelSpec(to, ctrl, start);
    private static MegaCorpSvgQuadraticBezierCommand QSpec(Point<TNum> to, Point<TNum> ctrl, Point<TNum>? start) =>
        new MegaCorpSvgQuadraticBezierCommand(End: to, Ctrl: ctrl, StartsIn: start);
    private static MegaCorpSvgQuadraticBezierRelativeCommand QRelSpec(Point<TNum> to, Point<TNum> ctrl, Point<TNum> start) =>
        new MegaCorpSvgQuadraticBezierRelativeCommand(End: to, Ctrl: ctrl, StartsAt: start);

    public static HarbingerCommandBuilder StartFrom(Point<TNum> start) => new HarbingerCommandBuilderImpl([M(start, null)]);

    public HarbingerCommandBuilder DrawLine(Point<TNum> to) => With(L(to, LastEndOpt));
    public HarbingerCommandBuilder DrawLineRelative(Point<TNum> to) => With(LRel(to, LastEnd));
    public HarbingerCommandBuilder DrawCubicBezier(Point<TNum> to, Point<TNum> ctrlStart, Point<TNum> ctrlEnd) =>
        With(C(to, ctrlStart, ctrlEnd, LastEndOpt));
    public HarbingerCommandBuilder DrawCubicBezierRelative(Point<TNum> to, Point<TNum> ctrlStart, Point<TNum> ctrlEnd) =>
        With(CRel(to, ctrlStart, ctrlEnd, LastEnd));

    public HarbingerCommandBuilder DrawQuadraticBezier(Point<TNum> to, Point<TNum> ctrl) =>
        With(Q(to, ctrl, LastEndOpt));
    public HarbingerCommandBuilder DrawQuadraticBezierRelative(Point<TNum> to, Point<TNum> ctrl) =>
    With(QRel(to, ctrl, LastEnd));

    public HarbingerCommandBuilder DrawSmoothRelative(Point<TNum> to, decimal ctrlPointMultiplier = 0.75m, bool? clockwise = null)
    {
        var last = LastEnd;
        var end = last + to;
        return DrawSmooth(end, ctrlPointMultiplier, clockwise);
    }

    public HarbingerCommandBuilder DrawSmooth(Point<TNum> to, decimal ctrlPointMultiplier = 0.75m, bool? clockwise = null)
    {
        var lastCommand = Commands.Last();
        var controlClockwise = true;
        if (clockwise != null)
            controlClockwise = clockwise!.Value;
        else
        {
            var lastDrawDirectionVector = lastCommand.DrawDirectionVector;
            if (lastDrawDirectionVector != null)
            {
                var thisDrawDirectionVector = (to - lastCommand.EndsIn);
                var shortAngleIsClockwise = lastDrawDirectionVector.Value.ShortAngleIsClockwise(thisDrawDirectionVector);
                controlClockwise = !shortAngleIsClockwise;
            }
        }

        var command = Smooth(from: lastCommand.EndsIn, to: to, ctrlPointMultiplier: ctrlPointMultiplier, controlClockwise: controlClockwise);
        return With(command);
    }

    public HarbingerCommandBuilder DrawReturn() => With(new MegaCorpSvgReturnCommand(LastEndOpt, Commands));

    public MegaCorpSvgDrawCommandCollection Build() => new MegaCorpSvgDrawCommandCollection(Commands.ToArray());


    private MegaCorpSvgQuadraticBezierCommand Smooth(Point<TNum> from, Point<TNum> to, bool controlClockwise = true, decimal ctrlPointMultiplier = 0.75m)
    {
        var vectorTo = to - from;
        var perpendicular = vectorTo.Perpendicular(controlClockwise);
        var distanceStartEnd = from.LengthTo(to);
        var desiredDistance = distanceStartEnd * ctrlPointMultiplier;
        var perpMultiplier = (desiredDistance.Squared() / (perpendicular.X.Squared() + perpendicular.Y.Squared())).Sqrt();
        var controlVector = perpendicular * perpMultiplier;
        var halfway = from.Halfways(to);
        var controlPoint = halfway + controlVector;
        var returnee = QSpec(to, controlPoint, from);
        return returnee;

    }


    private HarbingerCommandBuilder<TNum> With(PathCommand command) => new HarbingerCommandBuilderImpl(Commands.Append(command));


    private record HarbingerCommandBuilderImpl(IEnumerable<PathCommand> Commands) : HarbingerCommandBuilder(Commands);*/

}

