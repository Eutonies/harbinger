using System;
using System.Collections.Generic;
using System.Text;

namespace Harbinger.Domain.Util;

public record HarbingerMarginStringBuilder
{
    public static MargSB New(int defaultIncreaseSpaces = 2, int startSpaces = 0) => 
        new MargSB(new StringBuilder(), new MargWriter(startSpaces)) { DefaultIncreaseInSpaces = defaultIncreaseSpaces};

    private HarbingerMarginStringBuilder(StringBuilder sb, MargWriter writer)
    {
        _sb = sb;
        _writer = writer;
    }

    public string Margin => _writer.Margin;
    public int MarginSpaceCount => _writer.NoOfSpaces;

    public void AppendLine(string str) => _writer.WriteLine(_sb, str);
    public void AppendLineNoMargin(string str) => _sb.AppendLine(str);
    public void AppendNoMargin(string str) => _sb.Append(str);

    public string this[string str]
    {
        get => _writer[str];
    }

    private readonly StringBuilder _sb;
    private readonly MargWriter _writer;

    private int DefaultIncreaseInSpaces { get; init; }


    public MargSB NextLevel(int? increaseSpaceBy = null) => 
        new HarbingerMarginStringBuilder(
            sb: _sb,
            writer: _writer.NextLevel(increaseBy: increaseSpaceBy ?? DefaultIncreaseInSpaces)
        ) { DefaultIncreaseInSpaces = DefaultIncreaseInSpaces } ;

    public override string ToString() => _sb.ToString();


}
