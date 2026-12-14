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
    public abstract IReadOnlySet<EmcField> SnapshotContextFields { get; }

    private readonly List<EmoElem> _children = [];
    private readonly List<Att> _attributes = [];
    private AttCommon _commonAttributes = AttCommon.Empty;
    public AttCommon CommonAttributes => _commonAttributes;

    protected virtual IReadOnlyCollection<EmoElem> Children => _children.ToArray();
    protected virtual IReadOnlyCollection<Att> Attributes => _attributes.ToArray();
    protected virtual IReadOnlyCollection<Atv> ValuedAttributes => _attributes.WithValues();

    public virtual void DistributeContextCapture(Emc cont)
    {
        var atvs = cont.AsValuedAttributes;
        AddAttributes(atvs);
    }


    protected virtual TBuild WithChildren<TChild>(params IEnumerable<TChild> children) where TChild : EmoElem
    {
        var completeContext = Emc.Current;
        foreach(var child in children)
        {
            var relevantFields = child.SnapshotContextFields;
            var context = completeContext.Capture(relevantFields);
            child.AddContextAttributes(context.AsValuedAttributes);
        }
        _children.AddRange(children);
        return Self;
    }

    protected virtual TBuild WithChildBuilder<TChild, TChildBuild>(TChildBuild builder, Func<TChildBuild, TChildBuild> childBuilder)
        where TChild : EmoElem
        where TChildBuild : IHarbingerSvgElementBuilder<TChild, TChildBuild>
    {
        var returnee =  WithChildren(childBuilder(builder).Build());
        return returnee;
    }



    public virtual TBuild WithAttributes(params IEnumerable<Att> attributes)
    {
        AddAttributes(attributes);
        return Self;
    }

    protected void AddAttributes(IEnumerable<Att> attributes)
    {
        foreach (var att in attributes)
            AddAttribute(att);
    }
    protected void AddAttribute(Att att)
    {
        var namId = att.Name.KeyIt();
        if(_commonAttributes.Any(_ => _.Name.KeyIt() == namId))
        {
            _commonAttributes = _commonAttributes.With(att);
            return;
        }
        var existiOpt = _attributes.FirstOption(_ => _.Name.KeyIt() == namId);
        if (existiOpt.IsNone)
        {
            _attributes.Add(att);
            return;
        }
        foreach (var exi in existiOpt)
        {
            _attributes.Remove(exi);
            _attributes.Add(att);
            return;
        }
    }

    public virtual TBuild WithCommonAttributes(AttCommon atts)
    {
        _commonAttributes = _commonAttributes.With(atts);
        return Self;
    }
    public virtual TBuild WithCommonAttributes(Option<AttCommon> attOpt) => attOpt
        .Map(WithCommonAttributes)
        .OrElse(Self);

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
    public virtual TBuild WithPosition(EcoPos position) => WithStyle(EcoSpec.Of(position: position));
    public virtual TBuild WithPosition(Option<EcoPos> positionOpt) => WithStyle(EcoSpec.Of(position: positionOpt.OptVal()));
    public virtual TBuild WithZIndex(int zIndex) => WithStyle(EcoSpec.Of(zIndex: zIndex));
    public virtual TBuild WithZIndex(Option<int> zIndexOpt) => WithStyle(EcoSpec.Of(zIndex: zIndexOpt.OptVal()));
    public virtual TBuild WithWidth(EcoLength width) => WithStyle(EcoSpec.Of(width: width));
    public virtual TBuild WithWidth(Option<EcoLength> widthOpt) => WithStyle(EcoSpec.Of(width: widthOpt.OptRef()));
    public virtual TBuild WithHeight(EcoLength height) => WithStyle(EcoSpec.Of(height: height));
    public virtual TBuild WithHeight(Option<EcoLength> heightOpt) => WithStyle(EcoSpec.Of(height: heightOpt.OptRef()));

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

    protected Emc ExtractContext<TElEx, TElBuild>(IHarbingerSvgElementBuilder<TElEx, TElBuild> builder)
        where TElEx : EmoElem
        where TElBuild : IHarbingerSvgElementBuilder<TElEx, TElBuild>
    {
        var totalContext = Emc.Current;
        var flds = builder.SnapshotContextFields;
        var returnee = totalContext.Capture(flds);
        return returnee;
    }

    protected void DistributeContext<TElEx, TElBuild>(IHarbingerSvgElementBuilder<TElEx, TElBuild> builder, Emc cont)
        where TElEx : EmoElem
        where TElBuild : IHarbingerSvgElementBuilder<TElEx, TElBuild>
    {
        IHarbingerSvgElementBuilder.DistributeContext(cont, builder);
    }


}

