// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195567-195617

internal class Datatype_boolean : Datatype_anySimpleType // TypeDefIndex: 2176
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

	// RVA: 0x2064174 Offset: 0x2064174 VA: 0x2064174 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2064180 Offset: 0x2064180 VA: 0x2064180 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x20641E8 Offset: 0x20641E8 VA: 0x20641E8 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x20641F0 Offset: 0x20641F0 VA: 0x20641F0 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2064258 Offset: 0x2064258 VA: 0x2064258 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x20642C0 Offset: 0x20642C0 VA: 0x20642C0 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x20642C8 Offset: 0x20642C8 VA: 0x20642C8 Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x20642D0 Offset: 0x20642D0 VA: 0x20642D0 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x206436C Offset: 0x206436C VA: 0x206436C Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205DC30 Offset: 0x205DC30 VA: 0x205DC30
	public void .ctor() { }

	// RVA: 0x2064474 Offset: 0x2064474 VA: 0x2064474
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
