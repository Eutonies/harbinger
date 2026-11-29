using System.Text.Json;

using Harbinger.Domain.Util;

namespace Harbinger.UI.Persistence.Strip;

public record HarbingerStripSmo(
    int FrameMinX,
    int FrameMinY,
    int FrameMaxX,
    int FrameMaxY,
    IReadOnlyCollection<HarbingerStripColumnLinkSmo> Columns,
    IReadOnlyCollection<HarbingerStripTurnLinkSmo> Turns
    )
{


}



public static class HarbingerStripSmoExtensions
{

    private static readonly JsonSerializerOptions _jsonOpts = new JsonSerializerOptions { WriteIndented = true };
    public static HarStrip ToDomain(this HarbingerStripSmo strip) => new HarStrip(
        Frame: new HarFram(MinX: strip.FrameMinX, MinY: strip.FrameMinY, MaxX: strip.FrameMaxX, MaxY: strip.FrameMaxY),
        Links: strip.Columns
            .Select(_ => _.ToDomain() as HarStripLink)
            .Concat(strip.Turns
                .Select(_ => _.ToDomain())
            ).OrderBy(_ => _.LEDIndex)
        .ToArray()
        );

    public static HarbingerStripSmo ToSMO(this HarStrip strip) => strip.Frame
        .Pipe(fr => new HarbingerStripSmo(
            FrameMinX: fr.MinX,
            FrameMinY: fr.MinY,
            FrameMaxX: fr.MaxX,
            FrameMaxY: fr.MaxY,
            Columns: strip.Links
                .OfType<HarStripLinkCol>()
                .Select(_ => _.ToSMO())
                .ToArray(),
            Turns: strip.Links
                .OfType<HarStripLinkTurn>()
                .Select(_ => _.ToSMO())
                .ToArray()
        ));

    public static HarStrip? _playStrip;

    public static HarStrip PlayStrip => _playStrip ??= LoadPlayStrip();

    private static HarStrip LoadPlayStrip()
    {
        var file = PersistenceConstants.PlayStripFile;
        var exists = File.Exists(file);
        var jsonString = File.ReadAllText(file);
        var deserialized = JsonSerializer.Deserialize<HarbingerStripSmo>(jsonString, _jsonOpts)!;
        var returnee = deserialized.ToDomain();
        return returnee;
    }

    public static Option<string> SavedStripFile => Option.Some(PersistenceConstants.StripFile)
            .Where(File.Exists)
            .Map(File.ReadAllText);

    private static Option<int>? _savedStripHash;
    public static Option<int> SavedStripHash => _savedStripHash ??= SavedStripFile
        .MapVal(_ => _.ToStringId().GetHashCode());

    public static void SaveStrip(this HarStrip strip)
    {
        var jsonOpt = strip.ToSMO()
            .ToOpt()
            .Map(smo => JsonSerializer.Serialize(smo, _jsonOpts));
        foreach(var json in jsonOpt)
        {
            var newHashCode = json.HarbingerHashCode();
            foreach (var oldJsHash in SavedStripHash)
                if (oldJsHash == newHashCode)
                    return;
            File.WriteAllText(PersistenceConstants.StripFile, json);
            _savedStripHash = null;
        }
    }
    public static string ToJson(this HarStrip strp) => strp
        .ToSMO()
        .ToJson();
    public static string ToJson(this HarbingerStripSmo smo) => JsonSerializer.Serialize(smo, _jsonOpts);
    public static int HarbingerHashCode(this HarStrip str) => str.ToJson().HarbingerHashCode();
    public static int HarbingerHashCode(this HarbingerStripSmo smo) => smo.ToJson().HarbingerHashCode();
    public static int HarbingerHashCode(this string str) => str.ToStringId().GetHashCode();
}


