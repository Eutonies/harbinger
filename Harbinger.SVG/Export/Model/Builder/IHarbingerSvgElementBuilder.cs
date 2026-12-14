using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.SVG.Export.Model.Builder;

public interface IHarbingerSvgElementBuilder
{
    protected void DistributeContextCapture(Emc cont);

    protected static void DistributeContext<TElem, TBuild>(Emc cont, IHarbingerSvgElementBuilder<TElem, TBuild> builder)
        where TElem : EmoElem
        where TBuild : IHarbingerSvgElementBuilder<TElem, TBuild>
    {
        builder.DistributeContextCapture(cont);
    }

}
public interface IHarbingerSvgElementBuilder<TElem, TBuild> : IHarbingerSvgElementBuilder
    where TElem : EmoElem
    where TBuild : IHarbingerSvgElementBuilder<TElem, TBuild>
{
    TBuild WithAttributes(params IEnumerable<Att> attributes);
    TElem Build();

    public IReadOnlySet<EmcField> SnapshotContextFields { get; }


}