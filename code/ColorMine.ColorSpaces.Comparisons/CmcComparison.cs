// namespace: ColorMine.ColorSpaces.Comparisons
// kind: class
// source: dump.cs lines 552467-552490

public class CmcComparison : IDeltaEComparison, IColorSpaceComparison // TypeDefIndex: 10947
{
	// Fields
	public const double DefaultLightness = 2;
	public const double DefaultChroma = 1;
	private readonly double _lightness; // 0x10
	private readonly double _chroma; // 0x18

	// Methods

	// RVA: 0x1846CB4 Offset: 0x1846CB4 VA: 0x1846CB4
	public void .ctor() { }

	// RVA: 0x1846CE4 Offset: 0x1846CE4 VA: 0x1846CE4
	public void .ctor(double lightness = 2, double chroma = 1) { }

	// RVA: 0x1846D1C Offset: 0x1846D1C VA: 0x1846D1C Slot: 4
	public double Compare(IColorSpace colorA, IColorSpace colorB) { }

	// RVA: 0x18471DC Offset: 0x18471DC VA: 0x18471DC
	private static double DistanceDivided(double a, double dividend) { }
}

// Namespace: ColorMine.ColorSpaces.Comparisons
