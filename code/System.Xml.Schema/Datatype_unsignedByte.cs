// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196917-196957

internal class Datatype_unsignedByte : Datatype_unsignedShort // TypeDefIndex: 2223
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

	// RVA: 0x206917C Offset: 0x206917C VA: 0x206917C Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x20691E4 Offset: 0x20691E4 VA: 0x20691E4 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x20691EC Offset: 0x20691EC VA: 0x20691EC Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2069288 Offset: 0x2069288 VA: 0x2069288 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x20692F0 Offset: 0x20692F0 VA: 0x20692F0 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2069358 Offset: 0x2069358 VA: 0x2069358 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205E9B0 Offset: 0x205E9B0 VA: 0x205E9B0
	public void .ctor() { }

	// RVA: 0x20694A4 Offset: 0x20694A4 VA: 0x20694A4
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
