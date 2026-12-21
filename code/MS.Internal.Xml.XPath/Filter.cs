// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173722-173752

internal class Filter : AstNode // TypeDefIndex: 1718
{
	// Fields
	private AstNode input; // 0x10
	private AstNode condition; // 0x18

	// Properties
	public override AstNode.AstType Type { get; }
	public override XPathResultType ReturnType { get; }
	public AstNode Input { get; }
	public AstNode Condition { get; }

	// Methods

	// RVA: 0x24EE028 Offset: 0x24EE028 VA: 0x24EE028
	public void .ctor(AstNode input, AstNode condition) { }

	// RVA: 0x24EE060 Offset: 0x24EE060 VA: 0x24EE060 Slot: 4
	public override AstNode.AstType get_Type() { }

	// RVA: 0x24EE068 Offset: 0x24EE068 VA: 0x24EE068 Slot: 5
	public override XPathResultType get_ReturnType() { }

	// RVA: 0x24EE070 Offset: 0x24EE070 VA: 0x24EE070
	public AstNode get_Input() { }

	// RVA: 0x24EE078 Offset: 0x24EE078 VA: 0x24EE078
	public AstNode get_Condition() { }
}

// Namespace: MS.Internal.Xml.XPath
