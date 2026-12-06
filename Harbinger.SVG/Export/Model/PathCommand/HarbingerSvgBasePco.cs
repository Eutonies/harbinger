using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model.PathCommand;


public abstract record HarbingerSvgBasePco(EmoXY CoordinateBefore, string Symbol, bool IsRelative) : Pco
{
    private static readonly object _idLock = new { };
    private static long _currentId = 0L;
    protected static long NextId()
    {
        lock (_idLock)
            return _currentId += 1;
    }
    private readonly long _id = NextId();
    public long Id => _id;

    public string ShapeCommandSymbol => ShapeCommandSymbolRelative.Cipe(_ => IsRelative) ?? ShapeCommandSymbolAbsolute;

    public virtual string ShapeCommandSymbolAbsolute => Symbol.ToUpper();
    public virtual string ShapeCommandSymbolRelative => Symbol.ToLower();

    protected abstract EmoXY[] CommandCoordinates { get; }


    private EmoXY? _coodinateAfter;
    public EmoXY CoordinateAfter => _coodinateAfter ??= CalculateAfter();

    private string? _asCommandString;
    public string AsCommandString => _asCommandString ??=CalculateCommandString();

    protected virtual string CalculateCommandString() => $"{ShapeCommandSymbol} {CommandCoordinates.Select(_ => _.PcoString).MakeString(", ")}";


    protected virtual EmoXY CalculateAfter()
    {
        if (IsRelative)
        {
            var returnee = CoordinateBefore;
            foreach (var xy in CommandCoordinates)
                returnee += xy;
            return returnee;
        }
        else
            return CommandCoordinates.Last();

    }

}






