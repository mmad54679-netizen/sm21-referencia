namespace ColorMine.ColorSpaces.Comparisons;

public class CmcComparison : IDeltaEComparison, IColorSpaceComparison
{
	public const double DefaultLightness = 2.0;

	public const double DefaultChroma = 1.0;

	private readonly double _lightness;

	private readonly double _chroma;

	public CmcComparison()
	{
		throw null;
	}

	public CmcComparison(double lightness = 2.0, double chroma = 1.0)
	{
		throw null;
	}

	public double Compare(IColorSpace colorA, IColorSpace colorB)
	{
		throw null;
	}

	private static double DistanceDivided(double a, double dividend)
	{
		throw null;
	}
}
