// namespace: System.Xml
// kind: class
// source: dump.cs lines 178807-178827

internal class XmlAsyncCheckReaderWithNS : XmlAsyncCheckReader, IXmlNamespaceResolver // TypeDefIndex: 1846
{
	// Fields
	private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver; // 0x20

	// Methods

	// RVA: 0x1AB62BC Offset: 0x1AB62BC VA: 0x1AB62BC
	public void .ctor(XmlReader reader) { }

	// RVA: 0x1AB7928 Offset: 0x1AB7928 VA: 0x1AB7928 Slot: 53
	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	// RVA: 0x1AB79E8 Offset: 0x1AB79E8 VA: 0x1AB79E8 Slot: 54
	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	// RVA: 0x1AB7AAC Offset: 0x1AB7AAC VA: 0x1AB7AAC Slot: 55
	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }
}

// Namespace: System.Xml
