// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196724-196764

internal class Datatype_byte : Datatype_short // TypeDefIndex: 2218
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

	// RVA: 0x206451C Offset: 0x206451C VA: 0x206451C Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2064584 Offset: 0x2064584 VA: 0x2064584 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x206458C Offset: 0x206458C VA: 0x206458C Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2064628 Offset: 0x2064628 VA: 0x2064628 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2064690 Offset: 0x2064690 VA: 0x2064690 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x20646F8 Offset: 0x20646F8 VA: 0x20646F8 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205DC94 Offset: 0x205DC94 VA: 0x205DC94
	public void .ctor() { }

	// RVA: 0x2064844 Offset: 0x2064844 VA: 0x2064844
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
