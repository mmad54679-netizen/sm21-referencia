// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 203248-203304

public class XmlSchemaNotation : XmlSchemaAnnotated // TypeDefIndex: 2351
{
	// Fields
	private string name; // 0x50
	private string publicId; // 0x58
	private string systemId; // 0x60
	private XmlQualifiedName qname; // 0x68

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA11CC Offset: 0xDA11CC VA: 0xDA11CC
	public string Name { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA1204 Offset: 0xDA1204 VA: 0xDA1204
	public string Public { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA123C Offset: 0xDA123C VA: 0xDA123C
	public string System { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA1274 Offset: 0xDA1274 VA: 0xDA1274
	internal XmlQualifiedName QualifiedName { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA1284 Offset: 0xDA1284 VA: 0xDA1284
	internal override string NameAttribute { get; set; }

	// Methods

	// RVA: 0x1A85420 Offset: 0x1A85420 VA: 0x1A85420
	public string get_Name() { }

	// RVA: 0x1A85428 Offset: 0x1A85428 VA: 0x1A85428
	public void set_Name(string value) { }

	// RVA: 0x1A85430 Offset: 0x1A85430 VA: 0x1A85430
	public string get_Public() { }

	// RVA: 0x1A85438 Offset: 0x1A85438 VA: 0x1A85438
	public void set_Public(string value) { }

	// RVA: 0x1A85440 Offset: 0x1A85440 VA: 0x1A85440
	public string get_System() { }

	// RVA: 0x1A85448 Offset: 0x1A85448 VA: 0x1A85448
	public void set_System(string value) { }

	// RVA: 0x1A85450 Offset: 0x1A85450 VA: 0x1A85450
	internal XmlQualifiedName get_QualifiedName() { }

	// RVA: 0x1A85458 Offset: 0x1A85458 VA: 0x1A85458
	internal void set_QualifiedName(XmlQualifiedName value) { }

	// RVA: 0x1A85460 Offset: 0x1A85460 VA: 0x1A85460 Slot: 11
	internal override string get_NameAttribute() { }

	// RVA: 0x1A85468 Offset: 0x1A85468 VA: 0x1A85468 Slot: 12
	internal override void set_NameAttribute(string value) { }

	// RVA: 0x1A85470 Offset: 0x1A85470 VA: 0x1A85470
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
