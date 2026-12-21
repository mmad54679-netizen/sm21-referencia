// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196112-196162

internal class Datatype_base64Binary : Datatype_anySimpleType // TypeDefIndex: 2197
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

	// RVA: 0x2063CF8 Offset: 0x2063CF8 VA: 0x2063CF8 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2063D04 Offset: 0x2063D04 VA: 0x2063D04 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2063D6C Offset: 0x2063D6C VA: 0x2063D6C Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2063D74 Offset: 0x2063D74 VA: 0x2063D74 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2063DDC Offset: 0x2063DDC VA: 0x2063DDC Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2063E44 Offset: 0x2063E44 VA: 0x2063E44 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x2063E4C Offset: 0x2063E4C VA: 0x2063E4C Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2063E54 Offset: 0x2063E54 VA: 0x2063E54 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2063F10 Offset: 0x2063F10 VA: 0x2063F10 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205DBCC Offset: 0x205DBCC VA: 0x205DBCC
	public void .ctor() { }

	// RVA: 0x20640CC Offset: 0x20640CC VA: 0x20640CC
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
