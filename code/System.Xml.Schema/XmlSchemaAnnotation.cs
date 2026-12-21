// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 201079-201119

public class XmlSchemaAnnotation : XmlSchemaObject // TypeDefIndex: 2298
{
	// Fields
	private string id; // 0x38
	private XmlSchemaObjectCollection items; // 0x40
	private XmlAttribute[] moreAttributes; // 0x48

	// Properties
	[XmlAttributeAttribute] // RVA: 0xD9F058 Offset: 0xD9F058 VA: 0xD9F058
	public string Id { get; set; }
	[XmlElementAttribute] // RVA: 0xD9F0A4 Offset: 0xD9F0A4 VA: 0xD9F0A4
	[XmlElementAttribute] // RVA: 0xD9F0A4 Offset: 0xD9F0A4 VA: 0xD9F0A4
	public XmlSchemaObjectCollection Items { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9F168 Offset: 0xD9F168 VA: 0xD9F168
	internal override string IdAttribute { get; set; }

	// Methods

	// RVA: 0x1A739CC Offset: 0x1A739CC VA: 0x1A739CC
	public string get_Id() { }

	// RVA: 0x1A739D4 Offset: 0x1A739D4 VA: 0x1A739D4
	public void set_Id(string value) { }

	// RVA: 0x1A739DC Offset: 0x1A739DC VA: 0x1A739DC
	public XmlSchemaObjectCollection get_Items() { }

	// RVA: 0x1A739E4 Offset: 0x1A739E4 VA: 0x1A739E4 Slot: 7
	internal override string get_IdAttribute() { }

	// RVA: 0x1A739EC Offset: 0x1A739EC VA: 0x1A739EC Slot: 8
	internal override void set_IdAttribute(string value) { }

	// RVA: 0x1A739F4 Offset: 0x1A739F4 VA: 0x1A739F4 Slot: 9
	internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

	// RVA: 0x1A739FC Offset: 0x1A739FC VA: 0x1A739FC
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
