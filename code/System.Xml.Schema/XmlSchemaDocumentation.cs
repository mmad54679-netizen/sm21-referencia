// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 202224-202259

public class XmlSchemaDocumentation : XmlSchemaObject // TypeDefIndex: 2320
{
	// Fields
	private string source; // 0x38
	private string language; // 0x40
	private XmlNode[] markup; // 0x48
	private static XmlSchemaSimpleType languageType; // 0x0

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA051C Offset: 0xDA051C VA: 0xDA051C
	public string Source { set; }
	[XmlAttributeAttribute] // RVA: 0xDA0568 Offset: 0xDA0568 VA: 0xDA0568
	public string Language { set; }
	[XmlTextAttribute] // RVA: 0xDA05A0 Offset: 0xDA05A0 VA: 0xDA05A0
	[XmlAnyElementAttribute] // RVA: 0xDA05A0 Offset: 0xDA05A0 VA: 0xDA05A0
	public XmlNode[] Markup { set; }

	// Methods

	// RVA: 0x1A78E68 Offset: 0x1A78E68 VA: 0x1A78E68
	public void set_Source(string value) { }

	// RVA: 0x1A78E70 Offset: 0x1A78E70 VA: 0x1A78E70
	public void set_Language(string value) { }

	// RVA: 0x1A78F34 Offset: 0x1A78F34 VA: 0x1A78F34
	public void set_Markup(XmlNode[] value) { }

	// RVA: 0x1A78F3C Offset: 0x1A78F3C VA: 0x1A78F3C
	public void .ctor() { }

	// RVA: 0x1A78F44 Offset: 0x1A78F44 VA: 0x1A78F44
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
