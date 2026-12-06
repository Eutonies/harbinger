using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand;

public interface IHarbingerSvgPco
{
    public string ShapeCommandSymbol { get; }
    public EmoXY CoordinateBefore { get; }
    public EmoXY CoordinateAfter { get; }
    public string AsCommandString { get; }
    public long Id { get; }
}
