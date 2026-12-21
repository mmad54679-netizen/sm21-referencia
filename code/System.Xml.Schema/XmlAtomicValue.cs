// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 200609-200698

public sealed class XmlAtomicValue : XPathItem, ICloneable // TypeDefIndex: 2292
{
	// Fields
	private XmlSchemaType xmlType; // 0x10
	private object objVal; // 0x18
	private TypeCode clrType; // 0x20
	private XmlAtomicValue.Union unionVal; // 0x28
	private XmlAtomicValue.NamespacePrefixForQName nsPrefix; // 0x30

	// Properties
	public override XmlSchemaType XmlType { get; }
	public override Type ValueType { get; }
	public override object TypedValue { get; }
	public override bool ValueAsBoolean { get; }
	public override DateTime ValueAsDateTime { get; }
	public override double ValueAsDouble { get; }
	public override int ValueAsInt { get; }
	public override long ValueAsLong { get; }
	public override string Value { get; }

	// Methods

	// RVA: 0x1F0F350 Offset: 0x1F0F350 VA: 0x1F0F350
	internal void .ctor(XmlSchemaType xmlType, bool value) { }

	// RVA: 0x1F0F75C Offset: 0x1F0F75C VA: 0x1F0F75C
	internal void .ctor(XmlSchemaType xmlType, DateTime value) { }

	// RVA: 0x1F0FCD8 Offset: 0x1F0FCD8 VA: 0x1F0FCD8
	internal void .ctor(XmlSchemaType xmlType, double value) { }

	// RVA: 0x1F0FF7C Offset: 0x1F0FF7C VA: 0x1F0FF7C
	internal void .ctor(XmlSchemaType xmlType, int value) { }

	// RVA: 0x1F10218 Offset: 0x1F10218 VA: 0x1F10218
	internal void .ctor(XmlSchemaType xmlType, long value) { }

	// RVA: 0x1F104CC Offset: 0x1F104CC VA: 0x1F104CC
	internal void .ctor(XmlSchemaType xmlType, string value) { }

	// RVA: 0x1F126AC Offset: 0x1F126AC VA: 0x1F126AC
	internal void .ctor(XmlSchemaType xmlType, string value, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F0FA20 Offset: 0x1F0FA20 VA: 0x1F0FA20
	internal void .ctor(XmlSchemaType xmlType, object value) { }

	// RVA: 0x1F11D48 Offset: 0x1F11D48 VA: 0x1F11D48
	internal void .ctor(XmlSchemaType xmlType, object value, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F1295C Offset: 0x1F1295C VA: 0x1F1295C Slot: 15
	private object System.ICloneable.Clone() { }

	// RVA: 0x1F12960 Offset: 0x1F12960 VA: 0x1F12960 Slot: 4
	public override XmlSchemaType get_XmlType() { }

	// RVA: 0x1F12968 Offset: 0x1F12968 VA: 0x1F12968 Slot: 7
	public override Type get_ValueType() { }

	// RVA: 0x1F12994 Offset: 0x1F12994 VA: 0x1F12994 Slot: 6
	public override object get_TypedValue() { }

	// RVA: 0x1F12B74 Offset: 0x1F12B74 VA: 0x1F12B74 Slot: 8
	public override bool get_ValueAsBoolean() { }

	// RVA: 0x1F12C5C Offset: 0x1F12C5C VA: 0x1F12C5C Slot: 9
	public override DateTime get_ValueAsDateTime() { }

	// RVA: 0x1F12D58 Offset: 0x1F12D58 VA: 0x1F12D58 Slot: 10
	public override double get_ValueAsDouble() { }

	// RVA: 0x1F12E4C Offset: 0x1F12E4C VA: 0x1F12E4C Slot: 11
	public override int get_ValueAsInt() { }

	// RVA: 0x1F12F3C Offset: 0x1F12F3C VA: 0x1F12F3C Slot: 12
	public override long get_ValueAsLong() { }

	// RVA: 0x1F13038 Offset: 0x1F13038 VA: 0x1F13038 Slot: 14
	public override object ValueAs(Type type, IXmlNamespaceResolver nsResolver) { }

	// RVA: 0x1F1326C Offset: 0x1F1326C VA: 0x1F1326C Slot: 5
	public override string get_Value() { }

	// RVA: 0x1F1337C Offset: 0x1F1337C VA: 0x1F1337C Slot: 3
	public override string ToString() { }

	// RVA: 0x1F12854 Offset: 0x1F12854 VA: 0x1F12854
	private string GetPrefixFromQName(string value) { }
}

// Namespace: 
