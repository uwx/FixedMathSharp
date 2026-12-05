using Xunit;

namespace FixedMathSharp.Tests;

/// <summary>
/// NFMW recorded time trials replay through these exact bits. Each expectation below is the result of the
/// fork's numerics before the upstream merge of 2026-12-04, which rounded and approximated differently by a
/// raw unit or a few. Changing any of them desyncs every recorded replay: do not "fix" these to match
/// upstream without versioning the replays.
/// </summary>
public class Fixed64ForkParityTests
{
    private static Fixed64 R(long raw) => Fixed64.FromRaw(raw);

    [Fact]
    public void Multiply_ExactTie_RoundsUp()
    {
        // 3 raw * 0.5 = 1.5 raw. Upstream rounds ties to even (2, 2, -2, -2); the fork rounds the half bit up.
        Assert.Equal(2L, (R(3) * Fixed64.Half).rawValue);
        Assert.Equal(3L, (R(5) * Fixed64.Half).rawValue);
        Assert.Equal(-1L, (R(-3) * Fixed64.Half).rawValue);
        Assert.Equal(-2L, (R(-5) * Fixed64.Half).rawValue);
    }

    [Fact]
    public void Divide_ExactTie_RoundsAwayFromZero()
    {
        var two = new Fixed64(2);

        Assert.Equal(2L, (R(3) / two).rawValue);
        Assert.Equal(-2L, (R(-3) / two).rawValue);
        Assert.Equal(3L, (R(5) / two).rawValue);
        Assert.Equal(2L, (R(3) / 2).rawValue);
    }

    [Fact]
    public void Constants_KeepTheForkRawValues()
    {
        Assert.Equal(0x1921FB545L, Fixed64.HalfPi.rawValue);
        Assert.Equal(0x394BB834C8L, Fixed64.Rad2Deg.rawValue);
        Assert.Equal(0x477D1A9L, Fixed64.Deg2Rad.rawValue);
        Assert.Equal(0xB17217F8L, Fixed64.Ln2.rawValue);
    }

    [Fact]
    public void LongConversion_Floors()
    {
        Assert.Equal(-1L, (long)R(-1));
        Assert.Equal(-320L, (long)R(unchecked((long)0xFFFFFEC080000020UL)));
        Assert.Equal(-319, (int)R(unchecked((long)0xFFFFFEC080000020UL)));
    }

    [Theory]
    [InlineData(0x100000000L, 0x8A51407FL, 0x18EB245CDL, 0xC90FDAA2L, 0x477D1A9L, 0x394BB834C8L)]
    [InlineData(0x180000001L, 0x121BD550L, 0xE19F6A93DL, 0xFB985E94L, 0x6B3BA7EL, 0x55F1944F65L)]
    [InlineData(0x123456789L, 0x6B6BBC24L, 0x229C70856L, 0xD989C122L, 0x515696DL, 0x41309AF8C6L)]
    public void Trigonometry_MatchesTheFork(long input, long cos, long tan, long atan, long degToRad, long radToDeg)
    {
        var x = R(input);

        Assert.Equal(cos, FixedMath.Cos(x).rawValue);
        Assert.Equal(tan, FixedMath.Tan(x).rawValue);
        Assert.Equal(atan, FixedMath.Atan(x).rawValue);
        Assert.Equal(degToRad, FixedMath.DegToRad(x).rawValue);
        Assert.Equal(radToDeg, FixedMath.RadToDeg(x).rawValue);
    }

    [Fact]
    public void Trigonometry_NegativeInput_MatchesTheFork()
    {
        var x = R(unchecked((long)0xFFFFFFFDB97531FFUL));

        Assert.Equal(unchecked((long)0xFFFFFFFF5A2679EFUL), FixedMath.Cos(x).rawValue);
        Assert.Equal(0x12D03C4EBL, FixedMath.Tan(x).rawValue);
        Assert.Equal(unchecked((long)0xFFFFFFFED7DF6127UL), FixedMath.Atan(x).rawValue);
        Assert.Equal(unchecked((long)0xFFFFFFFFF5D52D2AUL), FixedMath.DegToRad(x).rawValue);
        Assert.Equal(unchecked((long)0xFFFFFF7D9ECA4B8DUL), FixedMath.RadToDeg(x).rawValue);
    }

    [Fact]
    public void InverseTrigonometry_MatchesTheFork()
    {
        Assert.Equal(0x299E67BDAL, FixedMath.Atan2(new Fixed64(3), new Fixed64(-5)).rawValue);
        Assert.Equal(0x4E14AA10L, FixedMath.Asin(R(0x4CCCCCCDL)).rawValue);
        Assert.Equal(0x1441F5EC4L, FixedMath.Acos(R(0x4CCCCCCDL)).rawValue);
    }

    [Fact]
    public void Vector3d_NormalizedAndMidpoint_MatchTheFork()
    {
        var v = new Vector3d(R(0x30000000000L), R(-0x1F0000001L), R(0x7B000000FL));
        var n = v.Normalized;

        Assert.Equal(0xFFFC822FL, n.X.rawValue);
        Assert.Equal(unchecked((long)0xFFFFFFFFFF5AACECUL), n.Y.rawValue);
        Assert.Equal(0x28FF70EL, n.Z.rawValue);

        var mid = Vector3d.Midpoint(v, new Vector3d(R(0x12345L), R(1), R(-3)));

        Assert.Equal(0x180000091A3L, mid.X.rawValue);
        Assert.Equal(unchecked((long)0xFFFFFFFF08000000UL), mid.Y.rawValue);
        Assert.Equal(0x3D8000006L, mid.Z.rawValue);
    }
}
