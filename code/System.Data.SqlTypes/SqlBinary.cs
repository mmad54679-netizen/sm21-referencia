// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 329032-329107

public struct SqlBinary : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5443
{
	// Fields
	private byte[] _value; // 0x0
	public static readonly SqlBinary Null; // 0x0

	// Properties
	public bool IsNull { get; }
	public byte[] Value { get; }

	// Methods

	// RVA: 0xF40578 Offset: 0xF40578 VA: 0xF40578
	private void .ctor(bool fNull) { }

	// RVA: 0xF40580 Offset: 0xF40580 VA: 0xF40580
	public void .ctor(byte[] value) { }

	// RVA: 0xF40588 Offset: 0xF40588 VA: 0xF40588 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF40598 Offset: 0xF40598 VA: 0xF40598
	public byte[] get_Value() { }

	// RVA: 0x1B7510C Offset: 0x1B7510C VA: 0x1B7510C
	public static SqlBinary op_Implicit(byte[] x) { }

	// RVA: 0xF405A0 Offset: 0xF405A0 VA: 0xF405A0 Slot: 3
	public override string ToString() { }

	// RVA: 0x1B75228 Offset: 0x1B75228 VA: 0x1B75228
	private static EComparison PerformCompareByte(byte[] x, byte[] y) { }

	// RVA: 0x1B75334 Offset: 0x1B75334 VA: 0x1B75334
	public static SqlBoolean op_Equality(SqlBinary x, SqlBinary y) { }

	// RVA: 0x1B75430 Offset: 0x1B75430 VA: 0x1B75430
	public static SqlBoolean op_LessThan(SqlBinary x, SqlBinary y) { }

	// RVA: 0x1B75518 Offset: 0x1B75518 VA: 0x1B75518
	public static SqlBoolean op_GreaterThan(SqlBinary x, SqlBinary y) { }

	// RVA: 0xF405A8 Offset: 0xF405A8 VA: 0xF405A8 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF405B0 Offset: 0xF405B0 VA: 0xF405B0
	public int CompareTo(SqlBinary value) { }

	// RVA: 0xF405B8 Offset: 0xF405B8 VA: 0xF405B8 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x1B759A8 Offset: 0x1B759A8 VA: 0x1B759A8
	internal static int HashByteArray(byte[] rgbValue, int length) { }

	// RVA: 0xF405C0 Offset: 0xF405C0 VA: 0xF405C0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF405C8 Offset: 0xF405C8 VA: 0xF405C8 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF405D0 Offset: 0xF405D0 VA: 0xF405D0 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF405D8 Offset: 0xF405D8 VA: 0xF405D8 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1B75D8C Offset: 0x1B75D8C VA: 0x1B75D8C
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1B75E00 Offset: 0x1B75E00 VA: 0x1B75E00
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8D44 Offset: 0xDF8D44 VA: 0xDF8D44
[Serializable]
