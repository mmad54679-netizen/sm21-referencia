// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195530-195566

internal class Datatype_string : Datatype_anySimpleType // TypeDefIndex: 2175
{
	// Properties
	internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet { get; }
	internal override FacetsChecker FacetsChecker { get; }
	public override XmlTypeCode TypeCode { get; }
	public override XmlTokenizedType TokenizedType { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }

	// Methods

	// RVA: 0x2068674 Offset: 0x2068674 VA: 0x2068674 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2068680 Offset: 0x2068680 VA: 0x2068680 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x2068688 Offset: 0x2068688 VA: 0x2068688 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x20686F0 Offset: 0x20686F0 VA: 0x20686F0 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x20686F8 Offset: 0x20686F8 VA: 0x20686F8 Slot: 5
	public override XmlTokenizedType get_TokenizedType() { }

	// RVA: 0x2068700 Offset: 0x2068700 VA: 0x2068700 Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2068708 Offset: 0x2068708 VA: 0x2068708 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205E810 Offset: 0x205E810 VA: 0x205E810
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
