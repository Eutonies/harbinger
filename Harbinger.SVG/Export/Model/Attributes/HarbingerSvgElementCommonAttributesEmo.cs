using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.Attributes;

public record HarbingerSvgElementCommonAttributesEmo(
    Att Id,
    Att Class,
    Att Style
    ) : IEnumerable<Att>
{
    public static readonly AttCommon Empty = Of();

    public static AttCommon Of(
        string? id = null,
        string? clasz = null,
        EcoSpec? style = null
        ) => new AttCommon(
            Id: Atts.Id(Option.From(id)),
            Class: Atts.Class(Option.From(clasz)),
            Style: Atts.Style(Option.From(style))
            );

    public AttCommon With(
        string? id = null,
        string? clasz = null,
        EcoSpec? style = null
        ) => Of(id: id, clasz: clasz, style: style)
            .Pipe(With);

    public AttCommon With(AttCommon oth) => new AttCommon(
        Id: oth.Id.Or(Id),
        Class: oth.Class.Or(Class),
        Style: oth.Style.Or(Style)
        );



    private readonly IReadOnlyCollection<Att> _allAttributes = [Id, Class, Style];
    public IReadOnlyCollection<Att> AllAttributes => _allAttributes;

    private IReadOnlyCollection<Atv>? _valuedAttributes;
    public IReadOnlyCollection<Atv> ValuedAttributes => _valuedAttributes ??= AllAttributes.WithValues();



    public IEnumerator<Att> GetEnumerator() => _allAttributes.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();


}
