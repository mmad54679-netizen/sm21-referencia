// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 202949-202988

public class XmlSchemaGroupRef : XmlSchemaParticle // TypeDefIndex: 2342
{
	// Fields
	private XmlQualifiedName refName; // 0x78
	private XmlSchemaGroupBase particle; // 0x80
	private XmlSchemaGroup refined; // 0x88

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA0F30 Offset: 0xDA0F30 VA: 0xDA0F30
	public XmlQualifiedName RefName { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0F68 Offset: 0xDA0F68 VA: 0xDA0F68
	public XmlSchemaGroupBase Particle { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA0F78 Offset: 0xDA0F78 VA: 0xDA0F78
	internal XmlSchemaGroup Redefined { get; set; }

	// Methods

	// RVA: 0x1A7A4E4 Offset: 0x1A7A4E4 VA: 0x1A7A4E4
	public XmlQualifiedName get_RefName() { }

	// RVA: 0x1A77DC8 Offset: 0x1A77DC8 VA: 0x1A77DC8
	public void set_RefName(XmlQualifiedName value) { }

	// RVA: 0x1A7A4EC Offset: 0x1A7A4EC VA: 0x1A7A4EC
	public XmlSchemaGroupBase get_Particle() { }

	// RVA: 0x1A7A4F4 Offset: 0x1A7A4F4 VA: 0x1A7A4F4
	internal void SetParticle(XmlSchemaGroupBase value) { }

	// RVA: 0x1A7A4FC Offset: 0x1A7A4FC VA: 0x1A7A4FC
	internal XmlSchemaGroup get_Redefined() { }

	// RVA: 0x1A7A504 Offset: 0x1A7A504 VA: 0x1A7A504
	internal void set_Redefined(XmlSchemaGroup value) { }

	// RVA: 0x1A7A50C Offset: 0x1A7A50C VA: 0x1A7A50C
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
