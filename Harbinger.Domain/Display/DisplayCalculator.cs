using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Model;
using Harbinger.Domain.Reach;
using Harbinger.Domain.Util;

namespace Harbinger.Domain.Display;

public static class DisplayCalculator
{

    private static readonly HarColor Background = new HarColor(0, 0, 0, 0); // Fully transparent blackness

    public static HarStripCol CalculateColoredStrip(this HarStrip strip, HarIm image)
    {

        var dimensions = Dimensions.From(strip, image);
        var (scaledStrip, scaledImage) = MatchScale(strip, image, dimensions);
        dimensions = Dimensions.From(scaledStrip, scaledImage);
        var adjustments = ShiftStripToCenter(scaledStrip, scaledImage, dimensions);
        var (adjustedStrip, adjustedImage) = adjustments
            .Pipe(adj => (adj.AdjustedStrip, adj.AdjustedImage));
        var reaches = adjustedStrip.CalculateReach().Boxes
            .OrderBy(_ => _.MinX)
            .ThenBy(_ => _.MinY)
            .ToArray();

        PrintImageAndStripFacts(adjustedStrip, image);

        var lastFoundReach = Option.None<ReachBox>();
        var sortedImagePixels = adjustedImage
            .OrderBy(_ => _.Coordinate.X)
            .ThenBy(_ => _.Coordinate.Y);
        var pixelsCount = adjustedImage.Count().ToDecimal();
        var foundCount = 0;
        pixit:foreach (var (imPix, indx) in adjustedImage.ZipWithIndex())
        {
            foreach (var reused in lastFoundReach)
            {
                if (reused.ContainsCoordinate(imPix.Coordinate))
                {
                    reused.Add(imPix.Coordinate, imPix.Color);
                    continue pixit;
                }
                if (reused.MaxX < imPix.Coordinate.X)
                {
                    var reachCountBefore = reaches.Length;
                    reaches = reaches
                        .Where(_ => _.MaxX > imPix.Coordinate.X)
                        .ToArray();
                    var reachCountAfter = reaches.Length;
                    var progress = indx.ToDecimal() / pixelsCount * 100m;
                    if(reachCountAfter != reachCountBefore)
                        Console.WriteLine($"Dumped {reachCountBefore - reachCountAfter} reaches. Progress: {progress.ToString("N2")}%");
                }

            }
            var relReach = reaches.FirstOption(_ => _.ContainsCoordinate(imPix.Coordinate));
            foreach (var reach in relReach)
            {
                lastFoundReach = relReach;
                reach.Add(imPix.Coordinate, imPix.Color);
                foundCount += 1;
                if (foundCount % 1000 == 0)
                    Console.WriteLine($"Found: {foundCount}");
            }
        }
        var coloredLinks = reaches
            .Select(_ => _.ToColorLink())
            .ToArray();

        var returnee = new HarStripCol(coloredLinks);
        return returnee;

    }

    private static void PrintImageAndStripFacts(HarStrip strip, HarIm image)
    {
        var stripImplicitExt = strip.ExtremesFromContained();
        var stripFrameExt = strip.Frame.Extremes();
        var imageExt = image.ExtremesFromContained();
        var (strImpLeftTop, strImpRightTop, strImpLeftBottom, strImpRightBottom) = stripImplicitExt
            .Pipe(ext => (ext.TopLeft, ext.TopRight, ext.BottomLeft, ext.BottomRight));
        var (strFramLeftTop, strFramRightTop, strFramLeftBottom, strFramRightBottom) = stripFrameExt
            .Pipe(ext => (ext.TopLeft, ext.TopRight, ext.BottomLeft, ext.BottomRight));
        var (imLeftTop, imRightTop, imLeftBottom, imRightBottom) = imageExt
            .Pipe(ext => (ext.TopLeft, ext.TopRight, ext.BottomLeft, ext.BottomRight));



        Console.WriteLine($"Strip extremes by contained: {strImpLeftTop} ------- {strImpRightTop}");
        Console.WriteLine($"                                  |                                   |       ");
        Console.WriteLine($"                             {strImpLeftBottom} ------- {strImpRightBottom}");

        Console.WriteLine($"Strip extremes by frame:      {strFramLeftTop} ------- {strFramRightTop}");
        Console.WriteLine($"                                  |                                   |       ");
        Console.WriteLine($"                             {strFramLeftBottom} ------- {strFramRightBottom}");

        Console.WriteLine($"Image extremes:              {imLeftTop} ------- {imRightTop}");
        Console.WriteLine($"                                  |                                   |       ");
        Console.WriteLine($"                             {imLeftBottom} ------- {imRightBottom}");


        var (impWidth, impHeight) = stripImplicitExt.Pipe(ext => (ext.WidthByExtremes, ext.HeightByExtremes));
        var (framWidth, framHeight) = stripFrameExt.Pipe(ext => (ext.WidthByExtremes, ext.HeightByExtremes));
        var (imWidth, imHeight) = imageExt.Pipe(ext => (ext.WidthByExtremes, ext.HeightByExtremes));
        Console.WriteLine($"Extremes measurements:");
        Console.WriteLine($"  Strip by implicit: width: {impWidth}, height: {impHeight}, area: {impWidth * impHeight}");
        Console.WriteLine($"  Strip by frame:    width: {framWidth}, height: {framHeight}, area: {framWidth * framHeight}");
        Console.WriteLine($"  Image:             width: {imWidth}, height: {imHeight}, area: {imWidth * imHeight}");


        var tessum = "";


    }


    private static XYAdjusted ShiftStripToCenter(this HarStrip strip, HarIm image, Dimensions dims)
    {
        var objectToAdjust = Option.From(Dimension.Strip)
            .Where(_ => dims.LongestSide.Object == Dimension.Image)
            .OrElse(Dimension.Image);
        var sideToAdjust = Option.From(Dimension.Width)
            .Where(_ => dims.LongestSide.Orientation == Dimension.Width)
            .OrElse(Dimension.Height);
        var longestSides = dims.OrientationWithLongestSide; // for instance [Strip.Width, Image.Width] or [Image.Height, Strip.Height]
        var lengthDifference = longestSides[0].Length - longestSides[1].Length;
        var adjustmentByLength = lengthDifference / 2m; // We want it center
        var (smol, lars) = dims.SortSmallLarge(strip, image);
        var (topLeftSmol, topLeftLars) = (smol.TopLeft, lars.TopLeft);
        var adjustmentVector = topLeftLars - topLeftSmol;
        var returnee = new XYAdjusted(
            UnadjustStrip: strip,
            UnadjustedImage: image,
            AdjustmentVectorStrip: Option.From(adjustmentVector).Where(_ => objectToAdjust == Dimension.Strip),
            AdjustmentVectorImage: Option.From(adjustmentVector).Where(_ => objectToAdjust == Dimension.Image)
        );
        return returnee;

    }

    private static ScaleMatched MatchScale(this HarStrip strip, HarIm image, Dimensions dims)
    {
        if (dims.StripHasLargestSide)
            return strip.MatchScaleByStrip(image, dims);
        return strip.MatchScaleByImage(image, dims);
    }
    private static ScaleMatched MatchScaleByStrip(this HarStrip strip, HarIm image, Dimensions dims)
    {
        var adjFact = dims.AdjustmentFactorByStrip;
        var returnee = new ScaleMatched(Strip: strip, Image: image * adjFact);
        return returnee;
    }
    private static ScaleMatched MatchScaleByImage(this HarStrip strip, HarIm image, Dimensions dims)
    {
        var adjFact = dims.AdjustmentFactorByImage;

        var newFrame = strip.Frame * adjFact;
        var frameMapping = newFrame / strip.Frame;
        var newLinks = strip.Links
            .Select(_ => frameMapping[_])
            .ToReadOnly();
        var newStrip = new HarStrip(newFrame, newLinks);
        var returnee = new ScaleMatched(newStrip, image);
        return returnee;
    }

    private enum Dimension
    {
        Width = 0b0001,
        Height = 0b0010,
        Strip = 0b0100,
        StripWidth = 0b0101,
        StripHeight = 0b0110,
        Image = 0b1000,
        ImageWidth = 0b1001,
        ImageHeight = 0b1010
    };


    private record DimensionLength(Dimension Dimension, decimal Length)
    {
        public readonly Dimension Object = SharesTraits(Dimension, Dimension.Strip) ? Dimension.Strip : Dimension.Image;

        public readonly Dimension Orientation = SharesTraits(Dimension, Dimension.Width) ? Dimension.Width : Dimension.Height;
        private static bool SharesTraits(Dimension fst, Dimension snd) =>
            (((int)fst) & ((int)snd)) > 0;
    }

    private record Dimensions(decimal StripWidth, decimal StripHeight, decimal ImageWidth, decimal ImageHeight)
    {
        public (IExtremed Smol, IExtremed Lars) SortSmallLarge(HarStrip strip, HarIm im) => StripHasLargestSide ?
            (im, strip) : (strip, im);

        public static Dimensions From(HarStrip strip, HarIm image) => new Dimensions(
            StripWidth: strip.Frame.WidthDecimal,
            StripHeight: strip.Frame.HeightDecimal,
            ImageWidth: image.WidthInPixels.ToDecimal(),
            ImageHeight: image.HeightInPixels.ToDecimal()
            );

        private static DimensionLength Len(Dimension dim, decimal len) => new DimensionLength(dim, len);
        private readonly List<DimensionLength> DimensionLengths = new List<DimensionLength> 
            {
                Len(Dimension.StripWidth, StripWidth),
                Len(Dimension.StripHeight, StripHeight),
                Len(Dimension.ImageWidth, ImageWidth),
                Len(Dimension.ImageHeight, ImageHeight)
            }.OrderByDescending(_ => _.Length)
             .ThenBy(_ => (int) _.Dimension)
             .ToList();

        private DimensionLength? _longestSide;
        public DimensionLength LongestSide => _longestSide ??= DimensionLengths.First();

        private bool? _stripIsLargest;
        public bool StripHasLargestSide => _stripIsLargest ??= LongestSide
            .Pipe(side => side.Object == Dimension.Strip);

        public DimensionLength[] OrientationWithLongestSide => new DimensionLength[]
        {
            LongestSide,
            DimensionLengths.First(_ => _.Orientation == LongestSide.Orientation && _.Dimension != LongestSide.Dimension)
        };

        private DimensionLength[]? _orderedStripSides;
        public DimensionLength[] OrderedStripSides => _orderedStripSides ??= OrderedSidesOf(Dimension.Strip);
        private DimensionLength[]? _orderedImageSides;
        public DimensionLength[] OrderedImageSides => _orderedImageSides ??= OrderedSidesOf(Dimension.Image);

        private DimensionLength[] OrderedSidesOf(Dimension dim) => DimensionLengths
            .Where(_ => _.Object == dim)
            .ToArray();


        public decimal AdjustmentFactorByStrip => AdjustmentFactorBy(StripWidth, StripHeight, ImageWidth, ImageHeight);
        public decimal AdjustmentFactorByImage => AdjustmentFactorBy(ImageWidth, ImageHeight, StripWidth, StripHeight);

        /// <summary>
        /// We need to adjust to the shortest side to avoid distortion and/or pixels falling outside of frame (cannot work out which in my head)
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="othWidth"></param>
        /// <param name="othHeight"></param>
        /// <returns></returns>
        private decimal AdjustmentFactorBy(decimal width, decimal height, decimal othWidth, decimal othHeight) =>
            decimal.Max(width / othWidth, height / othHeight);
    }

    private record CalculationPixel(XY Coordinate, HarStripLink Link, int Closeness, bool IsInnerCirkel, bool IsOuterCirkel)
    {
        public Option<HarColor> Color { get; set; } = Option.None<HarColor>();
    }

    private record CalculationPixelGroup(HarStripLink Link, IReadOnlyCollection<CalculationPixel> Pixels)
    {

        public HarStripColLnk ToColoredLink() => new HarbingerColoredStripLink(
            LED: new HarLEDCol(Coordinate: Link.Coordinate, Color: Color.OrElse(Background)),
            Index: Link.LEDIndex
        );

        private Option<HarColor>? _color;
        public Option<HarColor> Color => _color ??= CalculateColor();

        private Option<HarColor> CalculateColor()
        {
            var withColors = Pixels
                .Where(_ => _.Color.HasValue)
                .ToArray();
            if (withColors.Empty())
                return Option.None<HarColor>();
            var maxCloseness = withColors.Max(_ => _.Closeness);
            if (maxCloseness == 0)
                return withColors.First().Color;
            var withWeights = withColors
                .Select(_ => (Color: _.Color.Get, Weight: ClosenessWeight(_.Closeness, maxCloseness)))
                .ToArray();
            var returnee = withWeights.AverageColorByWeight();
            return Option.Some(returnee);
        }

        private static decimal ClosenessWeight(int closeness, int maxCloseness) => closeness == maxCloseness ? 
            0.00291m : 
            maxCloseness.ToDecimal()
                .Pipe(maxClo => (maxClo - closeness.ToDecimal()) / maxClo);
    }

    private record ScaleMatched(HarStrip Strip, HarIm Image);
    private record XYAdjusted(HarStrip UnadjustStrip, HarIm UnadjustedImage, Option<XY> AdjustmentVectorStrip, Option<XY> AdjustmentVectorImage)
    {
        private HarStrip? _adjustedStrip;
        public HarStrip AdjustedStrip => _adjustedStrip ??= AdjustmentVectorStrip
            .Map(UnadjustStrip.ShiftBy).OrElse(UnadjustStrip);

        private HarIm? _adjustedImage;
        public HarIm AdjustedImage => _adjustedImage ??= AdjustmentVectorImage.
            Map(UnadjustedImage.ShiftBy).OrElse(UnadjustedImage);
    }



}
