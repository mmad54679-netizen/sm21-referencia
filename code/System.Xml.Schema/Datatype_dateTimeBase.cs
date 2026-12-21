// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195859-195910

internal class Datatype_dateTimeBase : Datatype_anySimpleType // TypeDefIndex: 2183
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8
	private XsdDateTimeFlags dateTimeFlags; // 0x38

	// Properties
	internal override FacetsChecker FacetsChecker { get; }
	public override XmlTypeCode TypeCode { get; }
	public override Type ValueType { get; }
	internal override Type ListValueType { get; }
	internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }

	// Methods

	// RVA: 0x2064E60 Offset: 0x2064E60 VA: 0x2064E60 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2064E6C Offset: 0x2064E6C VA: 0x2064E6C Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2064ED4 Offset: 0x2064ED4 VA: 0x2064ED4 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2064DE8 Offset: 0x2064DE8 VA: 0x2064DE8
	internal void .ctor(XsdDateTimeFlags dateTimeFlags) { }

	// RVA: 0x2064EDC Offset: 0x2064EDC VA: 0x2064EDC Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2064F44 Offset: 0x2064F44 VA: 0x2064F44 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2064FAC Offset: 0x2064FAC VA: 0x2064FAC Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x2064FB4 Offset: 0x2064FB4 VA: 0x2064FB4 Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2064FBC Offset: 0x2064FBC VA: 0x2064FBC Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x20650D8 Offset: 0x20650D8 VA: 0x20650D8 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x20653FC Offset: 0x20653FC VA: 0x20653FC
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
