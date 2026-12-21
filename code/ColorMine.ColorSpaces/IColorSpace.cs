// namespace: ColorMine.ColorSpaces
// kind: interface
// source: dump.cs lines 551612-551635

public interface IColorSpace // TypeDefIndex: 10919
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void Initialize(IRgb color);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract IRgb ToRgb();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract T To<T>();
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IColorSpace.To<Lab>
	|-IColorSpace.To<object>
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public abstract double Compare(IColorSpace compareToValue, IColorSpaceComparison comparer);
}

// Namespace: ColorMine.ColorSpaces
