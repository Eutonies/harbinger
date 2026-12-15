using System.Text.Json.Serialization;

namespace Harbinger.Infrastructure.WLED.Model;

/// <summary>
/// Nightlife information
/// </summary>
internal partial class HarbingerNightlightDto
{


        /// <summary>
        /// Nightlight currently active
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("on")]
        public bool IsOn { get; set; }


        /// <summary>
        /// Duration of nightlight in minutes
        /// Supplied type hint: 1 to 255
        /// </summary>
        [JsonPropertyName("dur")]
        public byte NightlightDurationInMinutes { get; set; }


        /// <summary>
        /// Nightlight mode (0: instant, 1: fade, 2: color fade, 3: sunrise)
        /// Supplied type hint: 0 to 3
        /// </summary>
        [JsonPropertyName("mode")]
        public byte NightlightMode { get; set; }


        /// <summary>
        /// Target brightness of nightlight feature
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("tbri")]
        public byte TargetBrightness { get; set; }


        /// <summary>
        /// Remaining nightlight duration in seconds, -1 if not active. Only in state response, can not be set.
        /// Supplied type hint: -1 to 15300
        /// </summary>
        [JsonPropertyName("rem")]
        public int RemainingDurationInSeconds { get; set; }

}
