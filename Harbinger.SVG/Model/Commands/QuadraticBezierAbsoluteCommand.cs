using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Harbinger.SVG.Model.Commands;
public record QuadraticBezierAbsoluteCommand<TNum>(
    ICoordinate2d<TNum> ControlPoint,
    ICoordinate2d<TNum> EndPoint
    ) : PathCommand() where TNum : INumber<TNum>;
