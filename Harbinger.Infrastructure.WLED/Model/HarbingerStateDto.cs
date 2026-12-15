using System.Text.Json.Serialization;

namespace Harbinger.Infrastructure.WLED.Model;

/// <summary>
/// The current state of the light
/// </summary>
internal partial class HarbingerStateDto
{


    /// <summary>
    /// On/Off state of the light. You can also use "t" instead of true or false to toggle.
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("on")]
    public bool IsOn { get; set; }


    /// <summary>
    /// Brightness of the light. If on is false, contains last brightness when light was on (aka brightness when on is set to true). Setting bri to 0 is supported but it is recommended to use the range 1-255 and use on: false to turn off. The state response will never have the value 0 for bri.
    /// Supplied type hint: 0 to 255
    /// </summary>
    [JsonPropertyName("bri")]
    public byte Brightness { get; set; }


    /// <summary>
    /// Duration of the crossfade between different colors/brightness levels. One unit is 100ms, so a value of 4 results in a transition of 400ms. Max transition time is 65 seconds = 65535 milliseconds.
    /// Supplied type hint: 0 to 65535
    /// </summary>
    [JsonPropertyName("transition")]
    public uint CrossfadeDurationIn100Millis { get; set; }


    /// <summary>
    /// Similar to transition, but applies to just the current API call. Not included in state response. Max transition time is 65 seconds.
    /// Supplied type hint: 0 to 65535
    /// </summary>
    [JsonPropertyName("tt")]
    public uint TransitionTimeMillisCurrentCall { get; set; }


    /// <summary>
    /// ID of currently set preset. 1~17~ can be used to iterate through presets 1-17, or 4~10r to select random preset between presets 4 and 10 (inclusive).
    /// Supplied type hint: -1 to 250
    /// </summary>
    [JsonPropertyName("ps")]
    public int PresetIdCurrent { get; set; }


    /// <summary>
    /// Save current light config (state) to specified preset slot. Not included in state response.
    /// Supplied type hint: 1 to 250
    /// </summary>
    [JsonPropertyName("psave")]
    public uint SaveToPresetSlot { get; set; }


    /// <summary>
    /// Used with psave. Save segment bounds (start & stop).
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("sb")]
    public bool SaveSegmentBounds { get; set; }


    /// <summary>
    /// Used with psave. Save brightness.
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("ib")]
    public bool SaveBrightness { get; set; }


    /// <summary>
    /// Used with psave. Save selected segments.
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("sc")]
    public bool SaveSelectedSegments { get; set; }


    /// <summary>
    /// ID of currently set playlist. (read-only)
    /// Supplied type hint: -1 to 250
    /// </summary>
    [JsonPropertyName("pl")]
    public int PlaylistIdCurrent { get; set; }


    /// <summary>
    /// Preset ID to delete. Not included in state response.
    /// Supplied type hint: 1 to 250
    /// </summary>
    [JsonPropertyName("pdel")]
    public uint? DeletePresetId { get; set; }


    /// <summary>
    /// If set to true in a JSON POST command, the response will contain the full JSON response for the requested path instead of {"success":true}: the state object when posting to /json/state, state and info for /json/si, and so on. Not included in state response
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("v")]
    public bool VerboseResponse { get; set; }


    /// <summary>
    /// If set to true, device will reboot immediately. Not included in state response.
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("rb")]
    public bool? RebootAfterSave { get; set; }


    /// <summary>
    /// If set to true, enters realtime mode and blanks the LEDs. The realtime timeout option does not have an effect when this command is used, WLED will stay in realtime mode until the state (color/effect/segments, excluding brightness) is changed. It is expected that {"live":false} is sent once live data sending is terminated. Not included in state response.
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("live")]
    public bool? ReceiveRealtime { get; set; }


    /// <summary>
    /// Live data override. 0 is off, 1 is override until live data ends, 2 is override until ESP reboot
    /// Supplied type hint: 0, 1, or 2
    /// </summary>
    [JsonPropertyName("lor")]
    public uint? LiveDataOverride { get; set; }


    /// <summary>
    /// Set module time to unix timestamp. Not included in state response.
    /// Supplied type hint: uint32
    /// </summary>
    [JsonPropertyName("time")]
    public uint? time { get; set; }


    /// <summary>
    /// Main Segment: Sets which segment ID is the main segment. The main segment's values are the ones sent by UDP sync, and in case no segment is selected, all changes done via the "seg":{} syntax without a segment id specified are applied to the main segment. If the main segment is deleted, the first active segment becomes the new main segment.
    /// Supplied type hint: 0 to info.leds.maxseg-1
    /// </summary>
    [JsonPropertyName("mainseg")]
    public int? SetMainSegmentId { get; set; }


    /// <summary>
    /// (see section below) Segments are individual parts of the LED strip; this enables running different effects on different parts of the strip.
    /// Supplied type hint: Object or Array of objects
    /// </summary>
    [JsonPropertyName("seg")]
    public HarbingerSegmentDto[]? Segments { get; set; }


    /// <summary>
    /// Custom preset playlists. Not included in state response.
    /// Supplied type hint: object
    /// </summary>
    [JsonPropertyName("playlist")]
    public object[]? Playlists { get; set; }


    /// <summary>
    /// Sets timebase for effects. Not reported.
    /// Supplied type hint: uint32
    /// </summary>
    [JsonPropertyName("tb")]
    public uint? EffectsTimeBase { get; set; }


    /// <summary>
    /// Load specified ledmap (0 for ledmap.json, 1-9 for ledmap1.json to ledmap9.json). See mapping. Not included in state response.
    /// Supplied type hint: 0 to 9
    /// </summary>
    [JsonPropertyName("ledmap")]
    public byte? LoadLEDMap { get; set; }


    /// <summary>
    /// Remove last custom palette if set to true. Not included in state response.
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("rmcpal")]
    public bool? RemoveLastCustomPalette { get; set; }


    /// <summary>
    /// Advance to the next preset in a playlist if set to true. Not included in state response. (available since 0.15)
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("np")]
    public bool? GoToNextPreset { get; set; }

}
