// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 195772-195822

internal class Datatype_duration : Datatype_anySimpleType // TypeDefIndex: 2180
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

	// RVA: 0x20660F8 Offset: 0x20660F8 VA: 0x20660F8 Slot: 25
	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	// RVA: 0x2066104 Offset: 0x2066104 VA: 0x2066104 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x206616C Offset: 0x206616C VA: 0x206616C Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2066174 Offset: 0x2066174 VA: 0x2066174 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x20661DC Offset: 0x20661DC VA: 0x20661DC Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2066244 Offset: 0x2066244 VA: 0x2066244 Slot: 19
	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	// RVA: 0x206624C Offset: 0x206624C VA: 0x206624C Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2066254 Offset: 0x2066254 VA: 0x2066254 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x20662F0 Offset: 0x20662F0 VA: 0x20662F0 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205E090 Offset: 0x205E090 VA: 0x205E090
	public void .ctor() { }

	// RVA: 0x206649C Offset: 0x206649C VA: 0x206649C
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
