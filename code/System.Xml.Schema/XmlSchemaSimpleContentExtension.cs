// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 204028-204068

public class XmlSchemaSimpleContentExtension : XmlSchemaContent // TypeDefIndex: 2368
{
	// Fields
	private XmlSchemaObjectCollection attributes; // 0x50
	private XmlSchemaAnyAttribute anyAttribute; // 0x58
	private XmlQualifiedName baseTypeName; // 0x60

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA17A0 Offset: 0xDA17A0 VA: 0xDA17A0
	public XmlQualifiedName BaseTypeName { get; set; }
	[XmlElementAttribute] // RVA: 0xDA17D8 Offset: 0xDA17D8 VA: 0xDA17D8
	[XmlElementAttribute] // RVA: 0xDA17D8 Offset: 0xDA17D8 VA: 0xDA17D8
	public XmlSchemaObjectCollection Attributes { get; }
	[XmlElementAttribute] // RVA: 0xDA189C Offset: 0xDA189C VA: 0xDA189C
	public XmlSchemaAnyAttribute AnyAttribute { get; set; }

	// Methods

	// RVA: 0x17BD45C Offset: 0x17BD45C VA: 0x17BD45C
	public XmlQualifiedName get_BaseTypeName() { }

	// RVA: 0x17BD464 Offset: 0x17BD464 VA: 0x17BD464
	public void set_BaseTypeName(XmlQualifiedName value) { }

	// RVA: 0x17BD514 Offset: 0x17BD514 VA: 0x17BD514
	public XmlSchemaObjectCollection get_Attributes() { }

	// RVA: 0x17BD51C Offset: 0x17BD51C VA: 0x17BD51C
	public XmlSchemaAnyAttribute get_AnyAttribute() { }

	// RVA: 0x17BD524 Offset: 0x17BD524 VA: 0x17BD524
	public void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	// RVA: 0x17BD52C Offset: 0x17BD52C VA: 0x17BD52C
	internal void SetAttributes(XmlSchemaObjectCollection newAttributes) { }

	// RVA: 0x17BD534 Offset: 0x17BD534 VA: 0x17BD534
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
