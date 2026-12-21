// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196835-196875

internal class Datatype_unsignedInt : Datatype_unsignedLong // TypeDefIndex: 2221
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

	// RVA: 0x20695D0 Offset: 0x20695D0 VA: 0x20695D0 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2069638 Offset: 0x2069638 VA: 0x2069638 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2069640 Offset: 0x2069640 VA: 0x2069640 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x20696DC Offset: 0x20696DC VA: 0x20696DC Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2069744 Offset: 0x2069744 VA: 0x2069744 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x20697AC Offset: 0x20697AC VA: 0x20697AC Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205EA14 Offset: 0x205EA14 VA: 0x205EA14
	public void .ctor() { }

	// RVA: 0x20698F8 Offset: 0x20698F8 VA: 0x20698F8
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
