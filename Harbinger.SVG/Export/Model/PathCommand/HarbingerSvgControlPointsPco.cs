using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand;

public union HarbingerSvgControlPointsPco(PcoContCub, PcoContQuad, PcoContContiCub, PcoContContiQuad)
{
    public EmoXY[] Points => Value! switch
    {
        PcoContCub cub => cub.Points,
        PcoContQuad qu => qu.Points,
        PcoContContiCub cub => cub.Points,
        PcoContContiQuad qu => qu.Points,
        _ => []
    };

}


public record HarbingerSvgCubicControlPointsPco(EmoXY StartControlPoint, EmoXY EndControlPoint, EmoXY End)
{
    public EmoXY[] Points => [StartControlPoint, EndControlPoint, End];

}
public record HarbingerSvgContinuingCubicControlPointsPco(EmoXY EndControlPoint, EmoXY End)
{
    public EmoXY[] Points => [EndControlPoint, End];

}

public record HarbingerSvgQuadraticControlPointsPco(EmoXY ControlPoint, EmoXY End)
{
    public EmoXY[] Points => [ControlPoint, End];

}

public record HarbingerSvgContinuingQuadraticControlPointsPco(EmoXY End)
{
    public EmoXY[] Points => [End];

}

