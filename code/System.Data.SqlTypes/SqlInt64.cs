// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 330302-330431

public struct SqlInt64 : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5455
{
	// Fields
	private bool m_fNotNull; // 0x0
	private long m_value; // 0x8
	private static readonly long s_lLowIntMask; // 0x0
	private static readonly long s_lHighIntMask; // 0x8
	public static readonly SqlInt64 Null; // 0x10
	public static readonly SqlInt64 Zero; // 0x20
	public static readonly SqlInt64 MinValue; // 0x30
	public static readonly SqlInt64 MaxValue; // 0x40

	// Properties
	public bool IsNull { get; }
	public long Value { get; }

	// Methods

	// RVA: 0xF32794 Offset: 0xF32794 VA: 0xF32794
	private void .ctor(bool fNull) { }

	// RVA: 0xF327A0 Offset: 0xF327A0 VA: 0xF327A0
	public void .ctor(long value) { }

	// RVA: 0xF327B0 Offset: 0xF327B0 VA: 0xF327B0 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF327C0 Offset: 0xF327C0 VA: 0xF327C0
	public long get_Value() { }

	// RVA: 0x1788E08 Offset: 0x1788E08 VA: 0x1788E08
	public static SqlInt64 op_Implicit(long x) { }

	// RVA: 0xF327C8 Offset: 0xF327C8 VA: 0xF327C8 Slot: 3
	public override string ToString() { }

	// RVA: 0x1788E34 Offset: 0x1788E34 VA: 0x1788E34
	public static SqlInt64 op_UnaryNegation(SqlInt64 x) { }

	// RVA: 0x1788ED0 Offset: 0x1788ED0 VA: 0x1788ED0
	public static SqlInt64 op_Addition(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0x1789024 Offset: 0x1789024 VA: 0x1789024
	public static SqlInt64 op_Subtraction(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0x1789168 Offset: 0x1789168 VA: 0x1789168
	public static SqlInt64 op_Multiply(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0x17892F0 Offset: 0x17892F0 VA: 0x17892F0
	public static SqlInt64 op_Division(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0x1789434 Offset: 0x1789434 VA: 0x1789434
	public static SqlInt64 op_Modulus(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0x178957C Offset: 0x178957C VA: 0x178957C
	public static SqlInt64 op_Implicit(SqlByte x) { }

	// RVA: 0x1787330 Offset: 0x1787330 VA: 0x1787330
	public static SqlInt64 op_Implicit(SqlInt16 x) { }

	// RVA: 0x17886C4 Offset: 0x17886C4 VA: 0x17886C4
	public static SqlInt64 op_Implicit(SqlInt32 x) { }

	// RVA: 0x1789620 Offset: 0x1789620 VA: 0x1789620
	public static SqlInt64 op_Explicit(SqlDecimal x) { }

	// RVA: 0x1789014 Offset: 0x1789014 VA: 0x1789014
	private static bool SameSignLong(long x, long y) { }

	// RVA: 0x17897F0 Offset: 0x17897F0 VA: 0x17897F0
	public static SqlBoolean op_Equality(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0x17898AC Offset: 0x17898AC VA: 0x17898AC
	public static SqlBoolean op_LessThan(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0x1789968 Offset: 0x1789968 VA: 0x1789968
	public static SqlBoolean op_GreaterThan(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0x1789A24 Offset: 0x1789A24 VA: 0x1789A24
	public static SqlBoolean LessThan(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0x1789AB8 Offset: 0x1789AB8 VA: 0x1789AB8
	public static SqlBoolean GreaterThan(SqlInt64 x, SqlInt64 y) { }

	// RVA: 0xF327D0 Offset: 0xF327D0 VA: 0xF327D0
	public SqlByte ToSqlByte() { }

	// RVA: 0xF327EC Offset: 0xF327EC VA: 0xF327EC
	public SqlDouble ToSqlDouble() { }

	// RVA: 0xF327F4 Offset: 0xF327F4 VA: 0xF327F4
	public SqlInt16 ToSqlInt16() { }

	// RVA: 0xF32810 Offset: 0xF32810 VA: 0xF32810
	public SqlInt32 ToSqlInt32() { }

	// RVA: 0xF32818 Offset: 0xF32818 VA: 0xF32818
	public SqlDecimal ToSqlDecimal() { }

	// RVA: 0xF32820 Offset: 0xF32820 VA: 0xF32820 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF32828 Offset: 0xF32828 VA: 0xF32828
	public int CompareTo(SqlInt64 value) { }

	// RVA: 0xF32830 Offset: 0xF32830 VA: 0xF32830 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF32838 Offset: 0xF32838 VA: 0xF32838 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF32840 Offset: 0xF32840 VA: 0xF32840 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF32848 Offset: 0xF32848 VA: 0xF32848 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF32850 Offset: 0xF32850 VA: 0xF32850 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x178A340 Offset: 0x178A340 VA: 0x178A340
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x178A3B4 Offset: 0x178A3B4 VA: 0x178A3B4
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8FFC Offset: 0xDF8FFC VA: 0xDF8FFC
[Serializable]
