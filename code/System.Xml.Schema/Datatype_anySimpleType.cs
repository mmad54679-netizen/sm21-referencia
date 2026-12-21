// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195431-195485

internal class Datatype_anySimpleType : DatatypeImplementation // TypeDefIndex: 2172
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8

	// Properties
	internal override FacetsChecker FacetsChecker { get; }
	public override Type ValueType { get; }
	public override XmlTypeCode TypeCode { get; }
	internal override Type ListValueType { get; }
	public override XmlTokenizedType TokenizedType { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }
	internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet { get; }

	// Methods

	// RVA: 0x2063580 Offset: 0x2063580 VA: 0x2063580 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x20635E8 Offset: 0x20635E8 VA: 0x20635E8 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2063650 Offset: 0x2063650 VA: 0x2063650 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x20636B8 Offset: 0x20636B8 VA: 0x20636B8 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x20636C0 Offset: 0x20636C0 VA: 0x20636C0 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2063728 Offset: 0x2063728 VA: 0x2063728 Slot: 5
	public override XmlTokenizedType get_TokenizedType() { }

	// RVA: 0x2063730 Offset: 0x2063730 VA: 0x2063730 Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2063738 Offset: 0x2063738 VA: 0x2063738 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x2063740 Offset: 0x2063740 VA: 0x2063740 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x206379C Offset: 0x206379C VA: 0x206379C Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205DB00 Offset: 0x205DB00 VA: 0x205DB00
	public void .ctor() { }

	// RVA: 0x20637CC Offset: 0x20637CC VA: 0x20637CC
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
