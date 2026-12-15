using System.Text.Json.Serialization;

namespace Harbinger.Infrastructure.WLED.Model;

/// <summary>
/// Info about the embedded LittleFS filesystem
/// </summary>
internal partial class HarbingerLilFileSystemDto
{


        /// <summary>
        /// Estimate of used filesystem space in kilobytes
        /// Supplied type hint: uint32
        /// </summary>
        [JsonPropertyName("u")]
        public uint UsedFileSystemBytesUsed { get; set; }


        /// <summary>
        /// Total filesystem size in kilobytes
        /// Supplied type hint: uint32
        /// </summary>
        [JsonPropertyName("t")]
        public uint UsedFileSystemBytesTotal { get; set; }


        /// <summary>
        /// Unix timestamp for the last modification to the presets.json file. Not accurate after boot or after using /edit
        /// Supplied type hint: uint32
        /// </summary>
        [JsonPropertyName("pmt")]
        public uint LastPresetsModificationFileTime { get; set; }

}
