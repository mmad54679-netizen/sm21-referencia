// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195720-195771

internal class Datatype_decimal : Datatype_anySimpleType // TypeDefIndex: 2179
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8
	private static readonly FacetsChecker numeric10FacetsChecker; // 0x10

	// Properties
	internal override FacetsChecker FacetsChecker { get; }
	public override XmlTypeCode TypeCode { get; }
	public override Type ValueType { get; }
	internal override Type ListValueType { get; }
	internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }

	// Methods

	// RVA: 0x2065668 Offset: 0x2065668 VA: 0x2065668 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2065674 Offset: 0x2065674 VA: 0x2065674 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x20656DC Offset: 0x20656DC VA: 0x20656DC Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x20656E4 Offset: 0x20656E4 VA: 0x20656E4 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x206574C Offset: 0x206574C VA: 0x206574C Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x20657B4 Offset: 0x20657B4 VA: 0x20657B4 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x20657BC Offset: 0x20657BC VA: 0x20657BC Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x20657C4 Offset: 0x20657C4 VA: 0x20657C4 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2065868 Offset: 0x2065868 VA: 0x2065868 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205DF64 Offset: 0x205DF64 VA: 0x205DF64
	public void .ctor() { }

	// RVA: 0x20659B4 Offset: 0x20659B4 VA: 0x20659B4
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
