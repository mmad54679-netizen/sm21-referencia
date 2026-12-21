// namespace: (global)
// kind: class
// source: dump.cs lines 57003-57039

private class NumberFormatter.CustomInfo // TypeDefIndex: 382
{
	// Fields
	public bool UseGroup; // 0x10
	public int DecimalDigits; // 0x14
	public int DecimalPointPos; // 0x18
	public int DecimalTailSharpDigits; // 0x1C
	public int IntegerDigits; // 0x20
	public int IntegerHeadSharpDigits; // 0x24
	public int IntegerHeadPos; // 0x28
	public bool UseExponent; // 0x2C
	public int ExponentDigits; // 0x30
	public int ExponentTailSharpDigits; // 0x34
	public bool ExponentNegativeSignOnly; // 0x38
	public int DividePlaces; // 0x3C
	public int Percents; // 0x40
	public int Permilles; // 0x44

	// Methods

	// RVA: 0x1FE2574 Offset: 0x1FE2574 VA: 0x1FE2574
	public static void GetActiveSection(string format, ref bool positive, bool zero, ref int offset, ref int length) { }

	// RVA: 0x1FE2860 Offset: 0x1FE2860 VA: 0x1FE2860
	public static NumberFormatter.CustomInfo Parse(string format, int offset, int length, NumberFormatInfo nfi) { }

	// RVA: 0x1FE307C Offset: 0x1FE307C VA: 0x1FE307C
	public string Format(string format, int offset, int length, NumberFormatInfo nfi, bool positive, StringBuilder sb_int, StringBuilder sb_dec, StringBuilder sb_exp) { }

	// RVA: 0x1FE3A38 Offset: 0x1FE3A38 VA: 0x1FE3A38
	public void .ctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E7FC Offset: 0xD8E7FC VA: 0xD8E7FC
[ClassInterfaceAttribute] // RVA: 0xD8E7FC Offset: 0xD8E7FC VA: 0xD8E7FC
[Serializable]
