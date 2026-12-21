// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 336305-336345

public class RangeHeaderValue : ICloneable // TypeDefIndex: 5592
{
	// Fields
	private List<RangeItemHeaderValue> ranges; // 0x10
	private string unit; // 0x18

	// Properties
	public ICollection<RangeItemHeaderValue> Ranges { get; }
	public string Unit { get; }

	// Methods

	// RVA: 0x1C172F0 Offset: 0x1C172F0 VA: 0x1C172F0
	public void .ctor() { }

	// RVA: 0x1C1734C Offset: 0x1C1734C VA: 0x1C1734C
	private void .ctor(RangeHeaderValue source) { }

	// RVA: 0x1C174DC Offset: 0x1C174DC VA: 0x1C174DC
	public ICollection<RangeItemHeaderValue> get_Ranges() { }

	// RVA: 0x1C17550 Offset: 0x1C17550 VA: 0x1C17550
	public string get_Unit() { }

	// RVA: 0x1C17558 Offset: 0x1C17558 VA: 0x1C17558 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C175B8 Offset: 0x1C175B8 VA: 0x1C175B8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C17688 Offset: 0x1C17688 VA: 0x1C17688 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C1770C Offset: 0x1C1770C VA: 0x1C1770C
	public static bool TryParse(string input, out RangeHeaderValue parsedValue) { }

	// RVA: 0x1C17D2C Offset: 0x1C17D2C VA: 0x1C17D2C Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http.Headers
