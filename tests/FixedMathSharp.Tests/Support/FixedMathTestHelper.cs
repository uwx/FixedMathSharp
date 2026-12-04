using System;
using System.Runtime.CompilerServices;

using Xunit;

namespace FixedMathSharp.Tests;

internal static class FixedMathTestHelper
{
    private static readonly Fixed64 RelativeTolerance = Fixed64.FromDouble(0.0001); // 0.01%

    /// <summary>
    /// Measures a warmed operation behind a JIT optimization boundary.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long MeasureWarmedAllocations(Action operation)
    {
        operation();
        long before = GC.GetAllocatedBytesForCurrentThread();
        operation();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    /// <summary>
    /// Asserts that the difference between the expected and actual values is within the specified relative tolerance.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="tolerance">The relative tolerance to apply.</param>
    /// <param name="message">Optional message for assertion failures.</param>
    public static void AssertWithinRelativeTolerance(
        Fixed64 expected,
        Fixed64 actual,
        Fixed64? tolerance = null,
        string message = "")
    {
        var difference = (actual - expected).Abs();
        var allowedError = expected.Abs() * (tolerance ?? RelativeTolerance);

        Assert.True(difference <= allowedError,
            string.IsNullOrWhiteSpace(message)
                ? $"Relative error {difference} exceeds tolerance of {allowedError} for expected value {expected}."
                : message);
    }

    /// <summary>
    /// Asserts that a given <see cref="Fixed64"/> value falls within a specified range [min, max].
    /// If the value is outside the range, the test fails with the provided error message.
    /// </summary>
    /// <param name="value">The <see cref="Fixed64"/> value to check.</param>
    /// <param name="min">The minimum bound of the range.</param>
    /// <param name="max">The maximum bound of the range.</param>
    /// <param name="message">
    /// An optional message to display if the assertion fails.
    /// </param>
    public static void AssertWithinRange(
        Fixed64 value,
        Fixed64 min,
        Fixed64 max,
        string message = "")
    {
        Assert.True(value >= min && value <= max,
            string.IsNullOrWhiteSpace(message)
                ? $"Value {value} is not within the range [{min}, {max}]."
                : message);
    }

    /// <summary>
    /// Asserts that every component of <paramref name="actual"/> is within <paramref name="rawTolerance"/> raw units of <paramref name="expected"/>.
    /// </summary>
    /// <remarks>Use for values produced through trigonometric rotation factories, whose last raw bits depend on the π constant.</remarks>
    public static void AssertVectorWithinRaw(Vector3d expected, Vector3d actual, long rawTolerance)
    {
        AssertRawWithin(expected.X, actual.X, rawTolerance, "X", expected, actual);
        AssertRawWithin(expected.Y, actual.Y, rawTolerance, "Y", expected, actual);
        AssertRawWithin(expected.Z, actual.Z, rawTolerance, "Z", expected, actual);
    }

    /// <inheritdoc cref="AssertVectorWithinRaw(Vector3d, Vector3d, long)"/>
    public static void AssertVectorWithinRaw(Vector2d expected, Vector2d actual, long rawTolerance)
    {
        AssertRawWithin(expected.X, actual.X, rawTolerance, "X", expected, actual);
        AssertRawWithin(expected.Y, actual.Y, rawTolerance, "Y", expected, actual);
    }

    /// <summary>Asserts that two scalars are within <paramref name="rawTolerance"/> raw units of each other.</summary>
    public static void AssertWithinRaw(Fixed64 expected, Fixed64 actual, long rawTolerance)
    {
        AssertRawWithin(expected, actual, rawTolerance, "value", expected, actual);
    }

    private static void AssertRawWithin(Fixed64 expected, Fixed64 actual, long rawTolerance, string component, object expectedValue, object actualValue)
    {
        long difference = Math.Abs(unchecked(expected.rawValue - actual.rawValue));
        Assert.True(
            difference <= rawTolerance,
            $"{component} differs by {difference} raw (tolerance {rawTolerance}). Expected {expectedValue}, actual {actualValue}.");
    }
}
