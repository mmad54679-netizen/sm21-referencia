// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 330187-330301

public struct SqlInt32 : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5454
{
	// Fields
	private bool m_fNotNull; // 0x0
	private int m_value; // 0x4
	private static readonly long s_iIntMin; // 0x0
	private static readonly long s_lBitNotIntMax; // 0x8
	public static readonly SqlInt32 Null; // 0x10
	public static readonly SqlInt32 Zero; // 0x18
	public static readonly SqlInt32 MinValue; // 0x20
	public static readonly SqlInt32 MaxValue; // 0x28

	// Properties
	public bool IsNull { get; }
	public int Value { get; }

	// Methods

	// RVA: 0xF326DC Offset: 0xF326DC VA: 0xF326DC
	private void .ctor(bool fNull) { }

	// RVA: 0xF326E8 Offset: 0xF326E8 VA: 0xF326E8
	public void .ctor(int value) { }

	// RVA: 0xF326F8 Offset: 0xF326F8 VA: 0xF326F8 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF32708 Offset: 0xF32708 VA: 0xF32708
	public int get_Value() { }

	// RVA: 0x1787A74 Offset: 0x1787A74 VA: 0x1787A74
	public static SqlInt32 op_Implicit(int x) { }

	// RVA: 0xF32710 Offset: 0xF32710 VA: 0xF32710 Slot: 3
	public override string ToString() { }

	// RVA: 0x1787AA4 Offset: 0x1787AA4 VA: 0x1787AA4
	public static SqlInt32 op_UnaryNegation(SqlInt32 x) { }

	// RVA: 0x1787B3C Offset: 0x1787B3C VA: 0x1787B3C
	public static SqlInt32 op_Addition(SqlInt32 x, SqlInt32 y) { }

	// RVA: 0x1787C8C Offset: 0x1787C8C VA: 0x1787C8C
	public static SqlInt32 op_Subtraction(SqlInt32 x, SqlInt32 y) { }

	// RVA: 0x1787DCC Offset: 0x1787DCC VA: 0x1787DCC
	public static SqlInt32 op_Multiply(SqlInt32 x, SqlInt32 y) { }

	// RVA: 0x1787F20 Offset: 0x1787F20 VA: 0x1787F20
	public static SqlInt32 op_Division(SqlInt32 x, SqlInt32 y) { }

	// RVA: 0x1788090 Offset: 0x1788090 VA: 0x1788090
	public static SqlInt32 op_Implicit(SqlByte x) { }

	// RVA: 0x178813C Offset: 0x178813C VA: 0x178813C
	public static SqlInt32 op_Implicit(SqlInt16 x) { }

	// RVA: 0x17881E8 Offset: 0x17881E8 VA: 0x17881E8
	public static SqlInt32 op_Explicit(SqlInt64 x) { }

	// RVA: 0x1787C7C Offset: 0x1787C7C VA: 0x1787C7C
	private static bool SameSignInt(int x, int y) { }

	// RVA: 0x17882E0 Offset: 0x17882E0 VA: 0x17882E0
	public static SqlBoolean op_Equality(SqlInt32 x, SqlInt32 y) { }

	// RVA: 0x1788394 Offset: 0x1788394 VA: 0x1788394
	public static SqlBoolean op_LessThan(SqlInt32 x, SqlInt32 y) { }

	// RVA: 0x1788448 Offset: 0x1788448 VA: 0x1788448
	public static SqlBoolean op_GreaterThan(SqlInt32 x, SqlInt32 y) { }

	// RVA: 0x17884FC Offset: 0x17884FC VA: 0x17884FC
	public static SqlBoolean LessThan(SqlInt32 x, SqlInt32 y) { }

	// RVA: 0x1788578 Offset: 0x1788578 VA: 0x1788578
	public static SqlBoolean GreaterThan(SqlInt32 x, SqlInt32 y) { }

	// RVA: 0xF32718 Offset: 0xF32718 VA: 0xF32718
	public SqlDouble ToSqlDouble() { }

	// RVA: 0xF32720 Offset: 0xF32720 VA: 0xF32720
	public SqlInt64 ToSqlInt64() { }

	// RVA: 0xF32728 Offset: 0xF32728 VA: 0xF32728 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF32730 Offset: 0xF32730 VA: 0xF32730
	public int CompareTo(SqlInt32 value) { }

	// RVA: 0xF32738 Offset: 0xF32738 VA: 0xF32738 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF32740 Offset: 0xF32740 VA: 0xF32740 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF32748 Offset: 0xF32748 VA: 0xF32748 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF32750 Offset: 0xF32750 VA: 0xF32750 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF32758 Offset: 0xF32758 VA: 0xF32758 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1788CE8 Offset: 0x1788CE8 VA: 0x1788CE8
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1788D5C Offset: 0x1788D5C VA: 0x1788D5C
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8FC4 Offset: 0xDF8FC4 VA: 0xDF8FC4
[Serializable]
