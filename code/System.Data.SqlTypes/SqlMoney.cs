// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 330432-330570

public struct SqlMoney : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5456
{
	// Fields
	private bool _fNotNull; // 0x0
	private long _value; // 0x8
	internal static readonly int s_iMoneyScale; // 0x0
	private static readonly long s_lTickBase; // 0x8
	private static readonly double s_dTickBase; // 0x10
	private static readonly long s_minLong; // 0x18
	private static readonly long s_maxLong; // 0x20
	public static readonly SqlMoney Null; // 0x28
	public static readonly SqlMoney Zero; // 0x38
	public static readonly SqlMoney MinValue; // 0x48
	public static readonly SqlMoney MaxValue; // 0x58

	// Properties
	public bool IsNull { get; }
	public Decimal Value { get; }

	// Methods

	// RVA: 0xF3288C Offset: 0xF3288C VA: 0xF3288C
	private void .ctor(bool fNull) { }

	// RVA: 0xF32898 Offset: 0xF32898 VA: 0xF32898
	internal void .ctor(long value, int ignored) { }

	// RVA: 0xF328A8 Offset: 0xF328A8 VA: 0xF328A8
	public void .ctor(int value) { }

	// RVA: 0xF328B0 Offset: 0xF328B0 VA: 0xF328B0
	public void .ctor(long value) { }

	// RVA: 0xF328B8 Offset: 0xF328B8 VA: 0xF328B8
	public void .ctor(Decimal value) { }

	// RVA: 0xF328C0 Offset: 0xF328C0 VA: 0xF328C0 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF328D0 Offset: 0xF328D0 VA: 0xF328D0
	public Decimal get_Value() { }

	// RVA: 0xF328D8 Offset: 0xF328D8 VA: 0xF328D8
	public Decimal ToDecimal() { }

	// RVA: 0xF328E0 Offset: 0xF328E0 VA: 0xF328E0
	public double ToDouble() { }

	// RVA: 0x178A8BC Offset: 0x178A8BC VA: 0x178A8BC
	public static SqlMoney op_Implicit(Decimal x) { }

	// RVA: 0x178A8EC Offset: 0x178A8EC VA: 0x178A8EC
	public static SqlMoney op_Implicit(long x) { }

	// RVA: 0xF328E8 Offset: 0xF328E8 VA: 0xF328E8 Slot: 3
	public override string ToString() { }

	// RVA: 0x178A9B8 Offset: 0x178A9B8 VA: 0x178A9B8
	public static SqlMoney op_UnaryNegation(SqlMoney x) { }

	// RVA: 0x178AABC Offset: 0x178AABC VA: 0x178AABC
	public static SqlMoney op_Addition(SqlMoney x, SqlMoney y) { }

	// RVA: 0x178AC48 Offset: 0x178AC48 VA: 0x178AC48
	public static SqlMoney op_Subtraction(SqlMoney x, SqlMoney y) { }

	// RVA: 0x178ADD0 Offset: 0x178ADD0 VA: 0x178ADD0
	public static SqlMoney op_Multiply(SqlMoney x, SqlMoney y) { }

	// RVA: 0x178AEE8 Offset: 0x178AEE8 VA: 0x178AEE8
	public static SqlMoney op_Division(SqlMoney x, SqlMoney y) { }

	// RVA: 0x178B000 Offset: 0x178B000 VA: 0x178B000
	public static SqlMoney op_Implicit(SqlByte x) { }

	// RVA: 0x178B0AC Offset: 0x178B0AC VA: 0x178B0AC
	public static SqlMoney op_Implicit(SqlInt16 x) { }

	// RVA: 0x178B150 Offset: 0x178B150 VA: 0x178B150
	public static SqlMoney op_Implicit(SqlInt32 x) { }

	// RVA: 0x178B1F4 Offset: 0x178B1F4 VA: 0x178B1F4
	public static SqlMoney op_Implicit(SqlInt64 x) { }

	// RVA: 0x178B298 Offset: 0x178B298 VA: 0x178B298
	public static SqlMoney op_Explicit(SqlDecimal x) { }

	// RVA: 0x178B350 Offset: 0x178B350 VA: 0x178B350
	public static SqlBoolean op_Equality(SqlMoney x, SqlMoney y) { }

	// RVA: 0x178B40C Offset: 0x178B40C VA: 0x178B40C
	public static SqlBoolean op_LessThan(SqlMoney x, SqlMoney y) { }

	// RVA: 0x178B4C8 Offset: 0x178B4C8 VA: 0x178B4C8
	public static SqlBoolean op_GreaterThan(SqlMoney x, SqlMoney y) { }

	// RVA: 0x178B584 Offset: 0x178B584 VA: 0x178B584
	public static SqlBoolean LessThan(SqlMoney x, SqlMoney y) { }

	// RVA: 0x178B618 Offset: 0x178B618 VA: 0x178B618
	public static SqlBoolean GreaterThan(SqlMoney x, SqlMoney y) { }

	// RVA: 0xF328F0 Offset: 0xF328F0 VA: 0xF328F0
	public SqlDouble ToSqlDouble() { }

	// RVA: 0xF328F8 Offset: 0xF328F8 VA: 0xF328F8
	public SqlDecimal ToSqlDecimal() { }

	// RVA: 0xF32900 Offset: 0xF32900 VA: 0xF32900 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF32908 Offset: 0xF32908 VA: 0xF32908
	public int CompareTo(SqlMoney value) { }

	// RVA: 0xF32910 Offset: 0xF32910 VA: 0xF32910 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF32918 Offset: 0xF32918 VA: 0xF32918 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF32934 Offset: 0xF32934 VA: 0xF32934 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF3293C Offset: 0xF3293C VA: 0xF3293C Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF32944 Offset: 0xF32944 VA: 0xF32944 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x178BD64 Offset: 0x178BD64 VA: 0x178BD64
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x178BDD8 Offset: 0x178BDD8 VA: 0x178BDD8
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF9034 Offset: 0xDF9034 VA: 0xDF9034
[Serializable]
