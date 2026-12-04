//=======================================================================
// WideRadialGeometry.cs
//=======================================================================
// MIT License, Copyright (c) 2024-present David Oravsky (mrdav30)
// See LICENSE file in the project root for full license information.
//=======================================================================

namespace FixedMathSharp.Geometry;

/// <summary>
/// Owns exact scalar reductions used by radial geometry.
/// </summary>
internal static class WideRadialGeometry
{
    internal static bool TryGetSphereSlabCrossSectionRadius(
        Fixed64 sphereCenter,
        Fixed64 sphereRadius,
        Fixed64 slabCenter,
        Fixed64 slabHalfThickness,
        out Fixed64 crossSectionRadius)
    {
        ulong centerDistance = sphereCenter.rawValue >= slabCenter.rawValue
            ? unchecked((ulong)sphereCenter.rawValue - (ulong)slabCenter.rawValue)
            : unchecked((ulong)slabCenter.rawValue - (ulong)sphereCenter.rawValue);
        ulong halfThickness = (ulong)slabHalfThickness.rawValue;
        ulong offset = centerDistance > halfThickness
            ? centerDistance - halfThickness
            : 0UL;
        if (offset > (ulong)sphereRadius.rawValue)
        {
            crossSectionRadius = Fixed64.Zero;
            return false;
        }

        return TryGetCircleCrossSectionRadius(
            sphereRadius,
            Fixed64.FromRaw((long)offset),
            out crossSectionRadius);
    }

    internal static bool TryGetCircleCrossSectionRadius(
        Fixed64 radius,
        Fixed64 offset,
        out Fixed64 crossSectionRadius)
    {
        Signed192 radiusRaw = Signed192.Signed(radius.rawValue);
        Signed192 offsetRaw = Signed192.Signed(offset.rawValue);
        Signed320 squaredRadius = WideArithmetic.MultiplySigned192(radiusRaw, radiusRaw);
        Signed320 squaredOffset = WideArithmetic.MultiplySigned192(offsetRaw, offsetRaw);
        Signed320 squaredCrossSection = WideArithmetic.SubtractSigned320(squaredRadius, squaredOffset);
        if (squaredCrossSection.Sign < 0)
        {
            crossSectionRadius = Fixed64.Zero;
            return false;
        }

        Signed192 root = WideArithmetic.GetFloorSquareRoot(
            squaredCrossSection,
            out Signed192 remainder);
        WideArithmetic.GetMagnitude(root, out _, out _, out ulong rawRadius);
        if (WideArithmetic.CompareMagnitude(remainder, root) > 0)
            rawRadius++;

        crossSectionRadius = Fixed64.FromRaw((long)rawRadius);
        return true;
    }
}
