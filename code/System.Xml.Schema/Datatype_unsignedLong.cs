// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196794-196834

internal class Datatype_unsignedLong : Datatype_nonNegativeInteger // TypeDefIndex: 2220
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

	// Methods

	// RVA: 0x2069A24 Offset: 0x2069A24 VA: 0x2069A24 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2069A8C Offset: 0x2069A8C VA: 0x2069A8C Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2069A94 Offset: 0x2069A94 VA: 0x2069A94 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2069B30 Offset: 0x2069B30 VA: 0x2069B30 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2069B98 Offset: 0x2069B98 VA: 0x2069B98 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2069C00 Offset: 0x2069C00 VA: 0x2069C00 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205EA78 Offset: 0x205EA78 VA: 0x205EA78
	public void .ctor() { }

	// RVA: 0x2069D8C Offset: 0x2069D8C VA: 0x2069D8C
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
