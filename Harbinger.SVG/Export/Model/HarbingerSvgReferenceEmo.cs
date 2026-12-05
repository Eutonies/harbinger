using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgReferenceEmo(string Href)
{

}

public record HarbingerSvgReferenceEmo<TEl> where TEl : EmoElem
{

}


