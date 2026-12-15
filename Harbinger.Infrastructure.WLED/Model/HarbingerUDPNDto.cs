using System.Text.Json.Serialization;

namespace Harbinger.Infrastructure.WLED.Model;

/// <summary>
/// State and enablement of UPD broadcast feature
/// </summary>
internal partial class HarbingerUDPNDto
{


        /// <summary>
        /// Send WLED broadcast (UDP sync) packet on state change
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("send")]
        public bool SendOnStateChange { get; set; }


        /// <summary>
        /// Indicates whether broadcast packet reception is enabled. To set receive groups, clients must send udpn.rgrp.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("recv")]
        public bool ReceiveBroadcastEnabled { get; set; }


        /// <summary>
        /// Bitfield for broadcast send groups 1-8
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("sgrp")]
        public uint SendGroupBitField { get; set; }


        /// <summary>
        /// Bitfield for broadcast receive groups 1-8
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("rgrp")]
        public uint ReceiveGroupBitField { get; set; }


        /// <summary>
        /// Don't send a broadcast packet (applies to just the current API call). Not included in state response.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("nn")]
        public bool DontSend { get; set; }

}
