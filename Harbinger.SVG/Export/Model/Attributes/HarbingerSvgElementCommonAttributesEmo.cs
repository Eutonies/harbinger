using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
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
    private static readonly IReadOnlySet<string> _commonAttributeNameKeys = typeof(AttCommon)
        .GetConstructors(BindingFlags.Public | BindingFlags.NonPublic)
        .SelectMany(cons => cons.GetParameters())
        .Select(_ => Option.From(_.Name))
        .WhereNotNone()
        .Select(_ => _.KeyIt())
        .ToHashSet();

    public static bool IsCommonAttributeName(string attrName) => _commonAttributeNameKeys.Contains(attrName.KeyIt());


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

    public AttCommon With(Att attribute) => attribute.Name.KeyIt() switch
    {
        string str when str == Atts.Names.Id => With(id: attribute.ValueStringOpt.OptRef()),
        string str when str == Atts.Names.Class => With(clasz: attribute.ValueStringOpt.OptRef()),
        string str when str == Atts.Names.Style && attribute is AttStyle stylAtt => With(style: stylAtt.StyleOption.OptRef()),
        _ => this
    };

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
