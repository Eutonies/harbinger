using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

using Harbinger.Domain.Util;

namespace Harbinger.Infrastructure.WLED;


public static partial class HarbingerDtoGenerator
{
    private const string Space = "        ";
    private const string OutputFolder = "c:/git/harbinger/Harbinger.Infrastructure.WLED/Model/Generated/";

    public static void GenerateDtos()
    {
        //LEDsString.GenerateAndWrite("HarbingerLEDInfoDto", "Info about the LED setup");
        //WifiString.GenerateAndWrite("HarbingerWifiDto", "Info about current signal strength");
        //LilFileSysString.GenerateAndWrite("HarbingerLilFileSystemDto", "Info about the embedded LittleFS filesystem");
        //InfoString.GenerateAndWrite("HarbingerInfoDto", "General information about the device");
        SegmentString.GenerateAndWrite("HarbingerSegmentDto", "Segment information");
        //NightlightString.GenerateAndWrite("HarbingerNightlightDto", "Nightlife information");
        //UDPNString.GenerateAndWrite("HarbingerUDPNDto", "State and enablement of UPD broadcast feature");
        //StateString.GenerateAndWrite("HarbingerStateDto", "The current state of the light");
    }


    private static void GenerateAndWrite(this string inputString, string className, string description)
    {
        var outputFileName = $"{OutputFolder}{className}.g.cs";
        if (File.Exists(outputFileName))
            File.Delete(outputFileName);
        var content = GenerateContentString(inputString, className: className, description);
        if (content.Length < 10)
            return;
        File.WriteAllText(outputFileName, content);
    }



    private static string GenerateContentString(this string inputString, string className, string description)
    {
        var splitLines = inputString
            .Split("\n")
            .Select(_ => _.Replace("\n", ""))
            .Select(_ => _.Trim())
            .ToArray();
        var lexLines = splitLines
            .Select(_ => _.LexLinea())
            .WhereNotNone();



        var sb = new StringBuilder();
        sb.AppendLine("using System.Text.Json.Serialization;\n");
        sb.AppendLine("namespace Harbinger.Infrastructure.WLED.Model;");
        sb.AppendLine($@"
/// <summary>
/// {description}
/// </summary>");
        sb.AppendLine($"internal partial class {className}");
        sb.AppendLine($"{{\n");

        foreach (var prop in lexLines)
        {
            sb.AppendLine(prop.Comment);
            sb.AppendLine($"{Space}[JsonPropertyName(\"{prop.Name}\")]");
            sb.AppendLine($"{Space}public {prop.TypeName} {prop.Name} {{ get; set; }}\n");
        }

        sb.AppendLine($"}}");

        return sb.ToString();
    }





    private static Option<LexLine> LexLinea(this string line)
    {
        var data = new string[3];
        var sb = new StringBuilder();
        var buffer = new StringBuilder();
        var dataIndex = 0;
        var isSkipping = false;
        for(int i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (ch.IsDeleteChar())
                continue;
            if (ch.IsSpace() && isSkipping)
                continue;
            if(ch.IsSpace() && buffer.Length == 1)
            {
                data[dataIndex] = sb.ToString();
                dataIndex++;
                buffer.Clear();
                sb.Clear();
                isSkipping = true;
                continue;
            }
            if (ch.IsSpace())
            {
                buffer.Append(' ');
                continue;
            }
            if(buffer.Length > 0)
            {
                sb.Append(buffer);
                buffer.Clear();
            }
            isSkipping = false;
            sb.Append(ch);
        }
        if(sb.Length > 0)
        {
            var prefix = data.Cipe(_ => _[2] != null, _ => _[2]) ?? "";
            var insertee = $"{prefix}{sb.ToString()}";
            data[2] = insertee;
        }
        if (data.All(_ => _ != null && _.Length > 0))
            return Option.Some(new LexLine(data[0], data[1], data[2]));
        return Option.None<LexLine>();


    }

    private static bool IsSpace(this char ch) => ch == ' ' || ch == '\t';

    private static bool IsDeleteChar(this char ch) => ch == '\r' || ch == '\n';

    private static bool IsNumber(this char ch) => Numbras.Contains(ch);

    private static IReadOnlySet<char> Numbras = Enumerable.Range(0, 10)
        .Select(Convert.ToChar)
        .ToHashSet();


    public class TestClassa
    {

        /// <summary>
        /// 
        /// </summary>
        [JsonPropertyName("")]
        public int MyProperty { get; set; }


    }



    private record LexLine(string Name, string TypeHint, string Description)
    {
        public string Comment = $@"
{Space}/// <summary>
{Space}/// {Description}
{Space}/// Supplied type hint: {TypeHint}
{Space}/// </summary>";


        private string? _typeName;

        public string TypeName => _typeName ??= CalculateTypeName();

        private string CalculateTypeName()
        {
            if (DirectMapp.TryGetValue(TypeHint, out var typpa))
                return typpa;
            if(TypeHint.Any(_ => _.IsNumber()))
            {
                if (TypeHint.Any(_ => _ == '-'))
                    return "int";
                return "uint";
            }
            return "object";
        }

        private static IReadOnlyDictionary<string, string> DirectMapp = new List<(string Fromma, string Toa)>
        {
             ("string", "string"),
             ("uint32", "uint"),
             ("bool", "bool"),
             ("byte", "byte"),
             ("uint16", "ushort")

        }.ToDictionarySafe(_ => _.Fromma, _ => _.Toa);

    }



}
