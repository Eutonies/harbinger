using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Harbinger.SVG.Model.Elements;
public record PathElement(
    IReadOnlyCollection<PathLine> Lines,
    DrawingAttributes? Attributes = null
    ) : SvgElement();
