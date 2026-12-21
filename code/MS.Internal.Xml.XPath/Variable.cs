// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175014-175044

internal class Variable : AstNode // TypeDefIndex: 1756
{
	// Fields
	private string localname; // 0x10
	private string prefix; // 0x18

	// Properties
	public override AstNode.AstType Type { get; }
	public override XPathResultType ReturnType { get; }
	public string Localname { get; }
	public string Prefix { get; }

	// Methods

	// RVA: 0x24F9980 Offset: 0x24F9980 VA: 0x24F9980
	public void .ctor(string name, string prefix) { }

	// RVA: 0x24F99B8 Offset: 0x24F99B8 VA: 0x24F99B8 Slot: 4
	public override AstNode.AstType get_Type() { }

	// RVA: 0x24F99C0 Offset: 0x24F99C0 VA: 0x24F99C0 Slot: 5
	public override XPathResultType get_ReturnType() { }

	// RVA: 0x24F99C8 Offset: 0x24F99C8 VA: 0x24F99C8
	public string get_Localname() { }

	// RVA: 0x24F99D0 Offset: 0x24F99D0 VA: 0x24F99D0
	public string get_Prefix() { }
}

// Namespace: MS.Internal.Xml.XPath
