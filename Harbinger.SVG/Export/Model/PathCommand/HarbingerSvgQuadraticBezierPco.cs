using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand;

public abstract record HarbingerSvgQuadraticBezierPco(
    EmoXY CoordinateBefore,
    bool IsRelative,
    PcoContQuad? AbsoluteControlPoints = null,
    PcoContQuad? RelativeControlPoints = null) : PcoBase(CoordinateBefore: CoordinateBefore, Symbol: "Q", IsRelative: IsRelative)
{
    private readonly EmoXY[] _commandCoordinates = (AbsoluteControlPoints?.Points ?? RelativeControlPoints?.Points) ?? [];
    protected override EmoXY[] CommandCoordinates => _commandCoordinates;
}
public record HarbingerSvgQuadraticBezierAbsPco(EmoXY CoordinateBefore, EmoXY ControlPoint, EmoXY MoveTo) :
    HarbingerSvgQuadraticBezierPco(
        CoordinateBefore: CoordinateBefore,
        IsRelative: false,
        AbsoluteControlPoints: new PcoContQuad(ControlPoint: ControlPoint, End: MoveTo));
public record HarbingerSvgQuadraticBezierRelPco(EmoXY CoordinateBefore, EmoXY ControlPoint, EmoXY MoveTo) :
    HarbingerSvgQuadraticBezierPco(
        CoordinateBefore: CoordinateBefore,
        IsRelative: true,
        RelativeControlPoints: new PcoContQuad(ControlPoint: ControlPoint, End: MoveTo));


public abstract record HarbingerSvgContinuedQuadraticBezierPco(
    EmoXY CoordinateBefore,
    EmoXY ControlPointLast,
    bool IsRelative,
    PcoContContiQuad? AbsoluteControlPoints = null,
    PcoContContiQuad? RelativeControlPoints = null) : PcoBase(CoordinateBefore: CoordinateBefore, Symbol: "T", IsRelative: IsRelative)
{
    private readonly EmoXY[] _commandCoordinates = (AbsoluteControlPoints?.Points ?? RelativeControlPoints?.Points) ?? [];
    protected override EmoXY[] CommandCoordinates => _commandCoordinates;
}
public record HarbingerSvgContinuedQuadraticBezierAbsPco(EmoXY CoordinateBefore, EmoXY ControlPointLast, EmoXY ControlPoint, EmoXY MoveTo) :
    HarbingerSvgContinuedQuadraticBezierPco(
        CoordinateBefore: CoordinateBefore,
        ControlPointLast: ControlPointLast,
        IsRelative: false,
        AbsoluteControlPoints: new PcoContContiQuad(End: MoveTo));
public record HarbingerSvgContinuedQuadraticBezierRelPco(EmoXY CoordinateBefore, EmoXY ControlPointLast, EmoXY ControlPoint, EmoXY MoveTo) :
    HarbingerSvgContinuedQuadraticBezierPco(
        CoordinateBefore: CoordinateBefore,
        ControlPointLast: ControlPointLast,
        IsRelative: true,
        RelativeControlPoints: new PcoContContiQuad(End: MoveTo));


public union HarbingerSvgQuadraticBezierLikePco(PcoBezQuad, PcoBezQuadCont)
{
    public EmoXY LastControlPoint => this switch
    {
        PcoBezQuadAbs cu => cu.ControlPoint,
        PcoBezQuadRel cu => cu.ControlPoint,
        PcoBezQuadContAbs cu => cu.ControlPoint,
        PcoBezQuadContRel cu => cu.ControlPoint,
        _ => throw new Exception($"What even is this then? {this}")
    };
}