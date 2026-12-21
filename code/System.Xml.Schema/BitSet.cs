// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 193906-193971

internal sealed class BitSet // TypeDefIndex: 2130
{
	// Fields
	private int count; // 0x10
	private uint[] bits; // 0x18

	// Properties
	public int Count { get; }
	public bool Item { get; }
	public bool IsEmpty { get; }

	// Methods

	// RVA: 0x19523F8 Offset: 0x19523F8 VA: 0x19523F8
	private void .ctor() { }

	// RVA: 0x194DE8C Offset: 0x194DE8C VA: 0x194DE8C
	public void .ctor(int count) { }

	// RVA: 0x1952408 Offset: 0x1952408 VA: 0x1952408
	public int get_Count() { }

	// RVA: 0x194E2E0 Offset: 0x194E2E0 VA: 0x194E2E0
	public bool get_Item(int index) { }

	// RVA: 0x1952478 Offset: 0x1952478 VA: 0x1952478
	public void Clear() { }

	// RVA: 0x194E060 Offset: 0x194E060 VA: 0x194E060
	public void Set(int index) { }

	// RVA: 0x1952410 Offset: 0x1952410 VA: 0x1952410
	public bool Get(int index) { }

	// RVA: 0x1952580 Offset: 0x1952580 VA: 0x1952580
	public int NextSet(int startFrom) { }

	// RVA: 0x195262C Offset: 0x195262C VA: 0x195262C
	public void And(BitSet other) { }

	// RVA: 0x1952720 Offset: 0x1952720 VA: 0x1952720
	public void Or(BitSet other) { }

	// RVA: 0x19527D8 Offset: 0x19527D8 VA: 0x19527D8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x195281C Offset: 0x195281C VA: 0x195281C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x195297C Offset: 0x195297C VA: 0x195297C
	public BitSet Clone() { }

	// RVA: 0x1952A34 Offset: 0x1952A34 VA: 0x1952A34
	public bool get_IsEmpty() { }

	// RVA: 0x1952AA8 Offset: 0x1952AA8 VA: 0x1952AA8
	public bool Intersects(BitSet other) { }

	// RVA: 0x1952400 Offset: 0x1952400 VA: 0x1952400
	private int Subscript(int bitIndex) { }

	// RVA: 0x19524DC Offset: 0x19524DC VA: 0x19524DC
	private void EnsureLength(int nRequiredLength) { }
}

// Namespace: System.Xml.Schema
