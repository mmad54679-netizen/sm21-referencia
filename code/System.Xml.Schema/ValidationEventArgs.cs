// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 199914-199939

public class ValidationEventArgs : EventArgs // TypeDefIndex: 2276
{
	// Fields
	private XmlSchemaException ex; // 0x10
	private XmlSeverityType severity; // 0x18

	// Properties
	public XmlSeverityType Severity { get; }
	public XmlSchemaException Exception { get; }

	// Methods

	// RVA: 0x190CBFC Offset: 0x190CBFC VA: 0x190CBFC
	internal void .ctor(XmlSchemaException ex) { }

	// RVA: 0x1914888 Offset: 0x1914888 VA: 0x1914888
	internal void .ctor(XmlSchemaException ex, XmlSeverityType severity) { }

	// RVA: 0x191490C Offset: 0x191490C VA: 0x191490C
	public XmlSeverityType get_Severity() { }

	// RVA: 0x1914914 Offset: 0x1914914 VA: 0x1914914
	public XmlSchemaException get_Exception() { }
}

// Namespace: System.Xml.Schema
