using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.Builder;

public interface IHarbingerSvgElementBuilder
{

}
public interface IHarbingerSvgElementBuilder<TElem, TBuild> : IHarbingerSvgElementBuilder
    where TElem : EmoElem
    where TBuild : IHarbingerSvgElementBuilder<TElem, TBuild>
{
    TBuild WithAttributes(params IEnumerable<Att> attributes);
    TElem Build();
    TBuild WithContext();
}