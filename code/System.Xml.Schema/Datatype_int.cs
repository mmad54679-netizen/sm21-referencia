// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196642-196682

internal class Datatype_int : Datatype_long // TypeDefIndex: 2216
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

	// RVA: 0x2067340 Offset: 0x2067340 VA: 0x2067340 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x20673A8 Offset: 0x20673A8 VA: 0x20673A8 Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x20673B0 Offset: 0x20673B0 VA: 0x20673B0 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x206744C Offset: 0x206744C VA: 0x206744C Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x20674B4 Offset: 0x20674B4 VA: 0x20674B4 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x206751C Offset: 0x206751C VA: 0x206751C Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205E400 Offset: 0x205E400 VA: 0x205E400
	public void .ctor() { }

	// RVA: 0x2067668 Offset: 0x2067668 VA: 0x2067668
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
