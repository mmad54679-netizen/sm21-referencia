// namespace: System.Xml
// kind: class
// source: dump.cs lines 186477-186533

internal sealed class XmlNameEx : XmlName // TypeDefIndex: 1949
{
	// Fields
	private byte flags; // 0x48
	private XmlSchemaSimpleType memberType; // 0x50
	private XmlSchemaType schemaType; // 0x58
	private object decl; // 0x60

	// Properties
	public override XmlSchemaValidity Validity { get; }
	public override bool IsDefault { get; }
	public override bool IsNil { get; }
	public override XmlSchemaSimpleType MemberType { get; }
	public override XmlSchemaType SchemaType { get; }
	public override XmlSchemaElement SchemaElement { get; }
	public override XmlSchemaAttribute SchemaAttribute { get; }

	// Methods

	// RVA: 0x1C488E0 Offset: 0x1C488E0 VA: 0x1C488E0
	internal void .ctor(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo) { }

	// RVA: 0x1C48E24 Offset: 0x1C48E24 VA: 0x1C48E24 Slot: 11
	public override XmlSchemaValidity get_Validity() { }

	// RVA: 0x1C48E54 Offset: 0x1C48E54 VA: 0x1C48E54 Slot: 12
	public override bool get_IsDefault() { }

	// RVA: 0x1C48E60 Offset: 0x1C48E60 VA: 0x1C48E60 Slot: 13
	public override bool get_IsNil() { }

	// RVA: 0x1C48E6C Offset: 0x1C48E6C VA: 0x1C48E6C Slot: 14
	public override XmlSchemaSimpleType get_MemberType() { }

	// RVA: 0x1C48E74 Offset: 0x1C48E74 VA: 0x1C48E74 Slot: 15
	public override XmlSchemaType get_SchemaType() { }

	// RVA: 0x1C48E7C Offset: 0x1C48E7C VA: 0x1C48E7C Slot: 16
	public override XmlSchemaElement get_SchemaElement() { }

	// RVA: 0x1C48F00 Offset: 0x1C48F00 VA: 0x1C48F00 Slot: 17
	public override XmlSchemaAttribute get_SchemaAttribute() { }

	// RVA: 0x1C48DD8 Offset: 0x1C48DD8 VA: 0x1C48DD8
	public void SetValidity(XmlSchemaValidity value) { }

	// RVA: 0x1C48DEC Offset: 0x1C48DEC VA: 0x1C48DEC
	public void SetIsDefault(bool value) { }

	// RVA: 0x1C48E08 Offset: 0x1C48E08 VA: 0x1C48E08
	public void SetIsNil(bool value) { }

	// RVA: 0x1C48F84 Offset: 0x1C48F84 VA: 0x1C48F84 Slot: 18
	public override bool Equals(IXmlSchemaInfo schemaInfo) { }
}

// Namespace: System.Xml
