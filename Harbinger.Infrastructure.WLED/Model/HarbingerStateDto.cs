using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Infrastructure.WLED.Model;

internal class HarbingerStateDto
{
}



/*
 * 
 *
State object
JSON key 			Value range 			Description
on 					bool 					On/Off state of the light. You can also use "t" instead of true or false to toggle.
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
nl.on 				bool 					Nightlight currently active
nl.dur 				1 to 255 				Duration of nightlight in minutes
nl.mode 			0 to 3 					Nightlight mode (0: instant, 1: fade, 2: color fade, 3: sunrise)
nl.tbri 			0 to 255 				Target brightness of nightlight feature
nl.rem 				-1 to 15300 			Remaining nightlight duration in seconds, -1 if not active. Only in state response, can not be set.
udpn.send 			bool 					Send WLED broadcast (UDP sync) packet on state change
udpn.recv 			bool 					Indicates whether broadcast packet reception is enabled. To set receive groups, clients must send udpn.rgrp.
udpn.sgrp 			0 to 255 				Bitfield for broadcast send groups 1-8
udpn.rgrp 			0 to 255 				Bitfield for broadcast receive groups 1-8
udpn.nn 			bool 					Don't send a broadcast packet (applies to just the current API call). Not included in state response.
v 					bool 					If set to true in a JSON POST command, the response will contain the full JSON response for the requested path instead of {"success":true}: the state object when posting to /json/state, state and info for /json/si, and so on. Not included in state response
rb 					bool 					If set to true, device will reboot immediately. Not included in state response.
live 				bool 					If set to true, enters realtime mode and blanks the LEDs. The realtime timeout option does not have an effect when this command is used, WLED will stay in realtime mode until the state (color/effect/segments, excluding brightness) is changed. It is expected that {"live":false} is sent once live data sending is terminated. Not included in state response.
lor 				0, 1, or 2 				Live data override. 0 is off, 1 is override until live data ends, 2 is override until ESP reboot
time 				uint32 					Set module time to unix timestamp. Not included in state response.
mainseg 			0 to info.leds.maxseg-1 Main Segment: Sets which segment ID is the main segment. The main segment's values are the ones sent by UDP sync, and in case no segment is selected, all changes done via the "seg":{} syntax without a segment id specified are applied to the main segment. If the main segment is deleted, the first active segment becomes the new main segment.
seg 				Object or Array of objects 	(see section below) Segments are individual parts of the LED strip; this enables running different effects on different parts of the strip.
playlist 			object 					Custom preset playlists. Not included in state response.
tb 					uint32 					Sets timebase for effects. Not reported.
ledmap 				0 to 9 					Load specified ledmap (0 for ledmap.json, 1-9 for ledmap1.json to ledmap9.json). See mapping. Not included in state response.
rmcpal 				bool 					Remove last custom palette if set to true. Not included in state response.
np 					bool 					Advance to the next preset in a playlist if set to true. Not included in state response. (available since 0.15)


 * 
 */ 