// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 329206-329305

public struct SqlByte : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5445
{
	// Fields
	private bool m_fNotNull; // 0x0
	private byte m_value; // 0x1
	private static readonly int s_iBitNotByteMax; // 0x0
	public static readonly SqlByte Null; // 0x4
	public static readonly SqlByte Zero; // 0x6
	public static readonly SqlByte MinValue; // 0x8
	public static readonly SqlByte MaxValue; // 0xA

	// Properties
	public bool IsNull { get; }
	public byte Value { get; }

	// Methods

	// RVA: 0xF406DC Offset: 0xF406DC VA: 0xF406DC
	private void .ctor(bool fNull) { }

	// RVA: 0xF406E4 Offset: 0xF406E4 VA: 0xF406E4
	public void .ctor(byte value) { }

	// RVA: 0xF406F4 Offset: 0xF406F4 VA: 0xF406F4 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF40704 Offset: 0xF40704 VA: 0xF40704
	public byte get_Value() { }

	// RVA: 0x1B76984 Offset: 0x1B76984 VA: 0x1B76984
	public static SqlByte op_Implicit(byte x) { }

	// RVA: 0xF4070C Offset: 0xF4070C VA: 0xF4070C Slot: 3
	public override string ToString() { }

	// RVA: 0x1B769F4 Offset: 0x1B769F4 VA: 0x1B769F4
	public static SqlByte op_Addition(SqlByte x, SqlByte y) { }

	// RVA: 0x1B76B14 Offset: 0x1B76B14 VA: 0x1B76B14
	public static SqlByte op_Subtraction(SqlByte x, SqlByte y) { }

	// RVA: 0x1B76C34 Offset: 0x1B76C34 VA: 0x1B76C34
	public static SqlByte op_Multiply(SqlByte x, SqlByte y) { }

	// RVA: 0x1B76D54 Offset: 0x1B76D54 VA: 0x1B76D54
	public static SqlByte op_Division(SqlByte x, SqlByte y) { }

	// RVA: 0x1B76E40 Offset: 0x1B76E40 VA: 0x1B76E40
	public static SqlByte op_Explicit(SqlInt64 x) { }

	// RVA: 0x1B76F5C Offset: 0x1B76F5C VA: 0x1B76F5C
	public static SqlBoolean op_Equality(SqlByte x, SqlByte y) { }

	// RVA: 0x1B77000 Offset: 0x1B77000 VA: 0x1B77000
	public static SqlBoolean op_LessThan(SqlByte x, SqlByte y) { }

	// RVA: 0x1B770A4 Offset: 0x1B770A4 VA: 0x1B770A4
	public static SqlBoolean op_GreaterThan(SqlByte x, SqlByte y) { }

	// RVA: 0x1B77148 Offset: 0x1B77148 VA: 0x1B77148
	public static SqlBoolean LessThan(SqlByte x, SqlByte y) { }

	// RVA: 0x1B771C4 Offset: 0x1B771C4 VA: 0x1B771C4
	public static SqlBoolean GreaterThan(SqlByte x, SqlByte y) { }

	// RVA: 0xF40714 Offset: 0xF40714 VA: 0xF40714
	public SqlDouble ToSqlDouble() { }

	// RVA: 0xF4071C Offset: 0xF4071C VA: 0xF4071C
	public SqlInt64 ToSqlInt64() { }

	// RVA: 0xF40724 Offset: 0xF40724 VA: 0xF40724 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF4072C Offset: 0xF4072C VA: 0xF4072C
	public int CompareTo(SqlByte value) { }

	// RVA: 0xF40738 Offset: 0xF40738 VA: 0xF40738 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF40740 Offset: 0xF40740 VA: 0xF40740 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF40748 Offset: 0xF40748 VA: 0xF40748 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF40750 Offset: 0xF40750 VA: 0xF40750 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF40758 Offset: 0xF40758 VA: 0xF40758 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1B77890 Offset: 0x1B77890 VA: 0x1B77890
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1B77904 Offset: 0x1B77904 VA: 0x1B77904
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
