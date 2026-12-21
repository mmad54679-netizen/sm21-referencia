// namespace: System.Xml.Xsl
// kind: class
// source: dump.cs lines 207453-207477

public abstract class XsltContext : XmlNamespaceManager // TypeDefIndex: 2421
{
	// Properties
	public abstract bool Whitespace { get; }

	// Methods

	// RVA: 0x2BD181C Offset: 0x2BD181C VA: 0x2BD181C
	internal void .ctor(bool dummy) { }

	// RVA: -1 Offset: -1 Slot: 18
	public abstract IXsltContextVariable ResolveVariable(string prefix, string name);

	// RVA: -1 Offset: -1 Slot: 19
	public abstract IXsltContextFunction ResolveFunction(string prefix, string name, XPathResultType[] ArgTypes);

	// RVA: -1 Offset: -1 Slot: 20
	public abstract bool get_Whitespace();

	// RVA: -1 Offset: -1 Slot: 21
	public abstract bool PreserveWhitespace(XPathNavigator node);
}

// Namespace: System.Xml.Xsl.Runtime
[EditorBrowsableAttribute] // RVA: 0xD9E09C Offset: 0xD9E09C VA: 0xD9E09C
