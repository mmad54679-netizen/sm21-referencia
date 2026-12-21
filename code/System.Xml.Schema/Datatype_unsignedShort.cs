// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196876-196916

internal class Datatype_unsignedShort : Datatype_unsignedInt // TypeDefIndex: 2222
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

	// RVA: 0x2069EB8 Offset: 0x2069EB8 VA: 0x2069EB8 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x2069F20 Offset: 0x2069F20 VA: 0x2069F20 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x2069F28 Offset: 0x2069F28 VA: 0x2069F28 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2069FC4 Offset: 0x2069FC4 VA: 0x2069FC4 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x206A02C Offset: 0x206A02C VA: 0x206A02C Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x206A094 Offset: 0x206A094 VA: 0x206A094 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205EADC Offset: 0x205EADC VA: 0x205EADC
	public void .ctor() { }

	// RVA: 0x206A1E0 Offset: 0x206A1E0 VA: 0x206A1E0
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
