using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Harbinger.SVG.Model.Commands;
public record CubicBezierRelativeCommand<TNum>(
    ICoordinate2d<TNum> StartControlPointOffset,
    ICoordinate2d<TNum> EndControlPointOffset,
    ICoordinate2d<TNum> EndPointOffset
    ) : PathCommand() where TNum : INumber<TNum>;
