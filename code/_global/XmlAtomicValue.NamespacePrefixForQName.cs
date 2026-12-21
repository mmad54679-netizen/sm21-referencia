// namespace: (global)
// kind: class
// source: dump.cs lines 200710-200732

private class XmlAtomicValue.NamespacePrefixForQName : IXmlNamespaceResolver // TypeDefIndex: 2294
{
	// Fields
	public string prefix; // 0x10
	public string ns; // 0x18

	// Methods

	// RVA: 0x1F12924 Offset: 0x1F12924 VA: 0x1F12924
	public void .ctor(string prefix, string ns) { }

	// RVA: 0x1F13388 Offset: 0x1F13388 VA: 0x1F13388 Slot: 5
	public string LookupNamespace(string prefix) { }

	// RVA: 0x1F133C8 Offset: 0x1F133C8 VA: 0x1F133C8 Slot: 6
	public string LookupPrefix(string namespaceName) { }

	// RVA: 0x1F13400 Offset: 0x1F13400 VA: 0x1F13400 Slot: 4
	public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }
}

// Namespace: System.Xml.Schema
[XmlRootAttribute] // RVA: 0xD9DF2C Offset: 0xD9DF2C VA: 0xD9DF2C
