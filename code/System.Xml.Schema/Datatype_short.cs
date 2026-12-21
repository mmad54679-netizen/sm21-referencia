// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 196683-196723

internal class Datatype_short : Datatype_int // TypeDefIndex: 2217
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

	// RVA: 0x2068244 Offset: 0x2068244 VA: 0x2068244 Slot: 18
	internal override FacetsChecker get_FacetsChecker() { }

	// RVA: 0x20682AC Offset: 0x20682AC VA: 0x20682AC Slot: 8
	public override XmlTypeCode get_TypeCode() { }

	// RVA: 0x20682B4 Offset: 0x20682B4 VA: 0x20682B4 Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x2068350 Offset: 0x2068350 VA: 0x2068350 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x20683B8 Offset: 0x20683B8 VA: 0x20683B8 Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x2068420 Offset: 0x2068420 VA: 0x2068420 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205E7AC Offset: 0x205E7AC VA: 0x205E7AC
	public void .ctor() { }

	// RVA: 0x206856C Offset: 0x206856C VA: 0x206856C
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
