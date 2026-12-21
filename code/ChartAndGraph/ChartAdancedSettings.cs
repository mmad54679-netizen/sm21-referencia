// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 575878-575912

internal class ChartAdancedSettings // TypeDefIndex: 11633
{
	// Fields
	private static ChartAdancedSettings mInstance; // 0x0
	private static string[] FractionDigits; // 0x8
	[RangeAttribute] // RVA: 0xE49E34 Offset: 0xE49E34 VA: 0xE49E34
	public int ValueFractionDigits; // 0x10
	[RangeAttribute] // RVA: 0xE49E4C Offset: 0xE49E4C VA: 0xE49E4C
	public int AxisFractionDigits; // 0x14

	// Properties
	public static ChartAdancedSettings Instance { get; }

	// Methods

	// RVA: 0x1D5BF3C Offset: 0x1D5BF3C VA: 0x1D5BF3C
	public static ChartAdancedSettings get_Instance() { }

	// RVA: 0x1D5D0D4 Offset: 0x1D5D0D4 VA: 0x1D5D0D4
	private string InnerFormat(string format, double val) { }

	// RVA: 0x1D5D1C8 Offset: 0x1D5D1C8 VA: 0x1D5D1C8
	private string getFormat(int value) { }

	// RVA: 0x1D5C008 Offset: 0x1D5C008 VA: 0x1D5C008
	public string FormatFractionDigits(int digits, double val) { }

	// RVA: 0x1D5D0C4 Offset: 0x1D5D0C4 VA: 0x1D5D0C4
	public void .ctor() { }

	// RVA: 0x1D5D298 Offset: 0x1D5D298 VA: 0x1D5D298
	private static void .cctor() { }
}

// Namespace: ChartAndGraph
