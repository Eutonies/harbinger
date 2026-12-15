using System.Text.Json.Serialization;

namespace Harbinger.Infrastructure.WLED.Model;

/// <summary>
/// General information about the device
/// </summary>
internal partial class HarbingerInfoDto
{


    /// <summary>
    /// Version name.
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("ver")]
    public string Version { get; set; }


    /// <summary>
    /// Build ID (YYMMDDB, B = daily build index).
    /// Supplied type hint: uint32
    /// </summary>
    [JsonPropertyName("vid")]
    public uint VersionId { get; set; }


    /// <summary>
    /// If true, an UI with only a single button for toggling sync should toggle receive+send, otherwise send only
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("str")]
    public bool SingleButtonToggle { get; set; }


    /// <summary>
    /// Friendly name of the light. Intended for display in lists and titles.
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; }


    /// <summary>
    /// The UDP port for realtime packets and WLED broadcast.
    /// Supplied type hint: uint16
    /// </summary>
    [JsonPropertyName("udpport")]
    public ushort UDPPort { get; set; }


    /// <summary>
    /// If true, the software is currently receiving realtime data via UDP or E1.31.
    /// Supplied type hint: bool
    /// </summary>
    [JsonPropertyName("live")]
    public bool IsRealTime { get; set; }


    /// <summary>
    /// Info about the realtime data source
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("lm")]
    public string RealTimeDataSource { get; set; }


    /// <summary>
    /// Realtime data source IP address
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("lip")]
    public string RealTimeIp { get; set; }


    /// <summary>
    /// Number of currently connected WebSockets clients. -1 indicates that WS is unsupported in this build.
    /// Supplied type hint: -1 to 8
    /// </summary>
    [JsonPropertyName("ws")]
    public int NoOfConnectedWebsocketClients { get; set; }


    /// <summary>
    /// Number of effects included.
    /// Supplied type hint: byte
    /// </summary>
    [JsonPropertyName("fxcount")]
    public byte FxCount { get; set; }


    /// <summary>
    /// Total number of palettes available, including custom and usermod palettes.
    /// Supplied type hint: uint16
    /// </summary>
    [JsonPropertyName("palcount")]
    public ushort PalettesCount { get; set; }


    /// <summary>
    /// Number of custom palette ID slots in use, counting down from the highest custom ID. Gaps in palette file numbering are filled with gray placeholder palettes, which count too. (available since 0.14.0)
    /// Supplied type hint: byte
    /// </summary>
    [JsonPropertyName("cpalcount")]
    public byte CustomPalettesCount { get; set; }


    /// <summary>
    /// Number of usermod-registered palettes. (available since 16.0.0)
    /// Supplied type hint: byte
    /// </summary>
    [JsonPropertyName("umpalcount")]
    public byte UsermodRegisteredPalettesCount { get; set; }


    /// <summary>
    /// Maximum number of custom palettes supported by this device. (available since 16.0.0)
    /// Supplied type hint: byte
    /// </summary>
    [JsonPropertyName("cpalmax")]
    public byte MaximumCustomPalettesCount { get; set; }


    /// <summary>
    /// Names of the usermod-registered palettes, in allocation order (the first entry is ID 255). Only present when a usermod has registered palettes. (available since 16.0.0)
    /// Supplied type hint: array of strings
    /// </summary>
    [JsonPropertyName("umpalnames")]
    public string[] UsermodRegisteredPaletteIds { get; set; }


    /// <summary>
    /// Number of other WLED devices discovered on the network. -1 if Node discovery disabled.
    /// Supplied type hint: -1 to 255
    /// </summary>
    [JsonPropertyName("ndc")]
    public int OtherWLEDDevicesCount { get; set; }


    /// <summary>
    /// Name of the platform.
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("arch")]
    public string PlatformName { get; set; }


    /// <summary>
    /// Version of the underlying (Arduino core) SDK.
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("core")]
    public string ArduinoCoreSDKVersion { get; set; }


    /// <summary>
    /// Version of LwIP. 1 or 2 on ESP8266, 0 (does not apply) on ESP32. Deprecated
    /// Supplied type hint: 0, 1, or 2
    /// </summary>
    [JsonPropertyName("lwip")]
    public byte LwIPVersion { get; set; }


    /// <summary>
    /// Bytes of heap memory (RAM) currently available. Problematic if <10k.
    /// Supplied type hint: uint32
    /// </summary>
    [JsonPropertyName("freeheap")]
    public uint HeapByteAvailableCount { get; set; }


    /// <summary>
    /// Time since the last boot/reset in seconds.
    /// Supplied type hint: uint32
    /// </summary>
    [JsonPropertyName("uptime")]
    public uint UpTimeInSeconds { get; set; }


    /// <summary>
    /// Used for debugging purposes only.
    /// Supplied type hint: uint16
    /// </summary>
    [JsonPropertyName("opt")]
    public ushort DebuggingOptNo { get; set; }


    /// <summary>
    /// The producer/vendor of the light. Always WLED for standard installations.
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("brand")]
    public string Brand { get; set; }


    /// <summary>
    /// The product name. Always FOSS for standard installations.
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("product")]
    public string ProductName { get; set; }


    /// <summary>
    /// The hexadecimal hardware MAC address of the light, lowercase and without colons.
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("mac")]
    public string MacAdress { get; set; }


    /// <summary>
    /// The IP address of this instance. Empty string if not connected.
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("ip")]
    public string IpAddress { get; set; }


    /// <summary>
    /// A unique identifier for the device, derived from the hardware MAC address. (available since 16.0.0)
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("deviceId")]
    public string DeviceId { get; set; }


    /// <summary>
    /// Total PSRAM size in megabytes, rounded up. 0 if no PSRAM is present or detected. (available since 16.0.0)
    /// Supplied type hint: uint32
    /// </summary>
    [JsonPropertyName("psrSz")]
    public uint PSRamBytesCountTotal { get; set; }


    /// <summary>
    /// Estimate of currently free PSRAM in bytes. Only present on devices with PSRAM.
    /// Supplied type hint: uint32
    /// </summary>
    [JsonPropertyName("psram")]
    public uint PSRamBytesCountFree { get; set; }


    /// <summary>
    /// URL of the source code repository for this firmware build. (available since 16.0.0)
    /// Supplied type hint: string
    /// </summary>
    [JsonPropertyName("repo")]
    public string RepoURL { get; set; }

}
