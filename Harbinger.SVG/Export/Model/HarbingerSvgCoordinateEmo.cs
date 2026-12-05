using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Util;

namespace Harbinger.SVG.Export.Model;

public record HarbingerSvgCoordinateDecimalEmo(decimal XDecimal, decimal YDecimal, bool HasLongAncestry = false)
{



}
public record HarbingerSvgCoordinateLongEmo(long XLong, long YLong)
{



}

public union HarbingerSvgCoordinateEmo(HarbingerSvgCoordinateDecimalEmo, HarbingerSvgCoordinateLongEmo /*, HarbingerSvgCoordinateEmo */)
{
    public decimal X => Get(dec => dec.XDecimal, lo => lo.XLong.ToDecimal());
    public decimal Y => Get(dec => dec.YDecimal, lo => lo.YLong.ToDecimal());

    public bool IsInteger => Get(dec => false, lo => true);
    public bool IntegerAncestry => Get(_ => _.HasLongAncestry, _ => true);

    private TOut Get<TOut>(Func<EmoXYDec, TOut> decExt, Func<EmoXYLong, TOut> longExt) => this switch
    {
        EmoXYDec de => decExt(de),
        EmoXYLong lo => longExt(lo) /*,
        EmoXY underly => underly.Get(decExt, longExt)*/
    };
    private Option<TOut> GetOption<TOut>(Func<EmoXYDec, Option<TOut>> decExt, Func<EmoXYLong, Option<TOut>> longExt) => this switch
    {
        EmoXYDec de => decExt(de),
        EmoXYLong lo => longExt(lo) /*,
        EmoXY underly => underly.GetOption(decExt, longExt) */
    };


    public static EmoXY operator +(EmoXY fst, EmoXY snd) => Operate(fst, snd, (f, s) => f + s, (f, s) => f + s);
    public static EmoXY operator -(EmoXY fst, EmoXY snd) => Operate(fst, snd, (f, s) => f + s, (f, s) => f + s);
    public static EmoXY operator *(EmoXY fst, long snd) => Operate(fst, snd, (f, s) =>  f * s.ToDecimal(), (f, s) => s.MultiplyAndConvert(f));
    public static EmoXY operator *(EmoXY fst, decimal snd) => Operate(fst, snd, (f, s) => f * s, (f, s) => (s * f).ToLong());
    public static EmoXY operator /(EmoXY fst, long snd) => Operate(fst, snd, (f, s) => f / s.ToDecimal(), (f, s) => (f / s.ToDecimal()).ToLong());
    public static EmoXY operator /(EmoXY fst, decimal snd) => Operate(fst, snd, (f, s) => f / s, (f, s) => (f / s).ToLong());


    private static EmoXY Operate(EmoXY fst, EmoXY snd, Func<decimal, decimal, decimal> op, Func<long, long, long> opLong) => (fst, snd) switch
    {
        (EmoXYLong fstL, EmoXYLong sndL) => new EmoXYLong(opLong(fstL.XLong,sndL.XLong), opLong(fstL.YLong, sndL.YLong)),
        (EmoXYDec fstD, EmoXYDec sndD) => new EmoXYDec(op(fstD.XDecimal,sndD.XDecimal), op(fstD.YDecimal,sndD.YDecimal), HasLongAncestry: fstD.HasLongAncestry || sndD.HasLongAncestry),
        (EmoXYDec dec, EmoXYLong lo) => new EmoXYDec(op(dec.XDecimal, lo.XLong.ToDecimal()), op(dec.YDecimal, lo.YLong.ToDecimal()), HasLongAncestry: true),
        (EmoXYLong lo, EmoXYDec dec) => new EmoXYDec(op(dec.XDecimal, lo.XLong.ToDecimal()), op(dec.YDecimal, lo.YLong.ToDecimal()), HasLongAncestry: true)/*,
        (EmoXY fs, EmoXY sn) => new EmoXYDec(fs.X + sn.X, fs.Y + sn.Y, HasLongAncestry: fs.IntegerAncestry || snd.IntegerAncestry) ,
        (EmoXY fs, EmoXYLong lo) => new EmoXYDec(fs.X + lo.XLong.ToDecimal(), fs.Y + lo.YLong.ToDecimal(), HasLongAncestry: true),
        (EmoXY fs, EmoXYDec dec) => new EmoXYDec(fs.X + dec.XDecimal, fs.Y + dec.YDecimal, HasLongAncestry: fs.IntegerAncestry || dec.HasLongAncestry),
        (EmoXYLong lo, EmoXY sn) => new EmoXYDec(sn.X + lo.XLong.ToDecimal(), sn.Y + lo.YLong.ToDecimal(), HasLongAncestry: true),
        (EmoXYDec dec, EmoXY sn) => new EmoXYDec(sn.X + dec.XDecimal, sn.Y + dec.YDecimal, HasLongAncestry: sn.IntegerAncestry || dec.HasLongAncestry),*/
    };

    private static EmoXY Operate(EmoXY xy, long scalar, Func<decimal, long, decimal> op, Func<long, long, long> opLong) => xy switch
    {
        EmoXYLong lo => new EmoXYLong(XLong: opLong(lo.XLong, scalar), YLong: opLong(lo.YLong, scalar)),
        EmoXYDec de => new EmoXYDec(XDecimal: op(de.XDecimal, scalar), YDecimal: op(de.YDecimal, scalar), HasLongAncestry: de.HasLongAncestry)
    };

    private static EmoXY Operate(EmoXY xy, decimal scalar, Func<decimal, decimal, decimal> op, Func<long, decimal, long> opLong) => xy switch
    {
        EmoXYLong lo => new EmoXYLong(XLong: opLong(lo.XLong, scalar), YLong: opLong(lo.YLong, scalar)),
        EmoXYDec de => new EmoXYDec(XDecimal: op(de.XDecimal, scalar), YDecimal: op(de.YDecimal, scalar), HasLongAncestry: de.HasLongAncestry)
    };


}

