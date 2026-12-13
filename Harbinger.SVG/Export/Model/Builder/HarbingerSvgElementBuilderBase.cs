using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Attributes;

namespace Harbinger.SVG.Export.Model.Builder;

public abstract record HarbingerSvgElementBuilderBase<TElem, TBuild> : IHarbingerSvgElementBuilder<TElem, TBuild>
    where TElem : EmoElem
    where TBuild : HarbingerSvgElementBuilderBase<TElem, TBuild>
{
    protected abstract TBuild Self { get; }
    public abstract TElem Build();
    public abstract TBuild WithContext();

    private readonly List<EmoElem> _children = [];
    private readonly List<Att> _attributes = [];
    private AttCommon _commonAttributes = AttCommon.Empty;
    public AttCommon CommonAttributes => _commonAttributes;

    protected virtual IReadOnlyCollection<EmoElem> Children => _children.ToArray();
    protected virtual IReadOnlyCollection<Att> Attributes => _attributes.ToArray();
    protected virtual IReadOnlyCollection<Atv> ValuedAttributes => _attributes.WithValues();


    protected virtual TBuild WithChildren<TChild>(params IEnumerable<TChild> children) where TChild : EmoElem
    {
        _children.AddRange(children);
        return Self.WithContext();
    }

    protected virtual TBuild WithChildBuilder<TChild, TChildBuild>(TChildBuild builder, Func<TChildBuild, TChildBuild> childBuilder)
        where TChild : EmoElem
        where TChildBuild : IHarbingerSvgElementBuilder<TChild, TChildBuild> => WithChildren(childBuilder(builder.WithContext()).Build());
    public virtual TBuild WithAttributes(params IEnumerable<Att> attributes)
    {
        var existing = _attributes
            .Select(_ => _.Name.ToLower())
            .ToHashSet();
        _attributes.AddRange(attributes.WhereNot(_ => existing.Contains(_.Name.ToLower())));
        return Self.WithContext();
    }

    public virtual TBuild WithCommonAttributes(AttCommon atts)
    {
        _commonAttributes = _commonAttributes.With(atts);
        return Self.WithContext();
    }
    public virtual TBuild WithCommonAttributes(Option<AttCommon> attOpt) => attOpt
        .Map(WithCommonAttributes)
        .OrElse(Self).WithContext();

    public virtual TBuild WithId(string id) => WithCommonAttributes(AttCommon.Of(id: id));
    public virtual TBuild WithId(Option<string> idOpt) => WithCommonAttributes(idOpt.Map(id => AttCommon.Of(id: id)));
    public virtual TBuild WithClass(string clazz) => WithCommonAttributes(AttCommon.Of(clasz: clazz));
    public virtual TBuild WithClass(Option<string> classOpt) => WithCommonAttributes(classOpt.Map(cls => AttCommon.Of(clasz: cls)));
    public virtual TBuild WithStyle(EcoSpec style) => WithCommonAttributes(AttCommon.Of(style: style));
    public virtual TBuild WithStyle(Option<EcoSpec> styleOpt) => WithCommonAttributes(styleOpt.Map(styl => AttCommon.Of(style: styl)));

    public virtual TBuild WithStroke(HarColor stroke) => WithStyle(EcoSpec.Of(stroke: stroke));
    public virtual TBuild WithStroke(Option<HarColor> strokeOpt) => WithStyle(EcoSpec.Of(stroke: strokeOpt.OptRef()));
    public virtual TBuild WithFill(HarColor fill) => WithStyle(EcoSpec.Of(fill: fill));
    public virtual TBuild WithFill(Option<HarColor> fillOpt) => WithStyle(EcoSpec.Of(fill: fillOpt.OptRef()));

    public virtual TBuild WithFont(HarFont font) => WithStyle(EcoSpec.Of(fontFamily: font));
    public virtual TBuild WithFont(Option<HarFont> fontOpt) => WithStyle(EcoSpec.Of(fontFamily: fontOpt.OptRef()));
    public virtual TBuild WithFont(HarFont font, EcoFontSize fontSize) => WithStyle(EcoSpec.Of(fontFamily: font, fontSize: fontSize));
    public virtual TBuild WithFont(Option<HarFont> fontOpt, Option<EcoFontSize> fontSizeOpt) => WithStyle(EcoSpec.Of(fontFamily: fontOpt.OptRef(), fontSize: fontSizeOpt.OptRef()));
    public virtual TBuild WithFont(HarFont font, EcoFontSize fontSize, HarColor fontColor) => WithStyle(EcoSpec.Of(fontFamily: font, fontSize: fontSize, fontColor: fontColor));
    public virtual TBuild WithFont(Option<HarFont> fontOpt, Option<EcoFontSize> fontSizeOpt, Option<HarColor> fontColorOpt) => WithStyle(EcoSpec.Of(fontFamily: fontOpt.OptRef(), fontSize: fontSizeOpt.OptRef(), fontColor: fontColorOpt.OptRef()));
    public virtual TBuild WithFont(HarFont font, HarColor color) => WithStyle(EcoSpec.Of(fontFamily: font, fontColor: color));
    public virtual TBuild WithFont(Option<HarFont> fontOpt, Option<HarColor> colorOpt) => WithStyle(EcoSpec.Of(fontFamily: fontOpt.OptRef(), fontColor: colorOpt.OptRef()));
    public virtual TBuild WithFontSize(EcoFontSize fontSize) => WithStyle(EcoSpec.Of(fontSize: fontSize));
    public virtual TBuild WithFontSize(Option<EcoFontSize> fontSizeOpt) => WithStyle(EcoSpec.Of(fontSize: fontSizeOpt.OptRef()));
    public virtual TBuild WithFontColor(HarColor color) => WithStyle(EcoSpec.Of(fontColor: color));
    public virtual TBuild WithFontColor(Option<HarColor> colorOpt) => WithStyle(EcoSpec.Of(fontColor: colorOpt.OptRef()));

}

