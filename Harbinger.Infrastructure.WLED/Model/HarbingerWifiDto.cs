using System.Text.Json.Serialization;

namespace Harbinger.Infrastructure.WLED.Model;

/// <summary>
/// Info about current signal strength
/// </summary>
internal partial class HarbingerWifiDto
{


        /// <summary>
        /// The BSSID of the currently connected network.
        /// Supplied type hint: string
        /// </summary>
        [JsonPropertyName("bssid")]
        public string NetwordId { get; set; }


        /// <summary>
        /// Relative signal quality of the current connection.
        /// Supplied type hint: 0 to 100
        /// </summary>
        [JsonPropertyName("signal")]
        public uint SignalQuality { get; set; }


        /// <summary>
        /// The current WiFi channel.
        /// Supplied type hint: 1 to 14
        /// </summary>
        [JsonPropertyName("channel")]
        public uint CurrentWifiChannel { get; set; }

}
