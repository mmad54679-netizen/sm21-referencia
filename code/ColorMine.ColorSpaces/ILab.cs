// namespace: ColorMine.ColorSpaces
// kind: interface
// source: dump.cs lines 551910-551938

public interface ILab : IColorSpace // TypeDefIndex: 10928
{
	// Properties
	public abstract double L { get; set; }
	public abstract double A { get; set; }
	public abstract double B { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract double get_L();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void set_L(double value);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract double get_A();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void set_A(double value);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract double get_B();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void set_B(double value);
}

// Namespace: ColorMine.ColorSpaces
