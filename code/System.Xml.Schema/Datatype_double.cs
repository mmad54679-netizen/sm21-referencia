// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195669-195719

internal class Datatype_double : Datatype_anySimpleType // TypeDefIndex: 2178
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

	// RVA: 0x2065ADC Offset: 0x2065ADC VA: 0x2065ADC Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2065AE8 Offset: 0x2065AE8 VA: 0x2065AE8 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2065B50 Offset: 0x2065B50 VA: 0x2065B50 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2065B58 Offset: 0x2065B58 VA: 0x2065B58 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2065BC0 Offset: 0x2065BC0 VA: 0x2065BC0 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2065C28 Offset: 0x2065C28 VA: 0x2065C28 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x2065C30 Offset: 0x2065C30 VA: 0x2065C30 Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2065C38 Offset: 0x2065C38 VA: 0x2065C38 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2065CD4 Offset: 0x2065CD4 VA: 0x2065CD4 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205DFC8 Offset: 0x205DFC8 VA: 0x205DFC8
	public void .ctor() { }

	// RVA: 0x2065E20 Offset: 0x2065E20 VA: 0x2065E20
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
