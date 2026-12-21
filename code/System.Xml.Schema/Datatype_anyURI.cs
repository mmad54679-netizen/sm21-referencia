// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196163-196217

internal class Datatype_anyURI : Datatype_anySimpleType // TypeDefIndex: 2198
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8

	// Properties
	internal override FacetsChecker FacetsChecker { get; }
	public override XmlTypeCode TypeCode { get; }
	public override Type ValueType { get; }
	internal override bool HasValueFacets { get; }
	internal override Type ListValueType { get; }
	internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }

	// Methods

	// RVA: 0x2063874 Offset: 0x2063874 VA: 0x2063874 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2063880 Offset: 0x2063880 VA: 0x2063880 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x20638E8 Offset: 0x20638E8 VA: 0x20638E8 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x20638F0 Offset: 0x20638F0 VA: 0x20638F0 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2063958 Offset: 0x2063958 VA: 0x2063958 Slot: 11
	internal override bool get_HasValueFacets() { }

	// RVA: 0x2063960 Offset: 0x2063960 VA: 0x2063960 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x20639C8 Offset: 0x20639C8 VA: 0x20639C8 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x20639D0 Offset: 0x20639D0 VA: 0x20639D0 Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x20639D8 Offset: 0x20639D8 VA: 0x20639D8 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2063AD4 Offset: 0x2063AD4 VA: 0x2063AD4 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205DB68 Offset: 0x205DB68 VA: 0x205DB68
	public void .ctor() { }

	// RVA: 0x2063C50 Offset: 0x2063C50 VA: 0x2063C50
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
