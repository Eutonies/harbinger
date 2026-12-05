using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgPathElementEmo(IReadOnlyCollection<SpaCom> Commands) : EmoElem
{
}
