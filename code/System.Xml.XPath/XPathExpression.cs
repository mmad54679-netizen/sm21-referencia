// namespace: System.Xml.XPath
// kind: class
// source: dump.cs lines 189923-189940

public abstract class XPathExpression // TypeDefIndex: 2025
{
	// Methods

	// RVA: 0x1AB1F3C Offset: 0x1AB1F3C VA: 0x1AB1F3C
	internal void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void SetContext(IXmlNamespaceResolver nsResolver);

	// RVA: 0x1AB1F44 Offset: 0x1AB1F44 VA: 0x1AB1F44
	public static XPathExpression Compile(string xpath) { }

	// RVA: 0x1AB1F4C Offset: 0x1AB1F4C VA: 0x1AB1F4C
	public static XPathExpression Compile(string xpath, IXmlNamespaceResolver nsResolver) { }
}

// Namespace: System.Xml.XPath
