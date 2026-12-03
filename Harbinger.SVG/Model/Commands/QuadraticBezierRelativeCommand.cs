using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Harbinger.SVG.Model.Commands;
public record QuadraticBezierRelativeCommand<TNum>(
    ICoordinate2d<TNum> ControlPointOffset,
    ICoordinate2d<TNum> EndPointOffset
    ) : PathCommand() where TNum : INumber<TNum>;
