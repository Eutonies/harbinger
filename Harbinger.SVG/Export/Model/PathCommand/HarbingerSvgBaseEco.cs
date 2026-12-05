using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.PathCommand;

public abstract record HarbingerSvgBaseEco(string Symbol)
{
    public virtual string ShapeCommandSymbolAbsolute => Symbol.ToUpper();
    public virtual string ShapeCommandSymbolRelative => Symbol.ToLower();

}
