using System.Text.Json.Serialization;

namespace Harbinger.Infrastructure.WLED.Model;

/// <summary>
/// Segment information
/// </summary>
internal partial class HarbingerSegmentDto
{


        /// <summary>
        /// Zero-indexed ID of the segment. May be omitted, in that case the ID will be inferred from the order of the segment objects in the seg array.
        /// Supplied type hint: 0 to info.maxseg -1
        /// </summary>
        [JsonPropertyName("id")]
        public object id { get; set; }


        /// <summary>
        /// LED the segment starts at. For 2D set-up it determines column where segment starts, from top-left corner of the matrix.
        /// Supplied type hint: 0 to info.leds.count -1
        /// </summary>
        [JsonPropertyName("start")]
        public object start { get; set; }


        /// <summary>
        /// LED the segment stops at, not included in range. If stop is set to a lower or equal value than start (setting to 0 is recommended), the segment is invalidated and deleted. For 2D set-up it determines column where segment stops, from top-left corner of the matrix.
        /// Supplied type hint: 0 to info.leds.count
        /// </summary>
        [JsonPropertyName("stop")]
        public object stop { get; set; }


        /// <summary>
        /// Start row from top-left corner of a matrix.
        /// Supplied type hint: 0 to matrix width
        /// </summary>
        [JsonPropertyName("startY")]
        public object startY { get; set; }


        /// <summary>
        /// Stop row from top-left corner of matrix.
        /// Supplied type hint: 1 to matrix height
        /// </summary>
        [JsonPropertyName("stopY")]
        public object stopY { get; set; }


        /// <summary>
        /// Length of the segment (stop - start). stop has preference, so if it is included, len is ignored.
        /// Supplied type hint: 0 to info.leds.count
        /// </summary>
        [JsonPropertyName("len")]
        public object len { get; set; }


        /// <summary>
        /// Grouping (how many consecutive LEDs of the same segment will be grouped to the same color)
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("grp")]
        public object grp { get; set; }


        /// <summary>
        /// Spacing (how many LEDs are turned off and skipped between each group)
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("spc")]
        public object spc { get; set; }


        /// <summary>
        /// Offset (how many LEDs to rotate the virtual start of the segments)
        /// Supplied type hint: -len+1 to len
        /// </summary>
        [JsonPropertyName("of")]
        public object of { get; set; }


        /// <summary>
        /// Array that has up to 3 color arrays as elements, the primary, secondary (background) and tertiary colors of the segment. Each color is an array of 3 or 4 bytes, which represents an RGB(W) color, i.e. [[255,170,0],[0,0,0],[64,64,64]]. It can also be represented as an array of strings of hex values, i.e. ["FFAA00","000000","404040"] for orange, black and grey. One or more colors can be set randomly with "r", i.e. ["r",[0,0,0],"r"]. (random available since 16.0.0)
        /// Supplied type hint: array of colors
        /// </summary>
        [JsonPropertyName("col")]
        public object col { get; set; }


        /// <summary>
        /// ID of the effect or ~ to increment, ~- to decrement, or "r" for random.
        /// Supplied type hint: 0 to info.fxcount -1
        /// </summary>
        [JsonPropertyName("fx")]
        public object fx { get; set; }


        /// <summary>
        /// Relative effect speed. ~ to increment, ~- to decrement. ~10 to increment by 10, ~-10 to decrement by 10.
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("sx")]
        public object sx { get; set; }


        /// <summary>
        /// Effect intensity. ~ to increment, ~- to decrement. ~10 to increment by 10, ~-10 to decrement by 10.
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("ix")]
        public object ix { get; set; }


        /// <summary>
        /// Effect custom slider 1. Custom sliders are hidden or displayed and labeled based on effect metadata.
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("c1")]
        public object c1 { get; set; }


        /// <summary>
        /// Effect custom slider 2.
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("c2")]
        public object c2 { get; set; }


        /// <summary>
        /// Effect custom slider 3.
        /// Supplied type hint: 0 to 31
        /// </summary>
        [JsonPropertyName("c3")]
        public object c3 { get; set; }


        /// <summary>
        /// Effect option 1. Custom options are hidden or displayed and labeled based on effect metadata.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("o1")]
        public bool o1 { get; set; }


        /// <summary>
        /// Effect option 2.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("o2")]
        public bool o2 { get; set; }


        /// <summary>
        /// Effect option 3.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("o3")]
        public bool o3 { get; set; }


        /// <summary>
        /// ID of the color palette (see Palettes for the ID ranges) or ~ to increment, ~- to decrement, or "r" for random.
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("pal")]
        public object pal { get; set; }


        /// <summary>
        /// true if the segment is selected. Selected segments will have their state (color/FX) updated by APIs that don't support segments (e.g. UDP sync, HTTP API). If no segment is selected, the first segment (id:0) will behave as if selected. WLED will report the state of the first (lowest id) segment that is selected to APIs (HTTP, MQTT...), or mainseg in case no segment is selected and for the UDP API. Live data is always applied to all LEDs regardless of segment configuration.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("sel")]
        public bool sel { get; set; }


        /// <summary>
        /// Flips the segment (in horizontal dimension for 2D set-up), causing animations to change direction.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("rev")]
        public bool rev { get; set; }


        /// <summary>
        /// Flips the 2D segment in vertical dimension (2D Segments only).
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("rY")]
        public bool rY { get; set; }


        /// <summary>
        /// Turns on and off the individual segment.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("on")]
        public bool on { get; set; }


        /// <summary>
        /// Sets the individual segment brightness
        /// Supplied type hint: 0 to 255
        /// </summary>
        [JsonPropertyName("bri")]
        public object bri { get; set; }


        /// <summary>
        /// Mirrors the segment (in horizontal dimension for 2D set-up)
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("mi")]
        public bool mi { get; set; }


        /// <summary>
        /// Mirrors the 2D segment in vertical dimension (2D Segments only).
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("mY")]
        public bool mY { get; set; }


        /// <summary>
        /// Transposes a segment (swaps X and Y dimensions) (2D Segments only).
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("tp")]
        public bool tp { get; set; }


        /// <summary>
        /// White spectrum color temperature
        /// Supplied type hint: 0 to 255 or 1900 to 10091
        /// </summary>
        [JsonPropertyName("cct")]
        public object cct { get; set; }


        /// <summary>
        /// Loxone RGB value for primary color. Each color (RRR,GGG,BBB) is specified in the range from 0 to 100%. Only available if Loxone is compiled in.
        /// Supplied type hint: BBBGGGRRR: 0 - 100100100
        /// </summary>
        [JsonPropertyName("lx")]
        public object lx { get; set; }


        /// <summary>
        /// Loxone brightness and color temperature values for primary color. Brightness bbb is specified in the range 0 to 100%. tttt defines the color temperature in the range from 2700 to 6500 Kelvin. (not included in state response) Only available if Loxone is compiled in.
        /// Supplied type hint: 20bbbtttt: 200002700 - 201006500
        /// </summary>
        [JsonPropertyName("lx")]
        public object lx { get; set; }


        /// <summary>
        /// Loxone RGB value for secondary color. Each color (RRR,GGG,BBB) is specified in the range from 0 to 100%. Only available if Loxone is compiled in.
        /// Supplied type hint: BBBGGGRRR: 0 - 100100100
        /// </summary>
        [JsonPropertyName("ly")]
        public object ly { get; set; }


        /// <summary>
        /// Loxone brightness and color temperature values for secondary color. Brightness bbb is specified in the range 0 to 100%. tttt defines the color temperature in the range from 2700 to 6500 Kelvin. (not included in state response) Only available if Loxone is compiled in.
        /// Supplied type hint: 20bbbtttt: 200002700 - 201006500
        /// </summary>
        [JsonPropertyName("ly")]
        public object ly { get; set; }


        /// <summary>
        /// Individual LED control. Not included in state response
        /// Supplied type hint: array
        /// </summary>
        [JsonPropertyName("i")]
        public object i { get; set; }


        /// <summary>
        /// freezes/unfreezes the current effect
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("frz")]
        public bool frz { get; set; }


        /// <summary>
        /// Setting of segment field 'Expand 1D FX'. (0: Pixels, 1: Bar, 2: Arc, 3: Corner)
        /// Supplied type hint: 0 to 4 [map1D2D.count]
        /// </summary>
        [JsonPropertyName("m12")]
        public object m12 { get; set; }


        /// <summary>
        /// Setting of the sound simulation type for audio enhanced effects. (0: 'BeatSin', 1: 'WeWillRockYou', 2: '10_3', 3: '14_3') (as of 0.14.0-b1, there are these 4 types defined)
        /// Supplied type hint: 0 to 3
        /// </summary>
        [JsonPropertyName("si")]
        public object si { get; set; }


        /// <summary>
        /// Forces loading of effect defaults (speed, intensity, etc) from effect metadata.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("fxdef")]
        public bool fxdef { get; set; }


        /// <summary>
        /// Assigns group or set ID to segment (not to be confused with grouping). Visual aid only (helps in UI).
        /// Supplied type hint: 0 to 3
        /// </summary>
        [JsonPropertyName("set")]
        public object set { get; set; }


        /// <summary>
        /// Flag to repeat current segment settings by creating segments until all available LEDs are included in automatically created segments or maximum segments reached. Will also toggle reverse on every even segment.
        /// Supplied type hint: bool
        /// </summary>
        [JsonPropertyName("rpt")]
        public bool rpt { get; set; }

}
