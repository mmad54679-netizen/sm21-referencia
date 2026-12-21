// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 330079-330186

public struct SqlInt16 : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5453
{
	// Fields
	private bool m_fNotNull; // 0x0
	private short m_value; // 0x2
	private static readonly int s_MASKI2; // 0x0
	public static readonly SqlInt16 Null; // 0x4
	public static readonly SqlInt16 Zero; // 0x8
	public static readonly SqlInt16 MinValue; // 0xC
	public static readonly SqlInt16 MaxValue; // 0x10

	// Properties
	public bool IsNull { get; }
	public short Value { get; }

	// Methods

	// RVA: 0xF32620 Offset: 0xF32620 VA: 0xF32620
	private void .ctor(bool fNull) { }

	// RVA: 0xF3262C Offset: 0xF3262C VA: 0xF3262C
	public void .ctor(short value) { }

	// RVA: 0xF3263C Offset: 0xF3263C VA: 0xF3263C Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF3264C Offset: 0xF3264C VA: 0xF3264C
	public short get_Value() { }

	// RVA: 0x1786848 Offset: 0x1786848 VA: 0x1786848
	public static SqlInt16 op_Implicit(short x) { }

	// RVA: 0xF32654 Offset: 0xF32654 VA: 0xF32654 Slot: 3
	public override string ToString() { }

	// RVA: 0x1786878 Offset: 0x1786878 VA: 0x1786878
	public static SqlInt16 op_UnaryNegation(SqlInt16 x) { }

	// RVA: 0x1786910 Offset: 0x1786910 VA: 0x1786910
	public static SqlInt16 op_Addition(SqlInt16 x, SqlInt16 y) { }

	// RVA: 0x1786A10 Offset: 0x1786A10 VA: 0x1786A10
	public static SqlInt16 op_Subtraction(SqlInt16 x, SqlInt16 y) { }

	// RVA: 0x1786B10 Offset: 0x1786B10 VA: 0x1786B10
	public static SqlInt16 op_Multiply(SqlInt16 x, SqlInt16 y) { }

	// RVA: 0x1786C64 Offset: 0x1786C64 VA: 0x1786C64
	public static SqlInt16 op_Division(SqlInt16 x, SqlInt16 y) { }

	// RVA: 0x1786DB4 Offset: 0x1786DB4 VA: 0x1786DB4
	public static SqlInt16 op_Implicit(SqlByte x) { }

	// RVA: 0x1786E60 Offset: 0x1786E60 VA: 0x1786E60
	public static SqlInt16 op_Explicit(SqlInt64 x) { }

	// RVA: 0x1786F58 Offset: 0x1786F58 VA: 0x1786F58
	public static SqlBoolean op_Equality(SqlInt16 x, SqlInt16 y) { }

	// RVA: 0x1787008 Offset: 0x1787008 VA: 0x1787008
	public static SqlBoolean op_LessThan(SqlInt16 x, SqlInt16 y) { }

	// RVA: 0x17870B8 Offset: 0x17870B8 VA: 0x17870B8
	public static SqlBoolean op_GreaterThan(SqlInt16 x, SqlInt16 y) { }

	// RVA: 0x1787168 Offset: 0x1787168 VA: 0x1787168
	public static SqlBoolean LessThan(SqlInt16 x, SqlInt16 y) { }

	// RVA: 0x17871E4 Offset: 0x17871E4 VA: 0x17871E4
	public static SqlBoolean GreaterThan(SqlInt16 x, SqlInt16 y) { }

	// RVA: 0xF3265C Offset: 0xF3265C VA: 0xF3265C
	public SqlDouble ToSqlDouble() { }

	// RVA: 0xF32664 Offset: 0xF32664 VA: 0xF32664
	public SqlInt64 ToSqlInt64() { }

	// RVA: 0xF3266C Offset: 0xF3266C VA: 0xF3266C Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF32674 Offset: 0xF32674 VA: 0xF32674
	public int CompareTo(SqlInt16 value) { }

	// RVA: 0xF32680 Offset: 0xF32680 VA: 0xF32680 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF32688 Offset: 0xF32688 VA: 0xF32688 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF32690 Offset: 0xF32690 VA: 0xF32690 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF32698 Offset: 0xF32698 VA: 0xF32698 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF326A0 Offset: 0xF326A0 VA: 0xF326A0 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1787958 Offset: 0x1787958 VA: 0x1787958
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x17879CC Offset: 0x17879CC VA: 0x17879CC
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8F8C Offset: 0xDF8F8C VA: 0xDF8F8C
[Serializable]
