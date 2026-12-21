// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 202989-203051

public class XmlSchemaIdentityConstraint : XmlSchemaAnnotated // TypeDefIndex: 2343
{
	// Fields
	private string name; // 0x50
	private XmlSchemaXPath selector; // 0x58
	private XmlSchemaObjectCollection fields; // 0x60
	private XmlQualifiedName qualifiedName; // 0x68
	private CompiledIdentityConstraint compiledConstraint; // 0x70

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA0F88 Offset: 0xDA0F88 VA: 0xDA0F88
	public string Name { get; set; }
	[XmlElementAttribute] // RVA: 0xDA0FC0 Offset: 0xDA0FC0 VA: 0xDA0FC0
	public XmlSchemaXPath Selector { get; set; }
	[XmlElementAttribute] // RVA: 0xDA103C Offset: 0xDA103C VA: 0xDA103C
	public XmlSchemaObjectCollection Fields { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA10B8 Offset: 0xDA10B8 VA: 0xDA10B8
	public XmlQualifiedName QualifiedName { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA10C8 Offset: 0xDA10C8 VA: 0xDA10C8
	internal CompiledIdentityConstraint CompiledConstraint { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA10D8 Offset: 0xDA10D8 VA: 0xDA10D8
	internal override string NameAttribute { get; set; }

	// Methods

	// RVA: 0x1A7A5A0 Offset: 0x1A7A5A0 VA: 0x1A7A5A0
	public string get_Name() { }

	// RVA: 0x1A7A5A8 Offset: 0x1A7A5A8 VA: 0x1A7A5A8
	public void set_Name(string value) { }

	// RVA: 0x1A7A5B0 Offset: 0x1A7A5B0 VA: 0x1A7A5B0
	public XmlSchemaXPath get_Selector() { }

	// RVA: 0x1A7A5B8 Offset: 0x1A7A5B8 VA: 0x1A7A5B8
	public void set_Selector(XmlSchemaXPath value) { }

	// RVA: 0x1A7A5C0 Offset: 0x1A7A5C0 VA: 0x1A7A5C0
	public XmlSchemaObjectCollection get_Fields() { }

	// RVA: 0x1A7A5C8 Offset: 0x1A7A5C8 VA: 0x1A7A5C8
	public XmlQualifiedName get_QualifiedName() { }

	// RVA: 0x1A7A5D0 Offset: 0x1A7A5D0 VA: 0x1A7A5D0
	internal void SetQualifiedName(XmlQualifiedName value) { }

	// RVA: 0x1A7A5D8 Offset: 0x1A7A5D8 VA: 0x1A7A5D8
	internal CompiledIdentityConstraint get_CompiledConstraint() { }

	// RVA: 0x1A7A5E0 Offset: 0x1A7A5E0 VA: 0x1A7A5E0
	internal void set_CompiledConstraint(CompiledIdentityConstraint value) { }

	// RVA: 0x1A7A5E8 Offset: 0x1A7A5E8 VA: 0x1A7A5E8 Slot: 11
	internal override string get_NameAttribute() { }

	// RVA: 0x1A7A5F0 Offset: 0x1A7A5F0 VA: 0x1A7A5F0 Slot: 12
	internal override void set_NameAttribute(string value) { }

	// RVA: 0x1A7A5F8 Offset: 0x1A7A5F8 VA: 0x1A7A5F8
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
