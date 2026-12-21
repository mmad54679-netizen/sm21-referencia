// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194377-194401

internal abstract class SyntaxTreeNode // TypeDefIndex: 2145
{
	// Properties
	public abstract bool IsNullable { get; }
	public virtual bool IsRangeNode { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract bool get_IsNullable();

	// RVA: 0x1913D74 Offset: 0x1913D74 VA: 0x1913D74 Slot: 7
	public virtual bool get_IsRangeNode() { }

	// RVA: 0x1913D7C Offset: 0x1913D7C VA: 0x1913D7C
	protected void .ctor() { }
}

// Namespace: System.Xml.Schema
