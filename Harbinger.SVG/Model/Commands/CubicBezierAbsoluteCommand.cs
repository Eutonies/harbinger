using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Harbinger.SVG.Model.Commands;
public record CubicBezierAbsoluteCommand<TNum>(
    ICoordinate2d<TNum> StartControlPoint,
    ICoordinate2d<TNum> EndControlPoint,
    ICoordinate2d<TNum> EndPoint
    ) : PathCommand() where TNum : INumber<TNum>;
