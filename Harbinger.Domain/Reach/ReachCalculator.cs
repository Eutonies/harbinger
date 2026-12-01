using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Debuggers;
using Harbinger.Domain.Model;
using Harbinger.Domain.Util;

namespace Harbinger.Domain.Reach;

public static class ReachCalculator
{

    public static ReachRes CalculateReach(this HarStrip strip)
    {
        var frameByCoordinates = strip.ExtremesFromContained().Frame();

        var cols = strip.Links
            .OfType<HarStripLinkCol>()
            .GroupBy(_ => _.ColumnIndex)
            .OrderBy(_ => _.Key)
            .Select(grp => grp.OrderBy(_ => _.LEDIndex).ToArray())
            .ToArray();
        var turns = strip.Links
            .OfType<HarStripLinkTurn>()
            .OrderBy(_ => _.TurnIndex)
            .ToArray();
        var colResultHolder = new ReachBox[cols.Length][];
        int? minX = null;
        for(var indx = 0; indx < cols.Length; indx++)
        {
            var colRes = cols.CalculateColumn(colIndx: indx, frame: frameByCoordinates, out var maxTakenX, minX: minX);
            colResultHolder[indx] = colRes;
            minX = maxTakenX + 1;
        }
        colResultHolder.NormalizeYValuesBeforeTurns();

        var turnResultHolder = new ReachBox[turns.Length];
        var wrongoTurnos = new List<int>();
        int? minTurnX = null;
        for(var indx = 0; indx < turns.Length; indx++)
        {
            var turn = turns.CalculateTurn(
                turnIndx: indx,
                lastCol: colResultHolder[indx],
                frame: frameByCoordinates,
                out int maxXTaken,
                minX: minTurnX);
            turnResultHolder[indx] = turn;
            minTurnX = maxXTaken + 1;
            if (!turn.DebugValidateSideUniformity())
                wrongoTurnos.Add(indx);
        }
        Console.WriteLine($"Wrongo indexes in turn calculations: {wrongoTurnos.Select(_ => _.ToString()).MakeString(",")}");
        var allBoxes = colResultHolder
            .SelectMany(_ => _)
            .Concat(turnResultHolder)
            .OrderBy(_ => _.Link.LEDIndex)
            .ToArray();
        var res = new ReachRes(allBoxes);
        return res;

    }

    private static ReachBox CalculateTurn(
        this HarStripLinkTurn[] turns,
        int turnIndx,
        ReachBox[] lastCol,
        HarFram frame,
        out int maxXTaken,
        int? minX
        )
    {
        var turn = turns[turnIndx];
        var xy = turn.Coordinate;
        var lastTurnOpt = Option.From(turnIndx - 1)
            .Where(_ => _ > 0)
            .Map(_ => turns[_]);
        var nextTurnOpt = Option.From(turnIndx + 1)
            .Where(_ => _ < turns.Length)
            .Map(_ => turns[_]);
        var (firstBox, lastBox) = (lastCol.First(), lastCol.Last());
        var lastColYIncreases = lastBox.MinY > firstBox.MinY;
        minX ??= frame.MinX;
        maxXTaken = nextTurnOpt
            .MapVal(_ => _.Coordinate.X)
            .MapVal(_ => _ - xy.X)
            .MapVal(_ => _.DivideByWithDecimals(2))
            .MapVal(_ => xy.X + _)
            .OrElse(frame.MaxX);


        var (minY, maxY) = lastColYIncreases switch
        {
            true => (lastBox.MaxY + 1, frame.MaxY),
            _ => (frame.MinY, lastBox.MinY - 1)
        };
        var returnee = new ReachBox(
            Link: turn,
            MinX: minX.Value,
            MinY: minY,
            MaxX: maxXTaken,
            MaxY: maxY);
        return returnee;
    }

    private static void NormalizeYValuesBeforeTurns(this ReachBox[][] cols)
    {
        var (wrongoYincLast, wrongoYincBegin, wrongoYdecLast, wrongoYdecBegin) = Tuples.InitTuple4(() => 0);
        for (var colIndx = 1; colIndx < cols.Length; colIndx++)
        {
            var col = cols[colIndx];
            var (firstBox, lastBox) = (col.First(), col.Last());
            var yIncreases = lastBox.MinY > firstBox.MinY;
            var lastCol = cols[colIndx - 1];


            var endLast = lastCol.Last();
            var beginThis = col.First();
            if(yIncreases) // minY intersects with turn box
            {
                var minOfMinYs = int.Min(endLast.MinY, beginThis.MinY);
                if (endLast.MinY != minOfMinYs)
                {
                    var changed = endLast.With(minY: minOfMinYs);
                    lastCol[^1] = changed;
                    if (!changed.DebugValidateSideUniformity())
                        wrongoYincLast += 1;
                }
                if (beginThis.MinY != minOfMinYs)
                {
                    var changed = beginThis.With(minY: minOfMinYs);
                    col[0] = changed;
                    if (!changed.DebugValidateSideUniformity())
                        wrongoYincBegin += 1;

                }
            }
            else
            {
                var maxOfMaxYs = int.Max(endLast.MaxY, beginThis.MaxY);
                if (endLast.MaxY != maxOfMaxYs)
                {
                    var changed = endLast.With(maxY: maxOfMaxYs);
                    lastCol[^1] = changed;
                    if (!changed.DebugValidateSideUniformity())
                        wrongoYdecLast += 1;
                }
                if (beginThis.MaxY != maxOfMaxYs)
                {
                    var changed = beginThis.With(maxY: maxOfMaxYs);
                    col[0] = beginThis.With(maxY: maxOfMaxYs);
                    if (!changed.DebugValidateSideUniformity())
                        wrongoYdecBegin += 1;
                }
            }
        }
        Console.WriteLine($"Normalizing before turns - wrongos: y increase last/begin: {wrongoYincLast}/{wrongoYincBegin}, y decrease last/begin: {wrongoYdecLast}/{wrongoYdecBegin} ");
    }


    private static ReachBox[] CalculateColumn(
        this HarStripLinkCol[][] cols, 
        int colIndx, 
        HarFram frame,
        out int maxTakenX,
        int? minX)
    {
        minX ??= frame.MinX;
        var col = cols[colIndx];
        var nextCol = Option.From(colIndx + 1)
            .Where(_ => _ < cols.Length)
            .Map(_ => cols[_]);

        var avgColX = col.AvgWithDecimals(_ => _.Coordinate.X);
        var avgHalfDistY = Enumerable.Range(0, col.Length - 1)
            .Select(indx => col[indx + 1].Coordinate.Y - col[indx].Coordinate.Y)
            .AvgWithDecimals()
            .DivideByWithDecimals(2);

        maxTakenX = nextCol
            .MapVal(col => col.AvgWithDecimals(_ => _.Coordinate.X))
            .MapVal(nextX => (nextX - avgColX).DivideByWithDecimals(2))
            .MapVal(dist => avgColX + dist)
            .OrElse(frame.MaxX);

        var returnee = new ReachBox[col.Length];

        int? lastY = null;
        var boxesBeWrongo = 0;
        var lastOnesBeWrong = 0;
colloop: for (var indx = 0; indx < col.Length; indx++)
        {
            var (startY, endY) = (col.First(), col.Last())
                .Map(_ => _.Coordinate.Y);
            var yIncreases = endY > startY;
            var oneForward = yIncreases ? 1 : -1;
            var lnk = col[indx];
            var nextOpt = Option.From(indx + 1)
                .Where(_ => _ < col.Length)
                .Map(_ => col[_]);
            foreach (var next in nextOpt)
            {
                var distanceToNext = next.Coordinate.Y - lnk.Coordinate.Y;
                var halfDistance = distanceToNext.DivideByWithDecimals(2);
                var frontY = lnk.Coordinate.Y + halfDistance;
                var hindmostY = Option.FromVal(lastY)
                 .MapVal(lasY => lasY + oneForward)
                 .OrElse(lnk.Coordinate.Y - halfDistance);
                var (minY, maxY) = frontY > hindmostY ? (hindmostY, frontY) : (frontY, hindmostY);
                var box = new ReachBox(Link: lnk, MinX: minX.Value, MinY: minY, MaxX: maxTakenX, MaxY: maxY);
                if (!box.DebugValidateSideUniformity())
                    boxesBeWrongo += 1;
                returnee[indx] = box;
                lastY = frontY;
                continue colloop;
            }
            var hindY = lastY!.Value + oneForward;
            var nextMostY = lnk.Coordinate.Y + avgHalfDistY;
            var (miniiY, maxiiY) = hindY > nextMostY ? (nextMostY, hindY) : (hindY, nextMostY);
            var boxee = new ReachBox(Link: lnk, MinX: minX.Value, MinY: miniiY, MaxX: maxTakenX, MaxY: maxiiY);
            if (!boxee.DebugValidateSideUniformity())
                lastOnesBeWrong += 1;
            returnee[indx] = boxee;
        }
        Console.WriteLine($"{nameof(CalculateColumn)}[{colIndx}] boxes be wrongo: {boxesBeWrongo}, last ones be wrongo: {lastOnesBeWrong}");
        return returnee;

    }




}
