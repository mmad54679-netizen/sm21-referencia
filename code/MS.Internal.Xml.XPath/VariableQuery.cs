// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175045-175074

internal sealed class VariableQuery : ExtensionQuery // TypeDefIndex: 1757
{
	// Fields
	private IXsltContextVariable variable; // 0x38

	// Properties
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24F6AF8 Offset: 0x24F6AF8 VA: 0x24F6AF8
	public void .ctor(string name, string prefix) { }

	// RVA: 0x24F99D8 Offset: 0x24F99D8 VA: 0x24F99D8
	private void .ctor(VariableQuery other) { }

	// RVA: 0x24F9A0C Offset: 0x24F9A0C VA: 0x24F9A0C Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24F9AD8 Offset: 0x24F9AD8 VA: 0x24F9AD8 Slot: 14
	public override object Evaluate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24F9BD0 Offset: 0x24F9BD0 VA: 0x24F9BD0 Slot: 16
	public override XPathResultType get_StaticType() { }

	// RVA: 0x24F9C44 Offset: 0x24F9C44 VA: 0x24F9C44 Slot: 6
	public override XPathNodeIterator Clone() { }
}

// Namespace: MS.Internal.Xml.XPath
