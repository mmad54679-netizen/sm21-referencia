// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196061-196111

internal class Datatype_hexBinary : Datatype_anySimpleType // TypeDefIndex: 2196
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8

	// Properties
	internal override FacetsChecker FacetsChecker { get; }
	public override XmlTypeCode TypeCode { get; }
	public override Type ValueType { get; }
	internal override Type ListValueType { get; }
	internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }

	// Methods

	// RVA: 0x2066EC0 Offset: 0x2066EC0 VA: 0x2066EC0 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2066ECC Offset: 0x2066ECC VA: 0x2066ECC Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2066F34 Offset: 0x2066F34 VA: 0x2066F34 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2066F3C Offset: 0x2066F3C VA: 0x2066F3C Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2066FA4 Offset: 0x2066FA4 VA: 0x2066FA4 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x206700C Offset: 0x206700C VA: 0x206700C Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x2067014 Offset: 0x2067014 VA: 0x2067014 Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x206701C Offset: 0x206701C VA: 0x206701C Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x20670D8 Offset: 0x20670D8 VA: 0x20670D8 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205E394 Offset: 0x205E394 VA: 0x205E394
	public void .ctor() { }

	// RVA: 0x2067298 Offset: 0x2067298 VA: 0x2067298
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
