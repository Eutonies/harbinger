using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Harbinger.SVG.Model.Commands;
public record MoveAbsoluteCommand<TNum>(
    ICoordinate2d<TNum> MoveTo
    ) : PathCommand() where TNum : INumber<TNum>;
