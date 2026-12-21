// namespace: ColorMine.ColorSpaces
// kind: interface
// source: dump.cs lines 552234-552269

public interface ICmyk : IColorSpace // TypeDefIndex: 10936
{
	// Properties
	public abstract double C { get; set; }
	public abstract double M { get; set; }
	public abstract double Y { get; set; }
	public abstract double K { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract double get_C();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void set_C(double value);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract double get_M();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void set_M(double value);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract double get_Y();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void set_Y(double value);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract double get_K();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void set_K(double value);
}

// Namespace: ColorMine.ColorSpaces
