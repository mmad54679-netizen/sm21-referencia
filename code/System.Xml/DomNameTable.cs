// namespace: System.Xml
// kind: class
// source: dump.cs lines 184793-184817

internal class DomNameTable // TypeDefIndex: 1927
{
	// Fields
	private XmlName[] entries; // 0x10
	private int count; // 0x18
	private int mask; // 0x1C
	private XmlDocument ownerDocument; // 0x20
	private XmlNameTable nameTable; // 0x28

	// Methods

	// RVA: 0x1EFB330 Offset: 0x1EFB330 VA: 0x1EFB330
	public void .ctor(XmlDocument document) { }

	// RVA: 0x1EFB3C4 Offset: 0x1EFB3C4 VA: 0x1EFB3C4
	public XmlName GetName(string prefix, string localName, string ns, IXmlSchemaInfo schemaInfo) { }

	// RVA: 0x1EFB53C Offset: 0x1EFB53C VA: 0x1EFB53C
	public XmlName AddName(string prefix, string localName, string ns, IXmlSchemaInfo schemaInfo) { }

	// RVA: 0x1EFB7BC Offset: 0x1EFB7BC VA: 0x1EFB7BC
	private void Grow() { }
}

// Namespace: System.Xml
