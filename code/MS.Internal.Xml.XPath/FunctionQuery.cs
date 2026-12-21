// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173955-173985

internal sealed class FunctionQuery : ExtensionQuery // TypeDefIndex: 1725
{
	// Fields
	private IList<Query> args; // 0x38
	private IXsltContextFunction function; // 0x40

	// Properties
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24EF154 Offset: 0x24EF154 VA: 0x24EF154
	public void .ctor(string prefix, string name, List<Query> args) { }

	// RVA: 0x24EF19C Offset: 0x24EF19C VA: 0x24EF19C
	private void .ctor(FunctionQuery other) { }

	// RVA: 0x24EF37C Offset: 0x24EF37C VA: 0x24EF37C Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24EF834 Offset: 0x24EF834 VA: 0x24EF834 Slot: 14
	public override object Evaluate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24EFD18 Offset: 0x24EFD18 VA: 0x24EFD18 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24EFDDC Offset: 0x24EFDDC VA: 0x24EFDDC Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
