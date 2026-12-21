// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 201709-201746

public class XmlSchemaComplexContent : XmlSchemaContentModel // TypeDefIndex: 2310
{
	// Fields
	private XmlSchemaContent content; // 0x50
	private bool isMixed; // 0x58
	private bool hasMixedAttribute; // 0x59

	// Properties
	[XmlAttributeAttribute] // RVA: 0xD9FA4C Offset: 0xD9FA4C VA: 0xD9FA4C
	public bool IsMixed { get; set; }
	[XmlElementAttribute] // RVA: 0xD9FA84 Offset: 0xD9FA84 VA: 0xD9FA84
	[XmlElementAttribute] // RVA: 0xD9FA84 Offset: 0xD9FA84 VA: 0xD9FA84
	public override XmlSchemaContent Content { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9FB48 Offset: 0xD9FB48 VA: 0xD9FB48
	internal bool HasMixedAttribute { get; }

	// Methods

	// RVA: 0x1A75CC0 Offset: 0x1A75CC0 VA: 0x1A75CC0
	public bool get_IsMixed() { }

	// RVA: 0x1A75CC8 Offset: 0x1A75CC8 VA: 0x1A75CC8
	public void set_IsMixed(bool value) { }

	// RVA: 0x1A75CDC Offset: 0x1A75CDC VA: 0x1A75CDC Slot: 14
	public override XmlSchemaContent get_Content() { }

	// RVA: 0x1A75CE4 Offset: 0x1A75CE4 VA: 0x1A75CE4 Slot: 15
	public override void set_Content(XmlSchemaContent value) { }

	// RVA: 0x1A75CEC Offset: 0x1A75CEC VA: 0x1A75CEC
	internal bool get_HasMixedAttribute() { }

	// RVA: 0x1A75CF4 Offset: 0x1A75CF4 VA: 0x1A75CF4
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
