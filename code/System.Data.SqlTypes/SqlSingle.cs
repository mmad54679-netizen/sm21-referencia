// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 330571-330691

public struct SqlSingle : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5457
{
	// Fields
	private bool _fNotNull; // 0x0
	private float _value; // 0x4
	public static readonly SqlSingle Null; // 0x0
	public static readonly SqlSingle Zero; // 0x8
	public static readonly SqlSingle MinValue; // 0x10
	public static readonly SqlSingle MaxValue; // 0x18

	// Properties
	public bool IsNull { get; }
	public float Value { get; }

	// Methods

	// RVA: 0xF32980 Offset: 0xF32980 VA: 0xF32980
	private void .ctor(bool fNull) { }

	// RVA: 0xF3298C Offset: 0xF3298C VA: 0xF3298C
	public void .ctor(float value) { }

	// RVA: 0xF32994 Offset: 0xF32994 VA: 0xF32994
	public void .ctor(double value) { }

	// RVA: 0xF329A0 Offset: 0xF329A0 VA: 0xF329A0 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF329B0 Offset: 0xF329B0 VA: 0xF329B0
	public float get_Value() { }

	// RVA: 0x178BFE4 Offset: 0x178BFE4 VA: 0x178BFE4
	public static SqlSingle op_Implicit(float x) { }

	// RVA: 0xF329B8 Offset: 0xF329B8 VA: 0xF329B8 Slot: 3
	public override string ToString() { }

	// RVA: 0x178C02C Offset: 0x178C02C VA: 0x178C02C
	public static SqlSingle op_UnaryNegation(SqlSingle x) { }

	// RVA: 0x178C0CC Offset: 0x178C0CC VA: 0x178C0CC
	public static SqlSingle op_Addition(SqlSingle x, SqlSingle y) { }

	// RVA: 0x178C1E8 Offset: 0x178C1E8 VA: 0x178C1E8
	public static SqlSingle op_Subtraction(SqlSingle x, SqlSingle y) { }

	// RVA: 0x178C304 Offset: 0x178C304 VA: 0x178C304
	public static SqlSingle op_Multiply(SqlSingle x, SqlSingle y) { }

	// RVA: 0x178C420 Offset: 0x178C420 VA: 0x178C420
	public static SqlSingle op_Division(SqlSingle x, SqlSingle y) { }

	// RVA: 0x178C578 Offset: 0x178C578 VA: 0x178C578
	public static SqlSingle op_Implicit(SqlByte x) { }

	// RVA: 0x178C628 Offset: 0x178C628 VA: 0x178C628
	public static SqlSingle op_Implicit(SqlInt16 x) { }

	// RVA: 0x178C6D0 Offset: 0x178C6D0 VA: 0x178C6D0
	public static SqlSingle op_Implicit(SqlInt32 x) { }

	// RVA: 0x178C774 Offset: 0x178C774 VA: 0x178C774
	public static SqlSingle op_Implicit(SqlInt64 x) { }

	// RVA: 0x178C818 Offset: 0x178C818 VA: 0x178C818
	public static SqlSingle op_Implicit(SqlMoney x) { }

	// RVA: 0x178C8BC Offset: 0x178C8BC VA: 0x178C8BC
	public static SqlSingle op_Implicit(SqlDecimal x) { }

	// RVA: 0x1785534 Offset: 0x1785534 VA: 0x1785534
	public static SqlSingle op_Explicit(SqlDouble x) { }

	// RVA: 0x178C968 Offset: 0x178C968 VA: 0x178C968
	public static SqlBoolean op_Equality(SqlSingle x, SqlSingle y) { }

	// RVA: 0x178CA24 Offset: 0x178CA24 VA: 0x178CA24
	public static SqlBoolean op_LessThan(SqlSingle x, SqlSingle y) { }

	// RVA: 0x178CAE0 Offset: 0x178CAE0 VA: 0x178CAE0
	public static SqlBoolean op_GreaterThan(SqlSingle x, SqlSingle y) { }

	// RVA: 0x178CB9C Offset: 0x178CB9C VA: 0x178CB9C
	public static SqlBoolean LessThan(SqlSingle x, SqlSingle y) { }

	// RVA: 0x178CC18 Offset: 0x178CC18 VA: 0x178CC18
	public static SqlBoolean GreaterThan(SqlSingle x, SqlSingle y) { }

	// RVA: 0xF329C0 Offset: 0xF329C0 VA: 0xF329C0
	public SqlDouble ToSqlDouble() { }

	// RVA: 0xF329C8 Offset: 0xF329C8 VA: 0xF329C8 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF329D0 Offset: 0xF329D0 VA: 0xF329D0
	public int CompareTo(SqlSingle value) { }

	// RVA: 0xF329D8 Offset: 0xF329D8 VA: 0xF329D8 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF329E0 Offset: 0xF329E0 VA: 0xF329E0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF329E8 Offset: 0xF329E8 VA: 0xF329E8 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF329F0 Offset: 0xF329F0 VA: 0xF329F0 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF329F8 Offset: 0xF329F8 VA: 0xF329F8 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x178D288 Offset: 0x178D288 VA: 0x178D288
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x178D2FC Offset: 0x178D2FC VA: 0x178D2FC
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[FlagsAttribute] // RVA: 0xDF906C Offset: 0xDF906C VA: 0xDF906C
