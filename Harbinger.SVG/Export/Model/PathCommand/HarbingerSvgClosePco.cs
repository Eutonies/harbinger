using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand;

public record HarbingerSvgClosePco(EmoXY CoordinateBefore, IEnumerable<Pco> CurrentExecutionStack, bool IsRelative) : PcoBase(CoordinateBefore: CoordinateBefore, Symbol: "Z", IsRelative: IsRelative)
{
    protected override EmoXY[] CommandCoordinates => [];

    protected override EmoXY CalculateAfter() => CurrentExecutionStack.First().CoordinateBefore;
}

