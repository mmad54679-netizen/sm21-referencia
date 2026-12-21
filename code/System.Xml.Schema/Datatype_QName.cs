// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196218-196269

internal class Datatype_QName : Datatype_anySimpleType // TypeDefIndex: 2199
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8

	// Properties
	internal override FacetsChecker FacetsChecker { get; }
	public override XmlTypeCode TypeCode { get; }
	public override XmlTokenizedType TokenizedType { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }
	public override Type ValueType { get; }
	internal override Type ListValueType { get; }
	internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet { get; }

	// Methods

	// RVA: 0x2062CF8 Offset: 0x2062CF8 VA: 0x2062CF8 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2062D04 Offset: 0x2062D04 VA: 0x2062D04 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2062D6C Offset: 0x2062D6C VA: 0x2062D6C Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2062D74 Offset: 0x2062D74 VA: 0x2062D74 Slot: 5
	public override XmlTokenizedType get_TokenizedType() { }

	// RVA: 0x2062D7C Offset: 0x2062D7C VA: 0x2062D7C Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2062D84 Offset: 0x2062D84 VA: 0x2062D84 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2062DEC Offset: 0x2062DEC VA: 0x2062DEC Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2062E54 Offset: 0x2062E54 VA: 0x2062E54 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x2062E5C Offset: 0x2062E5C VA: 0x2062E5C Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205E6E4 Offset: 0x205E6E4 VA: 0x205E6E4
	public void .ctor() { }

	// RVA: 0x2063084 Offset: 0x2063084 VA: 0x2063084
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
