using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;
using Harbinger.SVG.Export.Model.Attributes;
using Harbinger.SVG.Export.Model.Elements;

namespace Harbinger.SVG.Export.Model.Builder;





public record HarbingerSvgBuilder(EmoVP ViewBox, string SvgId, Option<decimal> WidthOpt, Option<decimal> HeightOpt) : 
    HarbingerSvgElementBuilderBase<EmoSvg, EmbSvg>
{
    protected override EmbSvg Self => this;

    public static HarbingerSvgBuilder From(string svgId, EmoXY viewBoxUpperLeftCorner, decimal viewBoxWidth, decimal viewBoxHeight, decimal? svgWidth = null, decimal? svgHeight = null) => new HarbingerSvgBuilder(
        SvgId: svgId,
        ViewBox: EmoVP.Decimal(viewBoxUpperLeftCorner, viewBoxWidth, viewBoxHeight),
        WidthOpt: Option.FromVal(svgWidth),
        HeightOpt: Option.FromVal(svgHeight)
        );
    public static HarbingerSvgBuilder From(string svgId, EmoVP viewBox, decimal? svgWidth = null, decimal? svgHeight = null) => new HarbingerSvgBuilder(
        SvgId: svgId,
        ViewBox: viewBox,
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

    public EmbSvg WithText(
        string text,
        EmoXY at,
        string? clss = null,
        HarColor? color = null,
        HarFont? font = null,
        EcoFontSize? fontSize = null
        ) => WithChildren(new EmoText(Text: text, StartPoint: at, CommonAttributes: AttCommon.Of(
            clasz: clss,
            style: EcoSpec.Of(
                stroke: color,
                fontFamily: font,
                fontSize: fontSize)
            )));
    public EmbSvg WithText(
        string text,
        EmoXY at,
        Func<EmbText, EmbText> builder
        ) => WithText(new EmbText(text, at).Pipe(builder).WithContext().Build());

    public EmbSvg WithText(EmoText text) => WithChildren(text);

    public override EmbSvg WithContext() => Self;
}

public record HarbingerSvgTextBuilder(string Text, EmoXY StartPoint) : HarbingerSvgElementBuilderBase<EmoText, HarbingerSvgTextBuilder>
{
    protected override EmbText Self => this;
    public override EmoText Build() => new EmoText(Text: Text, StartPoint: StartPoint, CommonAttributes: CommonAttributes);

    public override EmbText WithContext() => EmbContext.Current
        .Pipe(cont => WithFont(fontOpt: cont.FontFamily, fontSizeOpt: cont.FontSize, fontColorOpt: cont.FontColor));

}

public record HarbingerSvgTextPathBuilder(string Text, EmoTextPathPath Path) : HarbingerSvgElementBuilderBase<EmoTextPath, EmbTextPath>
{

    private EmoTextPathPath _currentPath = Path;
    protected override EmbTextPath Self => this;
    public override EmoTextPath Build() => new EmoTextPath(Text: Text, Path: _currentPath, CommonAttributes: CommonAttributes);

    public override EmbTextPath WithContext() => EmbContext.Current
        .Pipe(cont => WithStroke(cont.Stroke)
                     .WithFont(fontOpt: cont.FontFamily, fontSizeOpt: cont.FontSize, fontColorOpt: cont.FontColor)
        );


    public EmbTextPath WithPath(EmoRef reff)
    {
        _currentPath = reff;
        return Self;
    }
    public EmbTextPath WithPath(EmoXY startAt, Func<PcbStat, IPcbStatEnd> drawer)
    {
        var pathBuilder = PcbStats.StartAt(startAt);
        _currentPath = drawer(pathBuilder);
        return Self;
    }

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

    public override EmbPath WithContext() => EmbContext.Current
        .Pipe(cont => WithStroke(strokeOpt: cont.Stroke)
                     .WithFill(fillOpt: cont.Fill)
        );

}
public record HarbingerSvgGroupBuilder(params IEnumerable<EmoElem> InputChildren) : HarbingerSvgElementBuilderBase<HarbingerSvgGroupEmo, HarbingerSvgGroupBuilder>
{
    private readonly List<EmoElem> _children = InputChildren.ToList();
    public IReadOnlyCollection<EmoElem> Contained => _children.ToReadOnly(); 
    protected override HarbingerSvgGroupBuilder Self => this;
    public override HarbingerSvgGroupEmo Build() => new HarbingerSvgGroupEmo(_children.ToArray(), CommonAttributes: CommonAttributes);
    public EmbGroup With(params IEnumerable<EmoElem> elements) => WithChildren(elements);

    public override EmbGroup WithContext() => Self;

}
