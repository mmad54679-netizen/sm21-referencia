// namespace: ColorMine.ColorSpaces
// kind: class
// source: dump.cs lines 551939-551990

public class Lab : ColorSpace, ILab, IColorSpace // TypeDefIndex: 10929
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE48460 Offset: 0xE48460 VA: 0xE48460
	private double <L>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE48470 Offset: 0xE48470 VA: 0xE48470
	private double <A>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE48480 Offset: 0xE48480 VA: 0xE48480
	private double <B>k__BackingField; // 0x20

	// Properties
	public double L { get; set; }
	public double A { get; set; }
	public double B { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE62728 Offset: 0xE62728 VA: 0xE62728
	// RVA: 0x184988C Offset: 0x184988C VA: 0x184988C Slot: 10
	public double get_L() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62738 Offset: 0xE62738 VA: 0xE62738
	// RVA: 0x1849894 Offset: 0x1849894 VA: 0x1849894 Slot: 11
	public void set_L(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62748 Offset: 0xE62748 VA: 0xE62748
	// RVA: 0x184989C Offset: 0x184989C VA: 0x184989C Slot: 12
	public double get_A() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62758 Offset: 0xE62758 VA: 0xE62758
	// RVA: 0x18498A4 Offset: 0x18498A4 VA: 0x18498A4 Slot: 13
	public void set_A(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62768 Offset: 0xE62768 VA: 0xE62768
	// RVA: 0x18498AC Offset: 0x18498AC VA: 0x18498AC Slot: 14
	public double get_B() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62778 Offset: 0xE62778 VA: 0xE62778
	// RVA: 0x18498B4 Offset: 0x18498B4 VA: 0x18498B4 Slot: 15
	public void set_B(double value) { }

	// RVA: 0x18498BC Offset: 0x18498BC VA: 0x18498BC Slot: 8
	public override void Initialize(IRgb color) { }

	// RVA: 0x18498CC Offset: 0x18498CC VA: 0x18498CC Slot: 9
	public override IRgb ToRgb() { }

	// RVA: 0x18486B4 Offset: 0x18486B4 VA: 0x18486B4
	public void .ctor() { }
}

// Namespace: ColorMine.ColorSpaces
