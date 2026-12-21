// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194461-194495

internal abstract class InteriorNode : SyntaxTreeNode // TypeDefIndex: 2148
{
	// Fields
	private SyntaxTreeNode leftChild; // 0x10
	private SyntaxTreeNode rightChild; // 0x18

	// Properties
	public SyntaxTreeNode LeftChild { get; set; }
	public SyntaxTreeNode RightChild { get; set; }

	// Methods

	// RVA: 0x15FBBC8 Offset: 0x15FBBC8 VA: 0x15FBBC8
	public SyntaxTreeNode get_LeftChild() { }

	// RVA: 0x15FBBD0 Offset: 0x15FBBD0 VA: 0x15FBBD0
	public void set_LeftChild(SyntaxTreeNode value) { }

	// RVA: 0x15FBBD8 Offset: 0x15FBBD8 VA: 0x15FBBD8
	public SyntaxTreeNode get_RightChild() { }

	// RVA: 0x15FBBE0 Offset: 0x15FBBE0 VA: 0x15FBBE0
	public void set_RightChild(SyntaxTreeNode value) { }

	// RVA: 0x15FBBE8 Offset: 0x15FBBE8 VA: 0x15FBBE8
	protected void ExpandTreeNoRecursive(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	// RVA: 0x15FBD84 Offset: 0x15FBD84 VA: 0x15FBD84 Slot: 4
	public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	// RVA: 0x15FBDF8 Offset: 0x15FBDF8 VA: 0x15FBDF8
	protected void .ctor() { }
}

// Namespace: System.Xml.Schema
