using System;
using System.Collections.Generic;
using System.Text;

using Harbinger.Domain.Model;
using Harbinger.Domain.Util;

using ImageMagick;

namespace Harbinger.Domain;

public static class ImageReader
{
    private static IReadOnlyCollection<string> _fileNames = [SampleImages.Jpg, SampleImages.Png, SampleImages.WebP, SampleImages.Svg];


    private static readonly IReadOnlySet<PixelChannel> RequiredChannels = new List<PixelChannel>
    {
        PixelChannel.Red, 
        PixelChannel.Blue, 
        PixelChannel.Green
    }.ToHashSet();

    public static Option<HarIm> ReadImage(out string? errorMessage)
    {
        foreach(var fileName in _fileNames)
        {
            try
            {
                using var image = new MagickImage(fileName);
                var channels = image.Channels;
                if(channels.Intersect(RequiredChannels).Count() < 3)
                {
                    errorMessage = "Sorry, we only be understanding the RGBs of images";
                    return Option.None<HarIm>();
                }
                var hasAlpha = channels.Contains(PixelChannel.Alpha);
                var (width, height) = (image.Width, image.Height);
                var pixels = image.GetPixels();
                var retPixels = new List<HarImPix>();
                foreach(var pix in pixels)
                {
                    var color = pix.ToColor()!.ToHarbingerColor();
                    var harPix = new HarImPix(Coordinate: pix.CoordinateOf(), color);
                    retPixels.Add(harPix);
                }
                errorMessage = null;
                var returnee = new HarIm(WidthInPixels: width, HeightInPixels: height, Pixels: retPixels);
                return Option.Some(returnee);

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                errorMessage = ex.Message;
                return Option.None<HarIm>();
            }
        }
        errorMessage = null;
        return Option.None<HarIm>();


    }
    private static XY CoordinateOf(this IPixel<ushort> pix) => new XY(X: pix.X, Y: pix.Y);




}
