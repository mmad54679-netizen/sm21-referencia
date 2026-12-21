// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196597-196641

internal class Datatype_long : Datatype_integer // TypeDefIndex: 2215
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8
	private static readonly FacetsChecker numeric10FacetsChecker; // 0x10

	// Properties
	internal override FacetsChecker FacetsChecker { get; }
	internal override bool HasValueFacets { get; }
	public override XmlTypeCode TypeCode { get; }
	public override Type ValueType { get; }
	internal override Type ListValueType { get; }

	// Methods

	// RVA: 0x20678A4 Offset: 0x20678A4 VA: 0x20678A4 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x206790C Offset: 0x206790C VA: 0x206790C Slot: 11
	internal override bool get_HasValueFacets() { }

	// RVA: 0x2067914 Offset: 0x2067914 VA: 0x2067914 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x206791C Offset: 0x206791C VA: 0x206791C Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x20679B8 Offset: 0x20679B8 VA: 0x20679B8 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x2067A20 Offset: 0x2067A20 VA: 0x2067A20 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2067A88 Offset: 0x2067A88 VA: 0x2067A88 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205E4CC Offset: 0x205E4CC VA: 0x205E4CC
	public void .ctor() { }

	// RVA: 0x2067BD4 Offset: 0x2067BD4 VA: 0x2067BD4
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
