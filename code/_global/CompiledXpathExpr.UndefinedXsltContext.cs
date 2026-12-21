// namespace: (global)
// kind: class
// source: dump.cs lines 173459-173492

private class CompiledXpathExpr.UndefinedXsltContext : XsltContext // TypeDefIndex: 1710
{
	// Fields
	private IXmlNamespaceResolver nsResolver; // 0x50

	// Properties
	public override string DefaultNamespace { get; }
	public override bool Whitespace { get; }

	// Methods

	// RVA: 0x24ECC30 Offset: 0x24ECC30 VA: 0x24ECC30
	public void .ctor(IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x24ECC60 Offset: 0x24ECC60 VA: 0x24ECC60 Slot: 9
	public override string get_DefaultNamespace() { }

	// RVA: 0x24ECCB0 Offset: 0x24ECCB0 VA: 0x24ECCB0 Slot: 16
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x24ECDC8 Offset: 0x24ECDC8 VA: 0x24ECDC8 Slot: 18
	public override IXsltContextVariable ResolveVariable(string prefix, string name) { }

	// RVA: 0x24ECE1C Offset: 0x24ECE1C VA: 0x24ECE1C Slot: 19
	public override IXsltContextFunction ResolveFunction(string prefix, string name, XPathResultType[] ArgTypes) { }

	// RVA: 0x24ECE70 Offset: 0x24ECE70 VA: 0x24ECE70 Slot: 20
	public override bool get_Whitespace() { }

	// RVA: 0x24ECE78 Offset: 0x24ECE78 VA: 0x24ECE78 Slot: 21
	public override bool PreserveWhitespace(XPathNavigator node) { }
}

// Namespace: MS.Internal.Xml.XPath
