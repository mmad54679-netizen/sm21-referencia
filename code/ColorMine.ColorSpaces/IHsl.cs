// namespace: ColorMine.ColorSpaces
// kind: interface
// source: dump.cs lines 551829-551857

public interface IHsl : IColorSpace // TypeDefIndex: 10926
{
	// Properties
	public abstract double H { get; set; }
	public abstract double S { get; set; }
	public abstract double L { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract double get_H();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void set_H(double value);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract double get_S();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void set_S(double value);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract double get_L();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void set_L(double value);
}

// Namespace: ColorMine.ColorSpaces
