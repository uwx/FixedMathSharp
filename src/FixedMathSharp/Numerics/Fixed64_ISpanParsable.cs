using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace FixedMathSharp;

// The string overloads of Parse/TryParse live in Fixed64.Conversions.cs and satisfy IParsable<Fixed64>.
public partial struct Fixed64 : ISpanParsable<Fixed64>
{
    public static Fixed64 Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
    {
        return Parse(s.ToString(), provider);
    }

    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Fixed64 result)
    {
        return TryParse(s.ToString(), provider, out result);
    }
}
