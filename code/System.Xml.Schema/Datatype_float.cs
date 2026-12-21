// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195618-195668

internal class Datatype_float : Datatype_anySimpleType // TypeDefIndex: 2177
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

	// RVA: 0x20668D8 Offset: 0x20668D8 VA: 0x20668D8 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x20668E4 Offset: 0x20668E4 VA: 0x20668E4 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x206694C Offset: 0x206694C VA: 0x206694C Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2066954 Offset: 0x2066954 VA: 0x2066954 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x20669BC Offset: 0x20669BC VA: 0x20669BC Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2066A24 Offset: 0x2066A24 VA: 0x2066A24 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x2066A2C Offset: 0x2066A2C VA: 0x2066A2C Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2066A34 Offset: 0x2066A34 VA: 0x2066A34 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2066AD0 Offset: 0x2066AD0 VA: 0x2066AD0 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205E2CC Offset: 0x205E2CC VA: 0x205E2CC
	public void .ctor() { }

	// RVA: 0x2066C1C Offset: 0x2066C1C VA: 0x2066C1C
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
