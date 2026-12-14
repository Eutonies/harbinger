using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

using Harbinger.Domain.Util;

using ImageMagick;

namespace Harbinger.Domain.Model;

public record HarbingerColor(ushort Red, ushort Green, ushort Blue, ushort Alpha)
{

    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    public override string ToString() => $"rgba({Red}, {Green}, {Blue}, {Alpha.DivideByWithDecimals(256).ToString("F4", EnUs)})";

    public string ToHexString => $"#{Red.HexString}{Green.HexString}{Blue.HexString}{Alpha.HexString}";

    public virtual bool Equals(HarColor? oth) => oth?.Pipe(o => o.Red == Red && o.Green == Green && o.Blue == Blue) ?? false;
    public override int GetHashCode()
    {
        var returnee = (Red.GetHashCode() << 2) ^ (Green.GetHashCode() << 4) ^ (Blue.GetHashCode() << 5) ^ (Alpha.GetHashCode() << 6);
        return returnee;
    }


    public static HarColor operator |(HarColor fst, HarColor snd) => new HarColor(Red: fst.Red.Avg(snd.Red), Green: fst.Green.Avg(snd.Green), Blue: fst.Blue.Avg(snd.Blue), Alpha: fst.Alpha.Avg(snd.Alpha));
    public static HarColor operator -(HarColor fst, HarColor snd) => fst.With(snd, Subtract);
    public static HarColor operator +(HarColor fst, HarColor snd) => fst.With(snd, (f,s) => f + s);

    public static HarColor operator *(HarbingerColor col, decimal dec) => col.With(map: i => i.MultiplyAndConvert(dec));

    public static HarColor operator /(HarColor col, decimal dec) => col.With(map: i => (i.ToDecimal() * dec).ToUShort());


    private static int Subtract(ushort fst, ushort snd) => (fst - snd) switch
    {
        int und when und < 0 => -und,
        int oth => oth
    };

    public HarColor With(Func<ushort, ushort> map) => new HarColor(
        Red: Contain(map(Red)),
        Green: Contain(map(Green)),
        Blue: Contain(map(Blue)),
        Alpha: Contain(map(Alpha))
        );

    public HarColor With(HarColor oth, Func<ushort, ushort, int> map) => new HarColor(
        Red: Contain(map(Red, oth.Red)),
        Green: Contain(map(Green, oth.Green)),
        Blue: Contain(map(Blue, oth.Blue)),
        Alpha: Contain(map(Alpha, oth.Alpha))
        );

    private static ushort Contain(int i) => i switch
    {
        < 0 => 0,
        > 255 => 255,
        _ => (ushort)i
    };

}

public static class HarbingerColorExtensions
{

    public static HarColor AverageColorByWeight(this IEnumerable<(HarColor Color, decimal Weight)> input)
    {
        if (input.Empty())
            throw new ArgumentException("Cannot calulcate average on empty input");
        var totalWeight = input.Sum(_ => _.Weight);
        var summedColors = input
            .Select(_ => (
                Red: _.Color.Red * _.Weight,
                Green: _.Color.Green * _.Weight,
                Blue: _.Color.Blue * _.Weight,
                Alpha: _.Color.Alpha * _.Weight))
            .Pipe(coll => (
                Red: coll.Sum(_ => _.Red),
                Green: coll.Sum(_ => _.Green),
                Blue: coll.Sum(_ => _.Blue),
                Alpha: coll.Sum(_ => _.Alpha)
                ));
        var weighted = summedColors
            .Map(_ => (ushort) (_ / totalWeight).ToUInt());
        var returnee = new HarColor(Red: weighted.First, Green: weighted.Second, Blue: weighted.Third, Alpha: weighted.Fourth);
        return returnee;    
    }



    public static HarbingerColor ToHarbingerColor(this IMagickColor<ushort> col) => new HarbingerColor(
        Red: col.R.NormalizeMagickColorValue(), 
        Green: col.G.NormalizeMagickColorValue(), 
        Blue: col.B.NormalizeMagickColorValue(), 
        Alpha: col.A.NormalizeMagickColorValue());

    private const double UShortMaxD = ushort.MaxValue;
    private const double TwoFittySizD = 256;
    private static ushort NormalizeMagickColorValue(this ushort magshort) =>
        Convert.ToUInt16(Math.Round((magshort / UShortMaxD) * TwoFittySizD));

    public static HarbingerColor ToColor(this ushort[] arr) => arr.Length == 4 ? new HarbingerColor(arr[0], arr[1], arr[2], arr[3]) : new HarbingerColor(arr[0], arr[1], arr[2], 255);

    public static HarbingerColor AvgPix(this IEnumerable<HarbingerColor> input) => input
        .Cipe(
            _ => _.Any(),
            coll => new HarbingerColor(Red: coll.Avg(_ => _.Red), Green: coll.Avg(_ => _.Green), Blue: coll.Avg(_ => _.Blue), Alpha: coll.Avg(_ => _.Alpha))
        ) ?? new HarbingerColor(0, 0, 0, 0);


    public static HarbingerColor? ParseColor(this string inp) => inp.ParseRgbaColor() ?? inp.ParseRgbColor() ?? inp.ParseHexAColor() ?? inp.ParseHexColor();

    public static HarbingerColor? ParseRgbaColor(this string inp) => inp.ParseColor(RGBARegex, str =>
    {
        var splitted = str.Split(',')
            .Select(_ => _.Trim())
            .Where(_ => !string.IsNullOrWhiteSpace(_))
            .ToArray();
        if (splitted.Length != 4)
            return null;
        var cols = new ushort[4];
        for(var indx = 0; indx < cols.Length; indx++)
        {
            if (!ushort.TryParse(splitted[indx], out var psd))
                return null;
            cols[indx] = psd;
        }
        return cols.ToColor();
    });

    public static HarbingerColor? ParseRgbColor(this string inp) => inp.ParseColor(RGBRegex, str =>
    {
        var splitted = str.Split(',')
            .Select(_ => _.Trim())
            .Where(_ => !string.IsNullOrWhiteSpace(_))
            .ToArray();
        if (splitted.Length != 3)
            return null;
        var cols = new ushort[3];
        for (var indx = 0; indx < cols.Length; indx++)
        {
            if (!ushort.TryParse(splitted[indx], out var psd))
                return null;
            cols[indx] = psd;
        }
        return cols.ToColor();
    });

    public static HarbingerColor? ParseHexAColor(this string inp) => inp.ParseColor(HexARegex, str =>
    {
        if (str.Length != 8)
            return null;
        var cols = new ushort[4];
        for (var indx = 0; indx < cols.Length; indx++)
        {
            var substr = str.Substring(indx * 2, length: 2).ToUpper();
            if (!ushort.TryParse(substr, style: NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var psd))
                return null;
            cols[indx] = psd;
        }
        return cols.ToColor();
    });


    public static HarbingerColor? ParseHexColor(this string inp) => inp.ParseColor(HexRegex, str =>
    {
        if (str.Length != 6)
            return null;
        var cols = new ushort[3];
        for (var indx = 0; indx < cols.Length; indx++)
        {
            var substr = str.Substring(indx * 2, length: 2).ToUpper();
            if (!ushort.TryParse(substr, style: NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var psd))
                return null;
            cols[indx] = psd;
        }
        return cols.ToColor();
    });


    private static HarbingerColor? ParseColor(this string inp, Regex regex, Func<string, HarbingerColor?> mapper) 
    {
        var matches = regex.Matches(inp);
        var match = matches.FirstOrDefault();
        if (match == null || match.Groups.Count != 2)
            return null;
        var groupVal = match.Groups[1].Value;
        var returnee = mapper(groupVal);
        return returnee;
    }


    private static readonly Regex RGBARegex = new Regex(@"rgb\((\d+,\d+,\d+,\d+)\)", RegexOptions.IgnoreCase);
    private static readonly Regex RGBRegex = new Regex(@"rgb\((\d+,\d+,\d+)\)", RegexOptions.IgnoreCase);
    private static readonly Regex HexARegex = new Regex(@"#(\w{2}\w{2}\w{2}\w{2})");
    private static readonly Regex HexRegex = new Regex(@"#(\w{2}\w{2}\w{2})");

}
