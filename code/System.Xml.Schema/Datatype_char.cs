// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197055-197093

internal class Datatype_char : Datatype_anySimpleType // TypeDefIndex: 2229
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8

	// Properties
	public override Type ValueType { get; }
	internal override Type ListValueType { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }

	// Methods

	// RVA: 0x206494C Offset: 0x206494C VA: 0x206494C Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x20649B4 Offset: 0x20649B4 VA: 0x20649B4 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2064A1C Offset: 0x2064A1C VA: 0x2064A1C Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x2064A24 Offset: 0x2064A24 VA: 0x2064A24 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2064AC0 Offset: 0x2064AC0 VA: 0x2064AC0 Slot: 6
	public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

	// RVA: 0x2064C88 Offset: 0x2064C88 VA: 0x2064C88 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205DCF8 Offset: 0x205DCF8 VA: 0x205DCF8
	public void .ctor() { }

	// RVA: 0x2064D38 Offset: 0x2064D38 VA: 0x2064D38
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
