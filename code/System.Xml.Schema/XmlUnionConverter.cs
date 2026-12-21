// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 206203-206222

internal class XmlUnionConverter : XmlBaseConverter // TypeDefIndex: 2400
{
	// Fields
	private XmlValueConverter[] converters; // 0x28
	private bool hasAtomicMember; // 0x30
	private bool hasListMember; // 0x31

	// Methods

	// RVA: 0x17CA5AC Offset: 0x17CA5AC VA: 0x17CA5AC
	protected void .ctor(XmlSchemaType schemaType) { }

	// RVA: 0x17CA7F0 Offset: 0x17CA7F0 VA: 0x17CA7F0
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	// RVA: 0x17CA850 Offset: 0x17CA850 VA: 0x17CA850 Slot: 61
	public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }
}

// Namespace: System.Xml.Schema
