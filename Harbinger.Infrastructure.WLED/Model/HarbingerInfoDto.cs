using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Infrastructure.WLED.Model;

internal class HarbingerInfoDto
{
}


/*
 * Info object

No value may be changed by means of this API.
JSON key 		Value range 	Description
ver 			string 				Version name.
vid 			uint32 				Build ID (YYMMDDB, B = daily build index).
leds 			object 				Contains info about the LED setup.
leds.count 		1 to 1200 			Total LED count.
leds.fps 		0 to 255 			Current frames per second.
leds.rgbw 		bool 				true if LEDs are 4-channel (RGB + White). (deprecated, use info.leds.lc)
leds.wv 		bool 				true if a white channel slider should be displayed. (deprecated, use info.leds.lc)
leds.pwr 		0 to 65000 			Current LED power usage in milliamps as determined by the ABL. 0 if ABL is disabled.
leds.maxpwr 	0 to 65000 			Maximum power budget in milliamps for the ABL. 0 if ABL is disabled.
leds.maxseg 	byte 				Maximum number of segments supported by this version.
leds.lc 		byte 				Logical AND of the virtual light capabilities of all active segments (including CCT and white channel)
leds.seglc 		byte array 			Per-segment virtual light capabilities
str 			bool 				If true, an UI with only a single button for toggling sync should toggle receive+send, otherwise send only
name 			string 				Friendly name of the light. Intended for display in lists and titles.
udpport 		uint16 				The UDP port for realtime packets and WLED broadcast.
live 			bool 				If true, the software is currently receiving realtime data via UDP or E1.31.
lm 				string 				Info about the realtime data source
lip 			string 				Realtime data source IP address
ws 				-1 to 8 			Number of currently connected WebSockets clients. -1 indicates that WS is unsupported in this build.
fxcount 		byte 				Number of effects included.
palcount 		uint16 				Total number of palettes available, including custom and usermod palettes.
cpalcount 		byte 				Number of custom palette ID slots in use, counting down from the highest custom ID. Gaps in palette file numbering are filled with gray placeholder palettes, which count too. (available since 0.14.0)
umpalcount 		byte 				Number of usermod-registered palettes. (available since 16.0.0)
cpalmax 		byte 				Maximum number of custom palettes supported by this device. (available since 16.0.0)
umpalnames 		array of strings 	Names of the usermod-registered palettes, in allocation order (the first entry is ID 255). Only present when a usermod has registered palettes. (available since 16.0.0)
wifi 			object 				Info about current signal strength
wifi.bssid 		string 				The BSSID of the currently connected network.
wifi.signal 	0 to 100 			Relative signal quality of the current connection.
wifi.channel 	1 to 14 			The current WiFi channel.
fs 				object 				Info about the embedded LittleFS filesystem
fs.u 			uint32 				Estimate of used filesystem space in kilobytes
fs.t 			uint32 				Total filesystem size in kilobytes
fs.pmt 			uint32 				Unix timestamp for the last modification to the presets.json file. Not accurate after boot or after using /edit
ndc 			-1 to 255 			Number of other WLED devices discovered on the network. -1 if Node discovery disabled.
arch 			string 				Name of the platform.
core 			string 				Version of the underlying (Arduino core) SDK.
lwip 			0, 1, or 2 			Version of LwIP. 1 or 2 on ESP8266, 0 (does not apply) on ESP32. Deprecated
freeheap 		uint32 				Bytes of heap memory (RAM) currently available. Problematic if <10k.
uptime 			uint32 				Time since the last boot/reset in seconds.
opt 			uint16 				Used for debugging purposes only.
brand 			string 				The producer/vendor of the light. Always WLED for standard installations.
product 		string 				The product name. Always FOSS for standard installations.
mac 			string 				The hexadecimal hardware MAC address of the light, lowercase and without colons.
ip 				string 				The IP address of this instance. Empty string if not connected.
deviceId 		string 				A unique identifier for the device, derived from the hardware MAC address. (available since 16.0.0)
psrSz 			uint32 				Total PSRAM size in megabytes, rounded up. 0 if no PSRAM is present or detected. (available since 16.0.0)
psram 			uint32 				Estimate of currently free PSRAM in bytes. Only present on devices with PSRAM.
repo 			string 				URL of the source code repository for this firmware build. (available since 16.0.0)
 * 
 * 
 * 
 */
