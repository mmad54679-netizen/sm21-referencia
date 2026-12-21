using ColorMine.ColorSpaces.Comparisons;

namespace ColorMine.ColorSpaces;

public abstract class ColorSpace : IColorSpace
{
	public abstract void Initialize(IRgb color);

	public abstract IRgb ToRgb();

	public double Compare(IColorSpace compareToValue, IColorSpaceComparison comparer)
	{
		throw null;
	}

	public T To<T>() where T : IColorSpace, new()
	{
		throw null;
	}

	protected ColorSpace()
	{
		throw null;
	}
}
