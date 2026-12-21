// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 204266-204305

public class XmlSchemaSimpleTypeUnion : XmlSchemaSimpleTypeContent // TypeDefIndex: 2374
{
	// Fields
	private XmlSchemaObjectCollection baseTypes; // 0x50
	private XmlQualifiedName[] memberTypes; // 0x58
	private XmlSchemaSimpleType[] baseMemberTypes; // 0x60

	// Properties
	[XmlElementAttribute] // RVA: 0xDA2388 Offset: 0xDA2388 VA: 0xDA2388
	public XmlSchemaObjectCollection BaseTypes { get; }
	[XmlAttributeAttribute] // RVA: 0xDA2404 Offset: 0xDA2404 VA: 0xDA2404
	public XmlQualifiedName[] MemberTypes { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA243C Offset: 0xDA243C VA: 0xDA243C
	public XmlSchemaSimpleType[] BaseMemberTypes { get; }

	// Methods

	// RVA: 0x17BDD30 Offset: 0x17BDD30 VA: 0x17BDD30
	public XmlSchemaObjectCollection get_BaseTypes() { }

	// RVA: 0x17BDD38 Offset: 0x17BDD38 VA: 0x17BDD38
	public XmlQualifiedName[] get_MemberTypes() { }

	// RVA: 0x17BDD40 Offset: 0x17BDD40 VA: 0x17BDD40
	public void set_MemberTypes(XmlQualifiedName[] value) { }

	// RVA: 0x17BDD48 Offset: 0x17BDD48 VA: 0x17BDD48
	public XmlSchemaSimpleType[] get_BaseMemberTypes() { }

	// RVA: 0x17BDD50 Offset: 0x17BDD50 VA: 0x17BDD50
	internal void SetBaseMemberTypes(XmlSchemaSimpleType[] baseMemberTypes) { }

	// RVA: 0x17BDD58 Offset: 0x17BDD58 VA: 0x17BDD58 Slot: 13
	internal override XmlSchemaObject Clone() { }

	// RVA: 0x17BDEC4 Offset: 0x17BDEC4 VA: 0x17BDEC4
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
