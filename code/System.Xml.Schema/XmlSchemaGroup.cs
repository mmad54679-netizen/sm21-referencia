// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 202847-202929

public class XmlSchemaGroup : XmlSchemaAnnotated // TypeDefIndex: 2340
{
	// Fields
	private string name; // 0x50
	private XmlSchemaGroupBase particle; // 0x58
	private XmlSchemaParticle canonicalParticle; // 0x60
	private XmlQualifiedName qname; // 0x68
	private XmlSchemaGroup redefined; // 0x70
	private int selfReferenceCount; // 0x78

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA0D94 Offset: 0xDA0D94 VA: 0xDA0D94
	public string Name { get; set; }
	[XmlElementAttribute] // RVA: 0xDA0DCC Offset: 0xDA0DCC VA: 0xDA0DCC
	[XmlElementAttribute] // RVA: 0xDA0DCC Offset: 0xDA0DCC VA: 0xDA0DCC
	[XmlElementAttribute] // RVA: 0xDA0DCC Offset: 0xDA0DCC VA: 0xDA0DCC
	public XmlSchemaGroupBase Particle { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0ED0 Offset: 0xDA0ED0 VA: 0xDA0ED0
	public XmlQualifiedName QualifiedName { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA0EE0 Offset: 0xDA0EE0 VA: 0xDA0EE0
	internal XmlSchemaParticle CanonicalParticle { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0EF0 Offset: 0xDA0EF0 VA: 0xDA0EF0
	internal XmlSchemaGroup Redefined { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0F00 Offset: 0xDA0F00 VA: 0xDA0F00
	internal int SelfReferenceCount { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0F10 Offset: 0xDA0F10 VA: 0xDA0F10
	internal override string NameAttribute { get; set; }

	// Methods

	// RVA: 0x1A7A270 Offset: 0x1A7A270 VA: 0x1A7A270
	public string get_Name() { }

	// RVA: 0x1A7A278 Offset: 0x1A7A278 VA: 0x1A7A278
	public void set_Name(string value) { }

	// RVA: 0x1A7A280 Offset: 0x1A7A280 VA: 0x1A7A280
	public XmlSchemaGroupBase get_Particle() { }

	// RVA: 0x1A7A288 Offset: 0x1A7A288 VA: 0x1A7A288
	public void set_Particle(XmlSchemaGroupBase value) { }

	// RVA: 0x1A7A290 Offset: 0x1A7A290 VA: 0x1A7A290
	public XmlQualifiedName get_QualifiedName() { }

	// RVA: 0x1A7A298 Offset: 0x1A7A298 VA: 0x1A7A298
	internal XmlSchemaParticle get_CanonicalParticle() { }

	// RVA: 0x1A7A2A0 Offset: 0x1A7A2A0 VA: 0x1A7A2A0
	internal void set_CanonicalParticle(XmlSchemaParticle value) { }

	// RVA: 0x1A7A2A8 Offset: 0x1A7A2A8 VA: 0x1A7A2A8
	internal XmlSchemaGroup get_Redefined() { }

	// RVA: 0x1A7A2B0 Offset: 0x1A7A2B0 VA: 0x1A7A2B0
	internal void set_Redefined(XmlSchemaGroup value) { }

	// RVA: 0x1A7A2B8 Offset: 0x1A7A2B8 VA: 0x1A7A2B8
	internal int get_SelfReferenceCount() { }

	// RVA: 0x1A7A2C0 Offset: 0x1A7A2C0 VA: 0x1A7A2C0
	internal void set_SelfReferenceCount(int value) { }

	// RVA: 0x1A7A2C8 Offset: 0x1A7A2C8 VA: 0x1A7A2C8 Slot: 11
	internal override string get_NameAttribute() { }

	// RVA: 0x1A7A2D0 Offset: 0x1A7A2D0 VA: 0x1A7A2D0 Slot: 12
	internal override void set_NameAttribute(string value) { }

	// RVA: 0x1A7A2D8 Offset: 0x1A7A2D8 VA: 0x1A7A2D8
	internal void SetQualifiedName(XmlQualifiedName value) { }

	// RVA: 0x1A7A2E0 Offset: 0x1A7A2E0 VA: 0x1A7A2E0 Slot: 13
	internal override XmlSchemaObject Clone() { }

	// RVA: 0x1A7A2E8 Offset: 0x1A7A2E8 VA: 0x1A7A2E8
	internal XmlSchemaObject Clone(XmlSchema parentSchema) { }

	// RVA: 0x1A7A46C Offset: 0x1A7A46C VA: 0x1A7A46C
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
