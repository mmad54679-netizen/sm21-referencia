// namespace: ColorMine.ColorSpaces
// kind: class
// source: dump.cs lines 551640-551666

public abstract class ColorSpace : IColorSpace // TypeDefIndex: 10921
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void Initialize(IRgb color);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract IRgb ToRgb();

	// RVA: 0x184651C Offset: 0x184651C VA: 0x184651C Slot: 7
	public double Compare(IColorSpace compareToValue, IColorSpaceComparison comparer) { }

	// RVA: -1 Offset: -1 Slot: 6
	public T To<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193E058 Offset: 0x193E058 VA: 0x193E058
	|-ColorSpace.To<Rgb>
	|-ColorSpace.To<object>
	*/

	// RVA: 0x1845C80 Offset: 0x1845C80 VA: 0x1845C80
	protected void .ctor() { }
}

// Namespace: ColorMine.ColorSpaces
