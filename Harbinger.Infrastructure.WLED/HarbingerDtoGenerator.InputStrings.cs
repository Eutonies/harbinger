using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Infrastructure.WLED;

public static partial class HarbingerDtoGenerator
{


    private const string LEDsString = @"
/*
count 		1 to 1200 			Total LED count.
fps 		0 to 255 			Current frames per second.
rgbw 		bool 				true if LEDs are 4-channel (RGB + White). (deprecated, use info.leds.lc)
wv 		    bool 				true if a white channel slider should be displayed. (deprecated, use info.leds.lc)
pwr 		0 to 65000 			Current LED power usage in milliamps as determined by the ABL. 0 if ABL is disabled.
maxpwr 	    0 to 65000 			Maximum power budget in milliamps for the ABL. 0 if ABL is disabled.
maxseg 	    byte 				Maximum number of segments supported by this version.
lc 		    byte 				Logical AND of the virtual light capabilities of all active segments (including CCT and white channel)
seglc 		byte array 			Per-segment virtual light capabilities
";


    private const string WifiString = @"
/*
bssid 		string 				The BSSID of the currently connected network.
signal   	0 to 100 			Relative signal quality of the current connection.
channel 	1 to 14 			The current WiFi channel.";



    private const string LilFileSysString = @"
/*
u 			uint32 				Estimate of used filesystem space in kilobytes
t 			uint32 				Total filesystem size in kilobytes
pmt 			uint32 				Unix timestamp for the last modification to the presets.json file. Not accurate after boot or after using /edit";


    private const string InfoString = @"
/*
ver 			string 				Version name.
vid 			uint32 				Build ID (YYMMDDB, B = daily build index).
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
repo 			string 				URL of the source code repository for this firmware build. (available since 16.0.0)";

    private const string SegmentString = @"
/*
id 		0 to info.maxseg -1 		Zero-indexed ID of the segment. May be omitted, in that case the ID will be inferred from the order of the segment objects in the seg array.
start 	0 to info.leds.count -1 	LED the segment starts at. For 2D set-up it determines column where segment starts, from top-left corner of the matrix.
stop 	0 to info.leds.count 		LED the segment stops at, not included in range. If stop is set to a lower or equal value than start (setting to 0 is recommended), the segment is invalidated and deleted. For 2D set-up it determines column where segment stops, from top-left corner of the matrix.
startY 	0 to matrix width 			Start row from top-left corner of a matrix.
stopY 	1 to matrix height  		Stop row from top-left corner of matrix.
len 	0 to info.leds.count 		Length of the segment (stop - start). stop has preference, so if it is included, len is ignored.
grp 	0 to 255 					Grouping (how many consecutive LEDs of the same segment will be grouped to the same color)
spc 	0 to 255 					Spacing (how many LEDs are turned off and skipped between each group)
of 		-len+1 to len 				Offset (how many LEDs to rotate the virtual start of the segments)
col 	array of colors 			Array that has up to 3 color arrays as elements, the primary, secondary (background) and tertiary colors of the segment. Each color is an array of 3 or 4 bytes, which represents an RGB(W) color, i.e. [[255,170,0],[0,0,0],[64,64,64]]. It can also be represented as an array of strings of hex values, i.e. [""FFAA00"",""000000"",""404040""] for orange, black and grey. One or more colors can be set randomly with ""r"", i.e. [""r"",[0,0,0],""r""]. (random available since 16.0.0)
fx 		0 to info.fxcount -1 		ID of the effect or ~ to increment, ~- to decrement, or ""r"" for random.
sx 		0 to 255 					Relative effect speed. ~ to increment, ~- to decrement. ~10 to increment by 10, ~-10 to decrement by 10.
ix 		0 to 255 					Effect intensity. ~ to increment, ~- to decrement. ~10 to increment by 10, ~-10 to decrement by 10.
c1 		0 to 255 					Effect custom slider 1. Custom sliders are hidden or displayed and labeled based on effect metadata.
c2 		0 to 255 					Effect custom slider 2.
c3 		0 to 31 					Effect custom slider 3.
o1 		bool 						Effect option 1. Custom options are hidden or displayed and labeled based on effect metadata.
o2 		bool 						Effect option 2.
o3 		bool 						Effect option 3.
pal 	0 to 255 					ID of the color palette (see Palettes for the ID ranges) or ~ to increment, ~- to decrement, or ""r"" for random.
sel 	bool 						true if the segment is selected. Selected segments will have their state (color/FX) updated by APIs that don't support segments (e.g. UDP sync, HTTP API). If no segment is selected, the first segment (id:0) will behave as if selected. WLED will report the state of the first (lowest id) segment that is selected to APIs (HTTP, MQTT...), or mainseg in case no segment is selected and for the UDP API. Live data is always applied to all LEDs regardless of segment configuration.
rev 	bool 						Flips the segment (in horizontal dimension for 2D set-up), causing animations to change direction.
rY 		bool 						Flips the 2D segment in vertical dimension (2D Segments only).
on 		bool 						Turns on and off the individual segment.
bri 	0 to 255 					Sets the individual segment brightness
mi 		bool 						Mirrors the segment (in horizontal dimension for 2D set-up)
mY 		bool 						Mirrors the 2D segment in vertical dimension (2D Segments only).
tp 		bool 						Transposes a segment (swaps X and Y dimensions) (2D Segments only).
cct 	0 to 255 or 1900 to 10091 	White spectrum color temperature
lx 		BBBGGGRRR: 0 - 100100100          	Loxone RGB value for primary color. Each color (RRR,GGG,BBB) is specified in the range from 0 to 100%. Only available if Loxone is compiled in.
lx 		20bbbtttt: 200002700 - 201006500     	Loxone brightness and color temperature values for primary color. Brightness bbb is specified in the range 0 to 100%. tttt defines the color temperature in the range from 2700 to 6500 Kelvin. (not included in state response) Only available if Loxone is compiled in.
ly 		BBBGGGRRR: 0 - 100100100     	Loxone RGB value for secondary color. Each color (RRR,GGG,BBB) is specified in the range from 0 to 100%. Only available if Loxone is compiled in.
ly 		20bbbtttt: 200002700 - 201006500    	Loxone brightness and color temperature values for secondary color. Brightness bbb is specified in the range 0 to 100%. tttt defines the color temperature in the range from 2700 to 6500 Kelvin. (not included in state response) Only available if Loxone is compiled in.
i 		array 						Individual LED control. Not included in state response
frz 	bool 						freezes/unfreezes the current effect
m12 	0 to 4 [map1D2D.count] 		Setting of segment field 'Expand 1D FX'. (0: Pixels, 1: Bar, 2: Arc, 3: Corner)
si 		0 to 3 						Setting of the sound simulation type for audio enhanced effects. (0: 'BeatSin', 1: 'WeWillRockYou', 2: '10_3', 3: '14_3') (as of 0.14.0-b1, there are these 4 types defined)
fxdef 	bool 						Forces loading of effect defaults (speed, intensity, etc) from effect metadata.
set 	0 to 3 						Assigns group or set ID to segment (not to be confused with grouping). Visual aid only (helps in UI).
rpt 	bool 						Flag to repeat current segment settings by creating segments until all available LEDs are included in automatically created segments or maximum segments reached. Will also toggle reverse on every even segment.
";


    private const string NightlightString = @"
on 				bool 					Nightlight currently active
dur 				1 to 255 				Duration of nightlight in minutes
mode 			0 to 3 					Nightlight mode (0: instant, 1: fade, 2: color fade, 3: sunrise)
tbri 			0 to 255 				Target brightness of nightlight feature
rem 				-1 to 15300 			Remaining nightlight duration in seconds, -1 if not active. Only in state response, can not be set.
";

    private const string UDPNString = @"
send 			bool 					Send WLED broadcast (UDP sync) packet on state change
recv 			bool 					Indicates whether broadcast packet reception is enabled. To set receive groups, clients must send udpn.rgrp.
sgrp 			0 to 255 				Bitfield for broadcast send groups 1-8
rgrp 			0 to 255 				Bitfield for broadcast receive groups 1-8
nn 			    bool 					Don't send a broadcast packet (applies to just the current API call). Not included in state response.";


    private const string StateString = @"
on 					bool 					On/Off state of the light. You can also use ""t"" instead of true or false to toggle.
bri 				0 to 255 				Brightness of the light. If on is false, contains last brightness when light was on (aka brightness when on is set to true). Setting bri to 0 is supported but it is recommended to use the range 1-255 and use on: false to turn off. The state response will never have the value 0 for bri.
transition 			0 to 65535 				Duration of the crossfade between different colors/brightness levels. One unit is 100ms, so a value of 4 results in a transition of 400ms. Max transition time is 65 seconds = 65535 milliseconds.
tt 					0 to 65535 				Similar to transition, but applies to just the current API call. Not included in state response. Max transition time is 65 seconds.
ps 					-1 to 250 				ID of currently set preset. 1~17~ can be used to iterate through presets 1-17, or 4~10r to select random preset between presets 4 and 10 (inclusive).
psave 				1 to 250 				Save current light config (state) to specified preset slot. Not included in state response.
sb 					bool 					Used with psave. Save segment bounds (start & stop).
ib 					bool 					Used with psave. Save brightness.
sc 					bool 					Used with psave. Save selected segments.
pl 					-1 to 250 				ID of currently set playlist. (read-only)
pdel 				1 to 250 				Preset ID to delete. Not included in state response.
v 					bool 					If set to true in a JSON POST command, the response will contain the full JSON response for the requested path instead of {""success"":true}: the state object when posting to /json/state, state and info for /json/si, and so on. Not included in state response
rb 					bool 					If set to true, device will reboot immediately. Not included in state response.
live 				bool 					If set to true, enters realtime mode and blanks the LEDs. The realtime timeout option does not have an effect when this command is used, WLED will stay in realtime mode until the state (color/effect/segments, excluding brightness) is changed. It is expected that {""live"":false} is sent once live data sending is terminated. Not included in state response.
lor 				0, 1, or 2 				Live data override. 0 is off, 1 is override until live data ends, 2 is override until ESP reboot
time 				uint32 					Set module time to unix timestamp. Not included in state response.
mainseg 			0 to info.leds.maxseg-1     Main Segment: Sets which segment ID is the main segment. The main segment's values are the ones sent by UDP sync, and in case no segment is selected, all changes done via the ""seg"":{} syntax without a segment id specified are applied to the main segment. If the main segment is deleted, the first active segment becomes the new main segment.
seg 				Object or Array of objects     	(see section below) Segments are individual parts of the LED strip; this enables running different effects on different parts of the strip.
playlist 			object 					Custom preset playlists. Not included in state response.
tb 					uint32 					Sets timebase for effects. Not reported.
ledmap 				0 to 9 					Load specified ledmap (0 for ledmap.json, 1-9 for ledmap1.json to ledmap9.json). See mapping. Not included in state response.
rmcpal 				bool 					Remove last custom palette if set to true. Not included in state response.
np 					bool 					Advance to the next preset in a playlist if set to true. Not included in state response. (available since 0.15)";


    private const string SensorObjectString = @"
n	    string	              The name of the sensor. If omitted, the client may generate a suitable name (e.g. ""Temperature sensor 1"")
val	    any	                  The most current sensor reading. May be of any JSON type depending on the type of the sensor, this is a number for all sensor types pre-defined below except for the ""b"" and ""CL"" types and custom type sensors. null if the reading is invalid, either due to an error or because the first reading has not yet completed.
unit	string	              An explicit human-readable unit string for the measurement. If omitted, the default for the sensor type is used.
error	int or string	      If present and not null,false,0 or an empty string, a sensor error is indicated. May either be an integer error code or an error string.
tc	    number	              Seconds of WLED uptime when the value last changed substantially. The threshold for a ""substantial"" change is up to the implementation. This can for example be used to find when a PIR sensor was last activated.
tm	    number	              Seconds of WLED uptime when the last reading given by val was obtained.
ts	    number	              Seconds of WLED uptime at the first measurement / start of measurement period. (required for Energy sensor type)
min	    number	              Lower bound of possible value range
max	    number	              Upper bound of possible value range
u	    number	              Absolute uncertainty of the measurement
model	string	              Identification of the sensor hardware used";


}
