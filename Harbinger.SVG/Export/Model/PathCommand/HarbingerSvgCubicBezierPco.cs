using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand;

public abstract record HarbingerSvgCubicBezierPco(
    EmoXY CoordinateBefore,
    bool IsRelative,
    PcoContCub? AbsoluteControlPoints = null,
    PcoContCub? RelativeControlPoints = null) : PcoBase(CoordinateBefore: CoordinateBefore, Symbol: "C", IsRelative: IsRelative)
{
    private readonly EmoXY[] _commandCoordinates = (AbsoluteControlPoints?.Points ?? RelativeControlPoints?.Points) ?? [];
    protected override EmoXY[] CommandCoordinates => _commandCoordinates;
}
public record HarbingerSvgCubicBezierAbsPco(EmoXY CoordinateBefore, EmoXY StartControlPoint, EmoXY EndControlPoint, EmoXY MoveTo) :
    HarbingerSvgCubicBezierPco(
        CoordinateBefore: CoordinateBefore,
        IsRelative: false,
        AbsoluteControlPoints: new PcoContCub(StartControlPoint, EndControlPoint, End: MoveTo));
public record HarbingerSvgCubicBezierRelPco(EmoXY CoordinateBefore, EmoXY StartControlPoint, EmoXY EndControlPoint, EmoXY MoveTo) :
        HarbingerSvgCubicBezierPco(
            CoordinateBefore: CoordinateBefore,
            IsRelative: true,
            RelativeControlPoints: new PcoContCub(StartControlPoint, EndControlPoint, End: MoveTo));


public abstract record HarbingerSvgContinuedCubicBezierPco(
    EmoXY CoordinateBefore,
    EmoXY EndControlPointLast,
    bool IsRelative,
    PcoContContiCub? AbsoluteControlPoints = null,
    PcoContContiCub? RelativeControlPoints = null) : PcoBase(CoordinateBefore: CoordinateBefore, Symbol: "S", IsRelative: IsRelative)
{
    private readonly EmoXY[] _commandCoordinates = (AbsoluteControlPoints?.Points ?? RelativeControlPoints?.Points) ?? [];
    protected override EmoXY[] CommandCoordinates => _commandCoordinates;
}
public record HarbingerSvgContinuedCubicBezierAbsPco(EmoXY CoordinateBefore, EmoXY EndControlPointLast, EmoXY EndControlPoint, EmoXY MoveTo) :
    PcoBezCubCont(
        CoordinateBefore: CoordinateBefore,
        EndControlPointLast: EndControlPointLast,
        IsRelative: false,
        AbsoluteControlPoints: new PcoContContiCub(EndControlPoint, End: MoveTo));
public record HarbingerSvgContinuedCubicBezierRelPco(EmoXY CoordinateBefore, EmoXY EndControlPointLast, EmoXY EndControlPoint, EmoXY MoveTo) :
    PcoBezCubCont(
        CoordinateBefore: CoordinateBefore,
        EndControlPointLast: EndControlPointLast,
        IsRelative: true,
        RelativeControlPoints: new PcoContContiCub(EndControlPoint, End: MoveTo));

public union HarbingerSvgCubicBezierLikePco(PcoBezCub, PcoBezCubCont)
{
    public EmoXY LastControlPoint => this switch
    {
        PcoBezCubAbs cu => cu.EndControlPoint,
        PcoBezCubRel cu => cu.EndControlPoint,
        PcoBezCubContAbs cu => cu.EndControlPoint,
        PcoBezCubContRel cu => cu.EndControlPoint,
        _ => throw new Exception($"What even is this then? {this}")
    };
}