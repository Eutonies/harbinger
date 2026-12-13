using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Attributes;
using Harbinger.SVG.Export.Model.Elements;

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
    private AttCommon _commonAttributes = AttCommon.Empty;
    public AttCommon CommonAttributes => _commonAttributes;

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
        var existing = _attributes
            .Select(_ => _.Name.ToLower())
            .ToHashSet();
        _attributes.AddRange(attributes.WhereNot(_ => existing.Contains(_.Name.ToLower())));
        return Self;
    }

    public virtual TBuild WithCommonAttributes(AttCommon atts)
    {
        _commonAttributes = _commonAttributes.With(atts);
        return Self;
    }

    public virtual TBuild WithId(string id) => WithCommonAttributes(AttCommon.Of(id: id));
    public virtual TBuild WithClass(string clazz) => WithCommonAttributes(AttCommon.Of(clasz: clazz));
    public virtual TBuild WithStyle(EcoSpec style) => WithCommonAttributes(AttCommon.Of(style: style));

    public abstract TElem Build();
}


public record HarbingerSvgBuilder(EmoVP ViewBox, string SvgId, Option<decimal> WidthOpt, Option<decimal> HeightOpt) : HarbingerSvgElementBuilderBase<EmoSvg, EmbSvg>
{
    protected override EmbSvg Self => this;

    public static HarbingerSvgBuilder From(string svgId, EmoXY viewBoxUpperLeftCorner, decimal viewBoxWidth, decimal viewBoxHeight, decimal? svgWidth = null, decimal? svgHeight = null) => new HarbingerSvgBuilder(
        SvgId: svgId,
        ViewBox: EmoVP.Decimal(viewBoxUpperLeftCorner, viewBoxWidth, viewBoxHeight),
        WidthOpt: Option.FromVal(svgWidth),
        HeightOpt: Option.FromVal(svgHeight)
        );

    public Emb WithContent(EmoElem elem) => WithChildren([elem]);
    public Emb WithContents(params IEnumerable<EmoElem> elems) => WithChildren(elems);


    public override EmoSvg Build() => new EmoSvg(
        ViewBox: ViewBox, 
        SvgId: SvgId, 
        WidthInPixels: WidthOpt.MapVal(_ => _.ToInt()), 
        HeightInPixels: HeightOpt.MapVal(_ => _.ToInt()), 
        Elements: Children.ToArray(),
        CommonAttributes: CommonAttributes);

}

public record HarbingerSvgTextBuilder(string Text, EmoXY StartPoint) : HarbingerSvgElementBuilderBase<EmoText, HarbingerSvgTextBuilder>
{
    protected override EmbText Self => this;
    public override EmoText Build() => new EmoText(Text: Text, StartPoint: StartPoint, CommonAttributes: CommonAttributes);

}

public record HarbingerSvgPathBuilder(IEnumerable<PcbStat> InputBuilds, string Margin = "  ") : HarbingerSvgElementBuilderBase<EmoPath, HarbingerSvgPathBuilder>
{

    private readonly List<IPcbStatEnd> _addedBuilds = [];
    protected override HarbingerSvgPathBuilder Self => this;
    public override HarbingerSvgPathEmo Build()
    {
        var endedStates = InputBuilds
            .Select(_ => _.Finish())
            .Concat(_addedBuilds)
            .ToArray();
        var commandStrings = endedStates
            .Select(_ => _.CompleteCommandString(Margin))
            .ToArray();
        var finalString = commandStrings.MakeString("\n");
        return new EmoPath(CommandString: finalString, CommonAttributes: CommonAttributes);
    } 

    public EmbPath WithCommand(IPcbStat stat)
    {
        if (stat is PcbStatEnd endo)
            _addedBuilds.Add(endo);
        else _addedBuilds.Add(stat.Finish());
        return this;
    }

    public EmbPath WithCommand(EmoXY startAt, Func<IPcbStat, IPcbStat> drawer) => PcbStats.StartAt(startAt)
        .Pipe(stat => drawer(stat))
        .Pipe(WithCommand);


}
public record HarbingerSvgGroupBuilder(params IEnumerable<EmoElem> InputChildren) : HarbingerSvgElementBuilderBase<HarbingerSvgGroupEmo, HarbingerSvgGroupBuilder>
{
    private readonly List<EmoElem> _children = InputChildren.ToList();
    public IReadOnlyCollection<EmoElem> Contained => _children.ToReadOnly(); 
    protected override HarbingerSvgGroupBuilder Self => this;
    public override HarbingerSvgGroupEmo Build() => new HarbingerSvgGroupEmo(_children.ToArray(), CommonAttributes: CommonAttributes);

}
