using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

using Harbinger.Domain.Model;
using Harbinger.Domain.Util;

namespace Harbinger.Domain.Reach;

public record ReachBox(HarStripLink Link, int MinX, int MinY, int MaxX, int MaxY) : IExtremed
{
    private static readonly HarColor Transparent = new HarColor(0, 0, 0, 0);

    private XYExt? _ext;
    private XYExt Ext => _ext ??= this.Extremes();

    private decimal? _maxDistance;
    public decimal MaxDistance => _maxDistance ??= new List<XY>
    {
        Ext.TopLeft, Ext.TopRight, Ext.BottomLeft, Ext.BottomRight
    }.Select(_ => _.DistanceTo(Link.Coordinate))
     .Max();

    private decimal? _halfMaxDistance;
    private decimal HalfMaxDistance => _halfMaxDistance ??= MaxDistance / 2;
    private decimal? _quaterMaxDistance;
    private decimal QuaterMaxDistance => _quaterMaxDistance ??= MaxDistance / 4;

    public decimal Distance(XY xy) => Link.Coordinate.DistanceTo(xy);

    public decimal ClosenessWeight(XY xy) => Distance(xy) switch
    {
        decimal dec when dec <= QuaterMaxDistance => (MaxDistance - dec) / MaxDistance,
        decimal dec when dec <= HalfMaxDistance => (MaxDistance - dec) / (MaxDistance * 2) ,
        decimal dec => (MaxDistance - dec) / (MaxDistance * 4)
    }; 

    private readonly Dictionary<HarColor, VoteData> _voting = new Dictionary<HarbingerColor, VoteData>();


    public void Add(XY coordinate, HarColor color)
    {
        var weight = ClosenessWeight(coordinate);
        if (!_voting.TryGetValue(color, out var votes))
            _voting[color] = votes = new VoteData();
        votes[1] = weight;
    }

    private record VoteData
    {
        public int Count { get; set; }
        public decimal Weight { get; set; }
        public decimal this[int count]
        {
            set
            {
                Weight += value;
                Count += count;
            }
        }
    }

    private HarColor CompileColor()
    {
        if (_voting.Empty())
            return Transparent;
        var byVotes = _voting
            .Select(_ => (Color: _.Key, Votes: _.Value))
            .OrderByDescending(_ => _.Votes.Count)
            .ThenByDescending(_ => _.Votes.Weight);
        var totalVotes = byVotes.Sum(_ => _.Votes.Count);
        var returnee = Transparent;
        foreach(var carCldr in byVotes.ToCarCldr())
        {
            var (winner, rest) = carCldr;
            returnee = winner.Color; 
            foreach (var res in rest)
                returnee = returnee + (res.Color * (res.Votes.Weight / totalVotes.ToDecimal()));
        }
        _voting.Clear();
        return returnee;

    }

    private HarColor? _color;
    public HarColor ToColor() => _color ??= CompileColor();

    public HarStripColLnk ToColorLink() => new HarStripColLnk(
        LED: new HarLEDCol(Coordinate: Link.Coordinate, Color: ToColor()),
        Index: Link.LEDIndex,
        Frame: Ext.Frame(),
        ColumnIndex: Link.ColumnIndex,
        IsTurn: Link is HarStripLinkTurn
        );

    public ReachBox With(int? minX = null, int? minY = null, int? maxX = null, int? maxY = null) => new ReachBox(
        Link: Link,
        MinX: minX ?? MinX,
        MinY: minY ?? MinY,
        MaxX: maxX ?? MaxX,
        MaxY: maxY ?? MaxY

       );

    private const int ToStringIndentLength = 6;
    private static readonly string ToStringIndent = ToStringIndentLength.ToSpaces();
    private const int ToStringTopBottomLength = 8;
    private static readonly string ToStringCenterSpaces = ToStringTopBottomLength.ToSpaces();

    private static readonly string ToStringTopBottomLine = $"{ToStringTopBottomLength.Repeat("-")}";
    public override string ToString()
    {
        var frame = Ext.Frame();
        var sb = new StringBuilder();
        sb.Append($"Reach Box XYExt: tl({frame.TopLeft}), tr({frame.TopRight}), bl({frame.BottomLeft}), br({frame.BottomRight})\n");
        sb.Append($"  input:              MinX:{MinX}, MinY: {MinY}, MaxX: {MaxX}, MaxY: {MaxY}\n");
        sb.Append($"  XYExt:              MinX:{Ext.MinX}, MinY: {Ext.MinY}, MaxX: {Ext.MaxX}, MaxY: {Ext.MaxY}\n");
        sb.Append($"{(ToStringIndentLength + ToStringTopBottomLength / 2 - 1).ToSpaces()} {MinY} {(ToStringTopBottomLength / 2).ToSpaces()}   \n");
        sb.Append($"{ToStringIndent} {ToStringTopBottomLine}   \n");
        sb.Append($"{ToStringIndent}| {ToStringCenterSpaces} |  \n");
        sb.Append($"{(ToStringIndentLength - MinX.ToString().Length).ToSpaces()}{MinX}| {ToStringCenterSpaces} | {MaxX}\n");
        sb.Append($"{ToStringIndent}| {ToStringCenterSpaces} |  \n");
        sb.Append($"{ToStringIndent} {ToStringTopBottomLine}   \n");
        sb.Append($"{(ToStringIndentLength + ToStringTopBottomLength / 2 - 1).ToSpaces()} {MaxY} {(ToStringTopBottomLength / 2).ToSpaces()}   \n");
        return sb.ToString();
    }



}
