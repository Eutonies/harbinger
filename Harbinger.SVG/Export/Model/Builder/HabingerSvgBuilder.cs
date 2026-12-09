using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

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

}

public interface IHabingerSvgElementBuilderSpawner<TElemSelf, TBuildSelf, TElem, TBuildElem> 
    where TElemSelf : EmoElem 
    where TBuildSelf : IHarbingerSvgElementBuilder<TElemSelf, TBuildSelf>
    where TElem : EmoElem
    where TBuildElem : IHarbingerSvgElementBuilder<TElem, TBuildElem>
{

    TBuildSelf WithChild(Func<TBuildElem, TElem> childerBuilder);
}


public abstract record HarbingerSvgElementBuilderBase<TElem, TBuild> : IHarbingerSvgElementBuilder<TElem, TBuild>
    where TElem : EmoElem
    where TBuild : HarbingerSvgElementBuilderBase<TElem, TBuild>
{
    protected abstract TBuild Self { get; }
    private readonly List<EmoElem> _children = [];
    private readonly List<Att> _attributes = [];
    private Option<EcoSpec> _style = Option.None<EcoSpec>();
    protected virtual Option<EcoSpec> StyleOpt => _style;

    protected virtual IReadOnlyCollection<EmoElem> Children => _children.ToArray();
    protected virtual IReadOnlyCollection<Att> Attributes => _attributes.ToArray();
    protected virtual IReadOnlyCollection<Atv> ValuedAttributes => _attributes.WithValues();


    protected virtual TBuild WithChildren<TChild>(params IEnumerable<TChild> children) where TChild : EmoElem
    {
        _children.AddRange(children);
        return Self;
    }

    protected virtual TBuild WithChildBuilder<TChild, TChildBuild>(TChildBuild builder, Func<TChildBuild, TChild> childBuilder)
        where TChild : EmoElem
        where TChildBuild : IHarbingerSvgElementBuilder<TChild, TChildBuild> => WithChildren(childBuilder(builder));
    public virtual TBuild WithAttributes(params IEnumerable<Att> attributes) 
    {
        _attributes.AddRange(attributes);
        return Self;
    }

    public virtual TBuild WithStyle(EcoSpec styl) => Self.Ripa((me) => _style = Option.Some(styl));

    public abstract TElem Build();
}


public record HarbingerSvgBuilder(EmoVP ViewBox, string SvgId, Option<decimal> WidthOpt, Option<decimal> HeightOpt) : HarbingerSvgElementBuilderBase<EmoSvg, HarbingerSvgBuilder>
{
    protected override Emb Self => this;

    public static HarbingerSvgBuilder From(string svgId, EmoXY viewBoxUpperLeftCorner, decimal viewBoxWidth, decimal viewBoxHeight, decimal? svgWidth = null, decimal? svgHeight = null) => new HarbingerSvgBuilder(
        SvgId: svgId,
        ViewBox: EmoVP.Decimal(viewBoxUpperLeftCorner, viewBoxWidth, viewBoxHeight),
        WidthOpt: Option.FromVal(svgWidth),
        HeightOpt: Option.FromVal(svgHeight)
        );



    public override EmoSvg Build() => new EmoSvg(
        ViewPort: ViewBox, 
        SvgId: SvgId, 
        WidthInPixels: WidthOpt.MapVal(_ => _.ToInt()), 
        HeightInPixels: HeightOpt.MapVal(_ => _.ToInt()), 
        Style: StyleOpt,
        Elements: Children.ToArray());

}

public record HarbingerSvgTextBuilder(string Text, EmoXY StartPoint) : HarbingerSvgElementBuilderBase<EmoText, HarbingerSvgTextBuilder>
{
    protected override HarbingerSvgTextBuilder Self => this;
    public override EmoText Build() => new EmoText(Text: Text, StartPoint: StartPoint, Style: StyleOpt);

}

public record HarbingerSvgPathBuilder(string CommandString) : HarbingerSvgElementBuilderBase<HarbingerSvgPathEmo, HarbingerSvgPathBuilder>
{
    protected override HarbingerSvgPathBuilder Self => this;
    public override HarbingerSvgPathEmo Build() => new HarbingerSvgPathEmo(CommandString, Style: StyleOpt);

}
public record HarbingerSvgGroupBuilder(string CommandString) : HarbingerSvgElementBuilderBase<HarbingerSvgGroupEmo, HarbingerSvgPathBuilder>
{
    protected override HarbingerSvgPathBuilder Self => this;
    public override HarbingerSvgPathEmo Build() => new HarbingerSvgPathEmo(CommandString, Style: StyleOpt);

}
