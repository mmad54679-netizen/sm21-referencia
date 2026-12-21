// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 203156-203247

public class XmlSchemaInfo : IXmlSchemaInfo // TypeDefIndex: 2350
{
	// Fields
	private bool isDefault; // 0x10
	private bool isNil; // 0x11
	private XmlSchemaElement schemaElement; // 0x18
	private XmlSchemaAttribute schemaAttribute; // 0x20
	private XmlSchemaType schemaType; // 0x28
	private XmlSchemaSimpleType memberType; // 0x30
	private XmlSchemaValidity validity; // 0x38
	private XmlSchemaContentType contentType; // 0x3C

	// Properties
	public XmlSchemaValidity Validity { get; set; }
	public bool IsDefault { get; set; }
	public bool IsNil { get; set; }
	public XmlSchemaSimpleType MemberType { get; set; }
	public XmlSchemaType SchemaType { get; set; }
	public XmlSchemaElement SchemaElement { get; set; }
	public XmlSchemaAttribute SchemaAttribute { get; set; }
	public XmlSchemaContentType ContentType { get; }
	internal XmlSchemaType XmlType { get; }
	internal bool HasDefaultValue { get; }
	internal bool IsUnionType { get; }

	// Methods

	// RVA: 0x1A85004 Offset: 0x1A85004 VA: 0x1A85004
	public void .ctor() { }

	// RVA: 0x1A85054 Offset: 0x1A85054 VA: 0x1A85054
	internal void .ctor(XmlSchemaValidity validity) { }

	// RVA: 0x1A85090 Offset: 0x1A85090 VA: 0x1A85090 Slot: 4
	public XmlSchemaValidity get_Validity() { }

	// RVA: 0x1A85098 Offset: 0x1A85098 VA: 0x1A85098
	public void set_Validity(XmlSchemaValidity value) { }

	// RVA: 0x1A850A0 Offset: 0x1A850A0 VA: 0x1A850A0 Slot: 5
	public bool get_IsDefault() { }

	// RVA: 0x1A850A8 Offset: 0x1A850A8 VA: 0x1A850A8
	public void set_IsDefault(bool value) { }

	// RVA: 0x1A850B4 Offset: 0x1A850B4 VA: 0x1A850B4 Slot: 6
	public bool get_IsNil() { }

	// RVA: 0x1A850BC Offset: 0x1A850BC VA: 0x1A850BC
	public void set_IsNil(bool value) { }

	// RVA: 0x1A850C8 Offset: 0x1A850C8 VA: 0x1A850C8 Slot: 7
	public XmlSchemaSimpleType get_MemberType() { }

	// RVA: 0x1A850D0 Offset: 0x1A850D0 VA: 0x1A850D0
	public void set_MemberType(XmlSchemaSimpleType value) { }

	// RVA: 0x1A850D8 Offset: 0x1A850D8 VA: 0x1A850D8 Slot: 8
	public XmlSchemaType get_SchemaType() { }

	// RVA: 0x1A850E0 Offset: 0x1A850E0 VA: 0x1A850E0
	public void set_SchemaType(XmlSchemaType value) { }

	// RVA: 0x1A850FC Offset: 0x1A850FC VA: 0x1A850FC Slot: 9
	public XmlSchemaElement get_SchemaElement() { }

	// RVA: 0x1A85104 Offset: 0x1A85104 VA: 0x1A85104
	public void set_SchemaElement(XmlSchemaElement value) { }

	// RVA: 0x1A85114 Offset: 0x1A85114 VA: 0x1A85114 Slot: 10
	public XmlSchemaAttribute get_SchemaAttribute() { }

	// RVA: 0x1A8511C Offset: 0x1A8511C VA: 0x1A8511C
	public void set_SchemaAttribute(XmlSchemaAttribute value) { }

	// RVA: 0x1A8512C Offset: 0x1A8512C VA: 0x1A8512C
	public XmlSchemaContentType get_ContentType() { }

	// RVA: 0x1A85134 Offset: 0x1A85134 VA: 0x1A85134
	internal XmlSchemaType get_XmlType() { }

	// RVA: 0x1A8514C Offset: 0x1A8514C VA: 0x1A8514C
	internal bool get_HasDefaultValue() { }

	// RVA: 0x1A85180 Offset: 0x1A85180 VA: 0x1A85180
	internal bool get_IsUnionType() { }

	// RVA: 0x1A8503C Offset: 0x1A8503C VA: 0x1A8503C
	internal void Clear() { }
}

// Namespace: System.Xml.Schema
