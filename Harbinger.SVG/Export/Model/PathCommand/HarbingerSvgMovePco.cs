using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.PathCommand;

public abstract record HarbingerSvgMovePco(EmoXY CoordinateBefore, bool IsRelative, EmoXY? MoveAbsolute = null, EmoXY? MoveRelative = null) : PcoBase(CoordinateBefore: CoordinateBefore, Symbol: "M", IsRelative: IsRelative)
{
    private readonly EmoXY[] _commandCoordinates = new List<EmoXY?> { MoveAbsolute, MoveRelative }.WhereNotNullVal().ToArray();
    protected override EmoXY[] CommandCoordinates => _commandCoordinates;
}
public record HarbingerSvgMoveAbsEco(EmoXY CoordinateBefore, EmoXY MoveTo) : HarbingerSvgMovePco(CoordinateBefore, IsRelative: false, MoveAbsolute: MoveTo);
public record HarbingerSvgMoveRelEco(EmoXY CoordinateBefore, EmoXY Move) : HarbingerSvgMovePco(CoordinateBefore, IsRelative: true, MoveRelative: Move);

