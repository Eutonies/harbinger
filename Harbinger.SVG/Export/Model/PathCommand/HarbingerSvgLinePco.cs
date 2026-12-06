using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.PathCommand;

public abstract record HarbingerSvgLinePco(EmoXY CoordinateBefore, bool IsRelative, EmoXY? MoveAbsolute = null, EmoXY? MoveRelative = null) : PcoBase(CoordinateBefore: CoordinateBefore, Symbol: "L", IsRelative: IsRelative)
{
    private readonly EmoXY[] _commandCoordinates = new List<EmoXY?> { MoveAbsolute, MoveRelative }.WhereNotNullVal().ToArray();
    protected override EmoXY[] CommandCoordinates => _commandCoordinates;
}
public record HarbingerSvgLineAbsPco(EmoXY CoordinateBefore, EmoXY MoveTo) : PcoLine(CoordinateBefore, IsRelative: false, MoveAbsolute: MoveTo);
public record HarbingerSvgLineRelPco(EmoXY CoordinateBefore, EmoXY Move) : PcoLine(CoordinateBefore, IsRelative: true, MoveRelative: Move);
