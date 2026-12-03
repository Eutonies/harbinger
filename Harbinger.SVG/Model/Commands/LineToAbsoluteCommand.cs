using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Harbinger.SVG.Model.Commands;
public record LineToAbsoluteCommand<TNum>(
    ICoordinate2d<TNum> Point
    ) : PathCommand() where TNum : INumber<TNum>;
