using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand;

public record HarbingerSvgClosePco(EmoXY CoordinateBefore, Pco FirstCommand) : PcoBase(CoordinateBefore: CoordinateBefore, Symbol: "Z", IsRelative: false)
{

    protected override EmoXY[] CommandCoordinates => [];

    protected override EmoXY CalculateAfter() => FirstCommand.CoordinateBefore;
}

