// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174440-174469

internal class Operand : AstNode // TypeDefIndex: 1738
{
	// Fields
	private XPathResultType type; // 0x10
	private object val; // 0x18

	// Properties
	public override AstNode.AstType Type { get; }
	public override XPathResultType ReturnType { get; }
	public object OperandValue { get; }

	// Methods

	// RVA: 0x24F4DD8 Offset: 0x24F4DD8 VA: 0x24F4DD8
	public void .ctor(string val) { }

	// RVA: 0x24F4E0C Offset: 0x24F4E0C VA: 0x24F4E0C
	public void .ctor(double val) { }

	// RVA: 0x24F4E84 Offset: 0x24F4E84 VA: 0x24F4E84 Slot: 4
	public override AstNode.AstType get_Type() { }

	// RVA: 0x24F4E8C Offset: 0x24F4E8C VA: 0x24F4E8C Slot: 5
	public override XPathResultType get_ReturnType() { }

	// RVA: 0x24F4E94 Offset: 0x24F4E94 VA: 0x24F4E94
	public object get_OperandValue() { }
}

// Namespace: MS.Internal.Xml.XPath
