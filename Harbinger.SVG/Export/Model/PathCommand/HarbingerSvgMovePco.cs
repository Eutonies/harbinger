using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.PathCommand;

public abstract record HarbingerSvgMovePco(EmoXY CoordinateBefore, bool IsRelative, bool IsFirst = false, EmoXY? MoveAbsolute = null, EmoXY? MoveRelative = null) : PcoBase(CoordinateBefore: CoordinateBefore, Symbol: "M", IsRelative: IsRelative)
{
    private readonly EmoXY[] _commandCoordinates = new List<EmoXY?> { MoveAbsolute, MoveRelative }.WhereNotNullVal().ToArray();
    protected override EmoXY[] CommandCoordinates => _commandCoordinates;
    protected override EmoXY CalculateAfter() => IsFirst ? CommandCoordinates.First() : base.CalculateAfter();
}
public record HarbingerSvgMoveAbsEco(EmoXY MoveTo, EmoXY? PreviousCoordinate = null) : HarbingerSvgMovePco(CoordinateBefore: PreviousCoordinate ?? MoveTo, IsFirst: PreviousCoordinate is null, IsRelative: false, MoveAbsolute: MoveTo);
public record HarbingerSvgMoveRelEco(EmoXY Move, EmoXY? PreviousCoordinate = null) : HarbingerSvgMovePco(CoordinateBefore: PreviousCoordinate ?? Move, IsFirst: PreviousCoordinate is null, IsRelative: true, MoveRelative: Move);

