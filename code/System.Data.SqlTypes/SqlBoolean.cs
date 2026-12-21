// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 329108-329205

public struct SqlBoolean : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5444
{
	// Fields
	private byte m_value; // 0x0
	public static readonly SqlBoolean True; // 0x0
	public static readonly SqlBoolean False; // 0x1
	public static readonly SqlBoolean Null; // 0x2
	public static readonly SqlBoolean Zero; // 0x3
	public static readonly SqlBoolean One; // 0x4

	// Properties
	public bool IsNull { get; }
	public bool Value { get; }
	public bool IsTrue { get; }
	public bool IsFalse { get; }
	public byte ByteValue { get; }

	// Methods

	// RVA: 0xF405E0 Offset: 0xF405E0 VA: 0xF405E0
	public void .ctor(bool value) { }

	// RVA: 0xF405F4 Offset: 0xF405F4 VA: 0xF405F4
	public void .ctor(int value) { }

	// RVA: 0xF40608 Offset: 0xF40608 VA: 0xF40608
	private void .ctor(int value, bool fNull) { }

	// RVA: 0xF40624 Offset: 0xF40624 VA: 0xF40624 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF40634 Offset: 0xF40634 VA: 0xF40634
	public bool get_Value() { }

	// RVA: 0xF4063C Offset: 0xF4063C VA: 0xF4063C
	public bool get_IsTrue() { }

	// RVA: 0xF4064C Offset: 0xF4064C VA: 0xF4064C
	public bool get_IsFalse() { }

	// RVA: 0x1B75EB0 Offset: 0x1B75EB0 VA: 0x1B75EB0
	public static SqlBoolean op_Implicit(bool x) { }

	// RVA: 0x1B7583C Offset: 0x1B7583C VA: 0x1B7583C
	public static bool op_True(SqlBoolean x) { }

	// RVA: 0x1B75EC0 Offset: 0x1B75EC0 VA: 0x1B75EC0
	public static SqlBoolean op_BitwiseAnd(SqlBoolean x, SqlBoolean y) { }

	// RVA: 0x1B75FB8 Offset: 0x1B75FB8 VA: 0x1B75FB8
	public static SqlBoolean op_BitwiseOr(SqlBoolean x, SqlBoolean y) { }

	// RVA: 0xF4065C Offset: 0xF4065C VA: 0xF4065C
	public byte get_ByteValue() { }

	// RVA: 0xF40664 Offset: 0xF40664 VA: 0xF40664 Slot: 3
	public override string ToString() { }

	// RVA: 0x1B761A0 Offset: 0x1B761A0 VA: 0x1B761A0
	public static SqlBoolean op_Equality(SqlBoolean x, SqlBoolean y) { }

	// RVA: 0x1B76240 Offset: 0x1B76240 VA: 0x1B76240
	public static SqlBoolean And(SqlBoolean x, SqlBoolean y) { }

	// RVA: 0x1B762BC Offset: 0x1B762BC VA: 0x1B762BC
	public static SqlBoolean Or(SqlBoolean x, SqlBoolean y) { }

	// RVA: 0xF4066C Offset: 0xF4066C VA: 0xF4066C Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF40674 Offset: 0xF40674 VA: 0xF40674
	public int CompareTo(SqlBoolean value) { }

	// RVA: 0xF40680 Offset: 0xF40680 VA: 0xF40680 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF40688 Offset: 0xF40688 VA: 0xF40688 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF40690 Offset: 0xF40690 VA: 0xF40690 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF40698 Offset: 0xF40698 VA: 0xF40698 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF406A0 Offset: 0xF406A0 VA: 0xF406A0 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1B767E4 Offset: 0x1B767E4 VA: 0x1B767E4
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1B76858 Offset: 0x1B76858 VA: 0x1B76858
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8D7C Offset: 0xDF8D7C VA: 0xDF8D7C
[Serializable]
