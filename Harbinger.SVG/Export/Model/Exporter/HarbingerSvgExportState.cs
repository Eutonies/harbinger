using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Exporter;

internal record HarbingerSvgExportState<TExp>(
    IReadOnlyCollection<TExp> ResultParts,
    IReadOnlyCollection<EmoElem> RemainingElements)
{

    public HarbingerSvgExportState<TExp> WithParts(params IEnumerable<TExp> parts) => With(results: parts);
    public HarbingerSvgExportState<TExp> WithElements(params IEnumerable<EmoElem> elements) => With(elements: elements);
    public HarbingerSvgExportState<TExp> With(TExp part, IEnumerable<EmoElem> elements) => With(results: [part], elements: elements);

    private HarbingerSvgExportState<TExp> With(
        IEnumerable<TExp>? results = null,
        IEnumerable<EmoElem>? elements = null
        ) => new HarbingerSvgExportState<TExp>(
            ResultParts: results?.Pipe(ressies => ResultParts.Concat(ressies).ToReadOnly()) ?? ResultParts,
            RemainingElements: elements?.Pipe(elms => RemainingElements.Concat(elms).ToReadOnly()) ?? RemainingElements
            );


}
