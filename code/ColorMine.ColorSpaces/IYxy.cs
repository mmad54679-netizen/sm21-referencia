// namespace: ColorMine.ColorSpaces
// kind: interface
// source: dump.cs lines 552072-552100

public interface IYxy : IColorSpace // TypeDefIndex: 10932
{
	// Properties
	public abstract double Y1 { get; set; }
	public abstract double X { get; set; }
	public abstract double Y2 { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract double get_Y1();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void set_Y1(double value);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract double get_X();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void set_X(double value);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract double get_Y2();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void set_Y2(double value);
}

// Namespace: ColorMine.ColorSpaces
