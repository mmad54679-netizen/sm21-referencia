// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196470-196524

internal class Datatype_NOTATION : Datatype_anySimpleType // TypeDefIndex: 2211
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

	// RVA: 0x20626B8 Offset: 0x20626B8 VA: 0x20626B8 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x20626C4 Offset: 0x20626C4 VA: 0x20626C4 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x206272C Offset: 0x206272C VA: 0x206272C Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2062734 Offset: 0x2062734 VA: 0x2062734 Slot: 5
	public override XmlTokenizedType get_TokenizedType() { }

	// RVA: 0x206273C Offset: 0x206273C VA: 0x206273C Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2062744 Offset: 0x2062744 VA: 0x2062744 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x20627AC Offset: 0x20627AC VA: 0x20627AC Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2062814 Offset: 0x2062814 VA: 0x2062814 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x206281C Offset: 0x206281C VA: 0x206281C Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x2062A44 Offset: 0x2062A44 VA: 0x2062A44 Slot: 22
	internal override void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller) { }

	// RVA: 0x205E61C Offset: 0x205E61C VA: 0x205E61C
	public void .ctor() { }

	// RVA: 0x2062C48 Offset: 0x2062C48 VA: 0x2062C48
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
