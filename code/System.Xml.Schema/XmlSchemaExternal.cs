// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 202588-202656

public abstract class XmlSchemaExternal : XmlSchemaObject // TypeDefIndex: 2323
{
	// Fields
	private string location; // 0x38
	private Uri baseUri; // 0x40
	private XmlSchema schema; // 0x48
	private string id; // 0x50
	private XmlAttribute[] moreAttributes; // 0x58
	private Compositor compositor; // 0x60

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA0C44 Offset: 0xDA0C44 VA: 0xDA0C44
	public string SchemaLocation { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0C90 Offset: 0xDA0C90 VA: 0xDA0C90
	public XmlSchema Schema { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA0CA0 Offset: 0xDA0CA0 VA: 0xDA0CA0
	public string Id { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0CEC Offset: 0xDA0CEC VA: 0xDA0CEC
	internal Uri BaseUri { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0CFC Offset: 0xDA0CFC VA: 0xDA0CFC
	internal override string IdAttribute { get; set; }
	internal Compositor Compositor { get; set; }

	// Methods

	// RVA: 0x1A7A0EC Offset: 0x1A7A0EC VA: 0x1A7A0EC
	public string get_SchemaLocation() { }

	// RVA: 0x1A7A0F4 Offset: 0x1A7A0F4 VA: 0x1A7A0F4
	public void set_SchemaLocation(string value) { }

	// RVA: 0x1A7A0FC Offset: 0x1A7A0FC VA: 0x1A7A0FC
	public XmlSchema get_Schema() { }

	// RVA: 0x1A7A104 Offset: 0x1A7A104 VA: 0x1A7A104
	public void set_Schema(XmlSchema value) { }

	// RVA: 0x1A7A10C Offset: 0x1A7A10C VA: 0x1A7A10C
	public string get_Id() { }

	// RVA: 0x1A7A114 Offset: 0x1A7A114 VA: 0x1A7A114
	public void set_Id(string value) { }

	// RVA: 0x1A7A11C Offset: 0x1A7A11C VA: 0x1A7A11C
	internal Uri get_BaseUri() { }

	// RVA: 0x1A7A124 Offset: 0x1A7A124 VA: 0x1A7A124
	internal void set_BaseUri(Uri value) { }

	// RVA: 0x1A7A12C Offset: 0x1A7A12C VA: 0x1A7A12C Slot: 7
	internal override string get_IdAttribute() { }

	// RVA: 0x1A7A134 Offset: 0x1A7A134 VA: 0x1A7A134 Slot: 8
	internal override void set_IdAttribute(string value) { }

	// RVA: 0x1A7A13C Offset: 0x1A7A13C VA: 0x1A7A13C Slot: 9
	internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

	// RVA: 0x1A7A144 Offset: 0x1A7A144 VA: 0x1A7A144
	internal Compositor get_Compositor() { }

	// RVA: 0x1A7A14C Offset: 0x1A7A14C VA: 0x1A7A14C
	internal void set_Compositor(Compositor value) { }

	// RVA: 0x1A7A154 Offset: 0x1A7A154 VA: 0x1A7A154
	protected void .ctor() { }
}

// Namespace: System.Xml.Schema
