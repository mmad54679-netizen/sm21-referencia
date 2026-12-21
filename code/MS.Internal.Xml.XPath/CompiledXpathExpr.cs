// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173436-173458

internal class CompiledXpathExpr : XPathExpression // TypeDefIndex: 1709
{
	// Fields
	private Query query; // 0x10
	private string expr; // 0x18
	private bool needContext; // 0x20

	// Properties
	internal Query QueryTree { get; }

	// Methods

	// RVA: 0x24ECA6C Offset: 0x24ECA6C VA: 0x24ECA6C
	internal void .ctor(Query query, string expression, bool needContext) { }

	// RVA: 0x24ECAB0 Offset: 0x24ECAB0 VA: 0x24ECAB0
	internal Query get_QueryTree() { }

	// RVA: 0x24ECB20 Offset: 0x24ECB20 VA: 0x24ECB20 Slot: 4
	public override void SetContext(IXmlNamespaceResolver nsResolver) { }
}

// Namespace: 
