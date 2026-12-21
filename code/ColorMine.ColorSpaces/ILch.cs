// namespace: ColorMine.ColorSpaces
// kind: interface
// source: dump.cs lines 551991-552019

public interface ILch : IColorSpace // TypeDefIndex: 10930
{
	// Properties
	public abstract double L { get; set; }
	public abstract double C { get; set; }
	public abstract double H { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract double get_L();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void set_L(double value);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract double get_C();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void set_C(double value);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract double get_H();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void set_H(double value);
}

// Namespace: ColorMine.ColorSpaces
