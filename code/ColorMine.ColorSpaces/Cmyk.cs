// namespace: ColorMine.ColorSpaces
// kind: class
// source: dump.cs lines 552270-552332

public class Cmyk : ColorSpace, ICmyk, IColorSpace // TypeDefIndex: 10937
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE48520 Offset: 0xE48520 VA: 0xE48520
	private double <C>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE48530 Offset: 0xE48530 VA: 0xE48530
	private double <M>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE48540 Offset: 0xE48540 VA: 0xE48540
	private double <Y>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE48550 Offset: 0xE48550 VA: 0xE48550
	private double <K>k__BackingField; // 0x28

	// Properties
	public double C { get; set; }
	public double M { get; set; }
	public double Y { get; set; }
	public double K { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE628A8 Offset: 0xE628A8 VA: 0xE628A8
	// RVA: 0x1845C88 Offset: 0x1845C88 VA: 0x1845C88 Slot: 10
	public double get_C() { }

	[CompilerGeneratedAttribute] // RVA: 0xE628B8 Offset: 0xE628B8 VA: 0xE628B8
	// RVA: 0x1845C90 Offset: 0x1845C90 VA: 0x1845C90 Slot: 11
	public void set_C(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE628C8 Offset: 0xE628C8 VA: 0xE628C8
	// RVA: 0x1845C98 Offset: 0x1845C98 VA: 0x1845C98 Slot: 12
	public double get_M() { }

	[CompilerGeneratedAttribute] // RVA: 0xE628D8 Offset: 0xE628D8 VA: 0xE628D8
	// RVA: 0x1845CA0 Offset: 0x1845CA0 VA: 0x1845CA0 Slot: 13
	public void set_M(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE628E8 Offset: 0xE628E8 VA: 0xE628E8
	// RVA: 0x1845CA8 Offset: 0x1845CA8 VA: 0x1845CA8 Slot: 14
	public double get_Y() { }

	[CompilerGeneratedAttribute] // RVA: 0xE628F8 Offset: 0xE628F8 VA: 0xE628F8
	// RVA: 0x1845CB0 Offset: 0x1845CB0 VA: 0x1845CB0 Slot: 15
	public void set_Y(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62908 Offset: 0xE62908 VA: 0xE62908
	// RVA: 0x1845CB8 Offset: 0x1845CB8 VA: 0x1845CB8 Slot: 16
	public double get_K() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62918 Offset: 0xE62918 VA: 0xE62918
	// RVA: 0x1845CC0 Offset: 0x1845CC0 VA: 0x1845CC0 Slot: 17
	public void set_K(double value) { }

	// RVA: 0x1845CC8 Offset: 0x1845CC8 VA: 0x1845CC8 Slot: 8
	public override void Initialize(IRgb color) { }

	// RVA: 0x18460B0 Offset: 0x18460B0 VA: 0x18460B0 Slot: 9
	public override IRgb ToRgb() { }

	// RVA: 0x1846514 Offset: 0x1846514 VA: 0x1846514
	public void .ctor() { }
}

// Namespace: ColorMine.ColorSpaces.Conversions
