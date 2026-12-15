using System.Text.Json.Serialization;

namespace Harbinger.Infrastructure.WLED.Model;

/// <summary>
/// Info about the LED setup
/// </summary>
internal partial class HarbingerLEDInfoDto
{


        /// <summary>
        /// Total LED count.
        /// Supplied type hint: 1 to 1200
        /// </summary>
        [JsonPropertyName("count")]
        public uint LEDCount { get; set; }


        /// <summary>
        /// Current frames per second.
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("fps")]
        public uint FramesPerSecond { get; set; }


        /// <summary>
        /// true if LEDs are 4-channel (RGB + White). (deprecated, use info.leds.lc)
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("rgbw")]
        public bool IsRGBW { get; set; }


        /// <summary>
        /// true if a white channel slider should be displayed. (deprecated, use info.leds.lc)
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("wv")]
        public bool DisplayWhiteChannelSlider { get; set; }


        /// <summary>
        /// Current LED power usage in milliamps as determined by the ABL. 0 if ABL is disabled.
        /// Supplied type hint: 0 to 65000
        /// </summary>
        [JsonPropertyName("pwr")]
        public uint PowerUsageCurrent { get; set; }


        /// <summary>
        /// Maximum power budget in milliamps for the ABL. 0 if ABL is disabled.
        /// Supplied type hint: 0 to 65000
        /// </summary>
        [JsonPropertyName("maxpwr")]
        public uint PowerUsageMaximum { get; set; }


        /// <summary>
        /// Maximum number of segments supported by this version.
        /// Supplied type hint: byte
        /// </summary>
        [JsonPropertyName("maxseg")]
        public byte SegmentCountMax { get; set; }


        /// <summary>
        /// Logical AND of the virtual light capabilities of all active segments (including CCT and white channel)
        /// Supplied type hint: byte
        /// </summary>
        [JsonPropertyName("lc")]
        public byte LogicalAndOfCapabilities { get; set; }


        /// <summary>
        /// Per-segment virtual light capabilities
        /// Supplied type hint: byte array
        /// </summary>
        [JsonPropertyName("seglc")]
        public byte[] SegmentsCapabilities { get; set; }

}
