// namespace: ColorMine.ColorSpaces
// kind: class
// source: dump.cs lines 552020-552071

public class Lch : ColorSpace, ILch, IColorSpace // TypeDefIndex: 10931
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE48490 Offset: 0xE48490 VA: 0xE48490
	private double <L>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE484A0 Offset: 0xE484A0 VA: 0xE484A0
	private double <C>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE484B0 Offset: 0xE484B0 VA: 0xE484B0
	private double <H>k__BackingField; // 0x20

	// Properties
	public double L { get; set; }
	public double C { get; set; }
	public double H { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE62788 Offset: 0xE62788 VA: 0xE62788
	// RVA: 0x18498D0 Offset: 0x18498D0 VA: 0x18498D0 Slot: 10
	public double get_L() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62798 Offset: 0xE62798 VA: 0xE62798
	// RVA: 0x18498D8 Offset: 0x18498D8 VA: 0x18498D8 Slot: 11
	public void set_L(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE627A8 Offset: 0xE627A8 VA: 0xE627A8
	// RVA: 0x18498E0 Offset: 0x18498E0 VA: 0x18498E0 Slot: 12
	public double get_C() { }

	[CompilerGeneratedAttribute] // RVA: 0xE627B8 Offset: 0xE627B8 VA: 0xE627B8
	// RVA: 0x18498E8 Offset: 0x18498E8 VA: 0x18498E8 Slot: 13
	public void set_C(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE627C8 Offset: 0xE627C8 VA: 0xE627C8
	// RVA: 0x18498F0 Offset: 0x18498F0 VA: 0x18498F0 Slot: 14
	public double get_H() { }

	[CompilerGeneratedAttribute] // RVA: 0xE627D8 Offset: 0xE627D8 VA: 0xE627D8
	// RVA: 0x18498F8 Offset: 0x18498F8 VA: 0x18498F8 Slot: 15
	public void set_H(double value) { }

	// RVA: 0x1849900 Offset: 0x1849900 VA: 0x1849900 Slot: 8
	public override void Initialize(IRgb color) { }

	// RVA: 0x1849910 Offset: 0x1849910 VA: 0x1849910 Slot: 9
	public override IRgb ToRgb() { }

	// RVA: 0x1849914 Offset: 0x1849914 VA: 0x1849914
	public void .ctor() { }
}

// Namespace: ColorMine.ColorSpaces
