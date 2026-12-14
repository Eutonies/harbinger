using Harbinger.Domain;
using Harbinger.Domain.Display;
using Harbinger.Domain.Util;
using Harbinger.UI.Persistence.Strip;

namespace Harbinger.UI.Pages.Upload;

public partial record UploadSessionVmo(
    Func<Task> UiUpdateTask,
    IServiceScopeFactory ScopeFactory
    )
{
    public Task UpdateUiAsync() => UiUpdateTask();
    public void UpdateUi() => _ = UiUpdateTask();

    public async Task Init()
    {
        await InitAvailableFonts();
    }

    private Option<string> _stripError = Option.None<string>();
    public Option<string> StripError => _stripError;
    private Option<byte[]> _unrealizedImageData = Option.None<byte[]>();
    private Option<HarStrip> _unrealizedStripData = Option.None<HarStrip>();
    private Option<StripAggregation> _stripAggregation = Option.None<StripAggregation>();

    public Option<HarStripCol> ColoredStrip => _stripAggregation.Map(_ => _.Strip);

    public Option<HarIm> Image => _stripAggregation.Map(_ => _.Image);
    public Option<byte[]> ImageData => _stripAggregation.Map(_ => _.Bytes);

    public void UpdateImageData(byte[] data)
    {
        _unrealizedImageData = Option.Some(data);
        foreach(var agg in _stripAggregation)
        {
            if (agg.BytesEqual(data))
                return;
        }
        UpdateAggregation(bytes: data);
    }

    public Task ReadFrameDataAndUpdate() => Task.Run(async () =>
    {
        var strip = HarbingerStripSmoExtensions.PlayStrip;
        _unrealizedStripData = Option.Some(strip);
        UpdateAggregation(bytes: null, strip: strip);
    });


    private void UpdateAggregation(byte[]? bytes, HarStrip? strip = null)
    {
        var byts = Option.From(bytes)
            .Or(() => _stripAggregation.Map(_ => _.Bytes))
            .Or(() => _unrealizedImageData);
        var str = Option.From(strip)
            .Or(() => _stripAggregation.Map(_ => _.InputStrip))
            .Or(() => _unrealizedStripData);
        foreach(var bts in byts)
            foreach(var st in str)
            {
                _stripAggregation = StripAggregation.From(bts, st, out var errorMessage);
                if (errorMessage != null)
                    Console.WriteLine($"While updating strip/image aggregation: {errorMessage}");
                _stripError = Option.From(errorMessage);
                _unrealizedImageData = Option.None<byte[]>();
                _unrealizedStripData = Option.None<HarStrip>();
                UpdateUi();
            }
    }


    private record StripAggregation(byte[] Bytes, HarIm Image, HarStripCol Strip, HarStrip InputStrip)
    {
        public static Option<StripAggregation> From(byte[] bytes, HarStrip strip, out string? errorMessage)
        {
            var imageOpt = ImageReader.ReadImage(bytes, out errorMessage);
            if (imageOpt.IsNone)
                return Option.None<StripAggregation>();
            var image = imageOpt.Get;
            var colStrip = strip.CalculateColoredStrip(image);
            var returnee = new StripAggregation(bytes, Image: image, Strip: colStrip, InputStrip: strip);
            errorMessage = null;
            return Option.Some(returnee);
        }

        public bool BytesEqual(byte[] otherBytes) => Bytes.SequenceEqual(otherBytes);


    }


}

