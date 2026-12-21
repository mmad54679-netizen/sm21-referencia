// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194611-194651

internal sealed class LeafRangeNode : LeafNode // TypeDefIndex: 2155
{
	// Fields
	private Decimal min; // 0x14
	private Decimal max; // 0x24
	private BitSet nextIteration; // 0x38

	// Properties
	public Decimal Max { get; }
	public Decimal Min { get; }
	public BitSet NextIteration { get; set; }
	public override bool IsRangeNode { get; }

	// Methods

	// RVA: 0x15FC708 Offset: 0x15FC708 VA: 0x15FC708
	public void .ctor(Decimal min, Decimal max) { }

	// RVA: 0x15FC764 Offset: 0x15FC764 VA: 0x15FC764
	public void .ctor(int pos, Decimal min, Decimal max) { }

	// RVA: 0x15FC7C0 Offset: 0x15FC7C0 VA: 0x15FC7C0
	public Decimal get_Max() { }

	// RVA: 0x15FC7D0 Offset: 0x15FC7D0 VA: 0x15FC7D0
	public Decimal get_Min() { }

	// RVA: 0x15FC7E0 Offset: 0x15FC7E0 VA: 0x15FC7E0
	public BitSet get_NextIteration() { }

	// RVA: 0x15FC7E8 Offset: 0x15FC7E8 VA: 0x15FC7E8
	public void set_NextIteration(BitSet value) { }

	// RVA: 0x15FC7F0 Offset: 0x15FC7F0 VA: 0x15FC7F0 Slot: 7
	public override bool get_IsRangeNode() { }

	// RVA: 0x15FC7F8 Offset: 0x15FC7F8 VA: 0x15FC7F8 Slot: 4
	public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }
}

// Namespace: System.Xml.Schema
