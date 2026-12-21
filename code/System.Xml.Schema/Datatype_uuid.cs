// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197109-197147

internal class Datatype_uuid : Datatype_anySimpleType // TypeDefIndex: 2231
{
	// Fields
	private static readonly Type atomicValueType; // 0x0
	private static readonly Type listValueType; // 0x8

	// Properties
	public override Type ValueType { get; }
	internal override Type ListValueType { get; }
	internal override RestrictionFlags ValidRestrictionFlags { get; }

	// Methods

	// RVA: 0x206A384 Offset: 0x206A384 VA: 0x206A384 Slot: 4
	public override Type get_ValueType() { }

	// RVA: 0x206A3EC Offset: 0x206A3EC VA: 0x206A3EC Slot: 26
	internal override Type get_ListValueType() { }

	// RVA: 0x206A454 Offset: 0x206A454 VA: 0x206A454 Slot: 27
	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	// RVA: 0x206A45C Offset: 0x206A45C VA: 0x206A45C Slot: 14
	internal override int Compare(object value1, object value2) { }

	// RVA: 0x206A508 Offset: 0x206A508 VA: 0x206A508 Slot: 6
	public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

	// RVA: 0x206A6D0 Offset: 0x206A6D0 VA: 0x206A6D0 Slot: 16
	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	// RVA: 0x205EB40 Offset: 0x205EB40 VA: 0x205EB40
	public void .ctor() { }

	// RVA: 0x206A788 Offset: 0x206A788 VA: 0x206A788
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
