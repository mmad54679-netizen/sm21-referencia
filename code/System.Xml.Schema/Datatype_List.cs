// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195319-195369

internal class Datatype_List : Datatype_anySimpleType // TypeDefIndex: 2170
{
	// Fields
	private DatatypeImplementation itemType; // 0x38
	private int minListSize; // 0x40

	// Properties
	public override Type ValueType { get; }
	public override XmlTokenizedType TokenizedType { get; }
	internal override Type ListValueType { get; }
	internal override FacetsChecker FacetsChecker { get; }
	public override XmlTypeCode TypeCode { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }

	// Methods

	// RVA: 0x2061514 Offset: 0x2061514 VA: 0x2061514 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2060488 Offset: 0x2060488 VA: 0x2060488
	internal void .ctor(DatatypeImplementation type, int minListSize) { }

	// RVA: 0x20617FC Offset: 0x20617FC VA: 0x20617FC Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2061AA8 Offset: 0x2061AA8 VA: 0x2061AA8 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2061AB8 Offset: 0x2061AB8 VA: 0x2061AB8 Slot: 5
	public override XmlTokenizedType get_TokenizedType() { }

	// RVA: 0x2061AD8 Offset: 0x2061AD8 VA: 0x2061AD8 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2061AFC Offset: 0x2061AFC VA: 0x2061AFC Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2061B64 Offset: 0x2061B64 VA: 0x2061B64 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2061B84 Offset: 0x2061B84 VA: 0x2061B84 Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2061B8C Offset: 0x2061B8C VA: 0x2061B8C Slot: 17
	internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue) { }

	// RVA: 0x2062178 Offset: 0x2062178 VA: 0x2062178 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }
}

// Namespace: System.Xml.Schema
