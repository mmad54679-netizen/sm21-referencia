// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194433-194460

internal class NamespaceListNode : SyntaxTreeNode // TypeDefIndex: 2147
{
	// Fields
	protected NamespaceList namespaceList; // 0x10
	protected object particle; // 0x18

	// Properties
	public override bool IsNullable { get; }

	// Methods

	// RVA: 0x15FE320 Offset: 0x15FE320 VA: 0x15FE320
	public void .ctor(NamespaceList namespaceList, object particle) { }

	// RVA: 0x15FE358 Offset: 0x15FE358 VA: 0x15FE358 Slot: 8
	public virtual ICollection GetResolvedSymbols(SymbolsDictionary symbols) { }

	// RVA: 0x15FE37C Offset: 0x15FE37C VA: 0x15FE37C Slot: 4
	public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	// RVA: 0x15FE7B8 Offset: 0x15FE7B8 VA: 0x15FE7B8 Slot: 5
	public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	// RVA: 0x15FE818 Offset: 0x15FE818 VA: 0x15FE818 Slot: 6
	public override bool get_IsNullable() { }
}

// Namespace: System.Xml.Schema
