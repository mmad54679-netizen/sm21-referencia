// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195370-195430

internal class Datatype_union : Datatype_anySimpleType // TypeDefIndex: 2171
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8
	private XmlSchemaSimpleType[] types; // 0x38

	// Properties
	public override Type ValueType { get; }
	public override XmlTypeCode TypeCode { get; }
	internal override FacetsChecker FacetsChecker { get; }
	internal override Type ListValueType { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }
	internal XmlSchemaSimpleType[] BaseMemberTypes { get; }

	// Methods

	// RVA: 0x2068814 Offset: 0x2068814 VA: 0x2068814 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x20605B8 Offset: 0x20605B8 VA: 0x20605B8
	internal void .ctor(XmlSchemaSimpleType[] types) { }

	// RVA: 0x2068820 Offset: 0x2068820 VA: 0x2068820 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x206892C Offset: 0x206892C VA: 0x206892C Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2068994 Offset: 0x2068994 VA: 0x2068994 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x206899C Offset: 0x206899C VA: 0x206899C Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2068A04 Offset: 0x2068A04 VA: 0x2068A04 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2068A6C Offset: 0x2068A6C VA: 0x2068A6C Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2068A74 Offset: 0x2068A74 VA: 0x2068A74
	internal XmlSchemaSimpleType[] get_BaseMemberTypes() { }

	// RVA: 0x20603FC Offset: 0x20603FC VA: 0x20603FC
	internal bool HasAtomicMembers() { }

	// RVA: 0x2060854 Offset: 0x2060854 VA: 0x2060854
	internal bool IsUnionBaseOf(DatatypeImplementation derivedType) { }

	// RVA: 0x2068A7C Offset: 0x2068A7C VA: 0x2068A7C Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x2068C68 Offset: 0x2068C68 VA: 0x2068C68 Slot: 17
	internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x20690D4 Offset: 0x20690D4 VA: 0x20690D4
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
