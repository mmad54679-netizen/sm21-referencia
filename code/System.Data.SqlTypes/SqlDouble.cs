// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 329885-330003

public struct SqlDouble : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5451
{
	// Fields
	private bool m_fNotNull; // 0x0
	private double m_value; // 0x8
	public static readonly SqlDouble Null; // 0x0
	public static readonly SqlDouble Zero; // 0x10
	public static readonly SqlDouble MinValue; // 0x20
	public static readonly SqlDouble MaxValue; // 0x30

	// Properties
	public bool IsNull { get; }
	public double Value { get; }

	// Methods

	// RVA: 0xF32420 Offset: 0xF32420 VA: 0xF32420
	private void .ctor(bool fNull) { }

	// RVA: 0xF3242C Offset: 0xF3242C VA: 0xF3242C
	public void .ctor(double value) { }

	// RVA: 0xF32434 Offset: 0xF32434 VA: 0xF32434 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF32444 Offset: 0xF32444 VA: 0xF32444
	public double get_Value() { }

	// RVA: 0x17843E0 Offset: 0x17843E0 VA: 0x17843E0
	public static SqlDouble op_Implicit(double x) { }

	// RVA: 0xF3244C Offset: 0xF3244C VA: 0xF3244C Slot: 3
	public override string ToString() { }

	// RVA: 0x1784428 Offset: 0x1784428 VA: 0x1784428
	public static SqlDouble op_UnaryNegation(SqlDouble x) { }

	// RVA: 0x17844D0 Offset: 0x17844D0 VA: 0x17844D0
	public static SqlDouble op_Addition(SqlDouble x, SqlDouble y) { }

	// RVA: 0x1784614 Offset: 0x1784614 VA: 0x1784614
	public static SqlDouble op_Subtraction(SqlDouble x, SqlDouble y) { }

	// RVA: 0x1784758 Offset: 0x1784758 VA: 0x1784758
	public static SqlDouble op_Multiply(SqlDouble x, SqlDouble y) { }

	// RVA: 0x178489C Offset: 0x178489C VA: 0x178489C
	public static SqlDouble op_Division(SqlDouble x, SqlDouble y) { }

	// RVA: 0x1784A1C Offset: 0x1784A1C VA: 0x1784A1C
	public static SqlDouble op_Implicit(SqlByte x) { }

	// RVA: 0x1784ACC Offset: 0x1784ACC VA: 0x1784ACC
	public static SqlDouble op_Implicit(SqlInt16 x) { }

	// RVA: 0x1784BFC Offset: 0x1784BFC VA: 0x1784BFC
	public static SqlDouble op_Implicit(SqlInt32 x) { }

	// RVA: 0x1784D28 Offset: 0x1784D28 VA: 0x1784D28
	public static SqlDouble op_Implicit(SqlInt64 x) { }

	// RVA: 0x1784E54 Offset: 0x1784E54 VA: 0x1784E54
	public static SqlDouble op_Implicit(SqlSingle x) { }

	// RVA: 0x1784F80 Offset: 0x1784F80 VA: 0x1784F80
	public static SqlDouble op_Implicit(SqlMoney x) { }

	// RVA: 0x17850AC Offset: 0x17850AC VA: 0x17850AC
	public static SqlDouble op_Implicit(SqlDecimal x) { }

	// RVA: 0x1785154 Offset: 0x1785154 VA: 0x1785154
	public static SqlBoolean op_Equality(SqlDouble x, SqlDouble y) { }

	// RVA: 0x1785218 Offset: 0x1785218 VA: 0x1785218
	public static SqlBoolean op_LessThan(SqlDouble x, SqlDouble y) { }

	// RVA: 0x17852DC Offset: 0x17852DC VA: 0x17852DC
	public static SqlBoolean op_GreaterThan(SqlDouble x, SqlDouble y) { }

	// RVA: 0x17853A0 Offset: 0x17853A0 VA: 0x17853A0
	public static SqlBoolean LessThan(SqlDouble x, SqlDouble y) { }

	// RVA: 0x1785434 Offset: 0x1785434 VA: 0x1785434
	public static SqlBoolean GreaterThan(SqlDouble x, SqlDouble y) { }

	// RVA: 0xF32454 Offset: 0xF32454 VA: 0xF32454
	public SqlSingle ToSqlSingle() { }

	// RVA: 0xF3245C Offset: 0xF3245C VA: 0xF3245C Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF32464 Offset: 0xF32464 VA: 0xF32464
	public int CompareTo(SqlDouble value) { }

	// RVA: 0xF3246C Offset: 0xF3246C VA: 0xF3246C Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF32474 Offset: 0xF32474 VA: 0xF32474 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF3247C Offset: 0xF3247C VA: 0xF3247C Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF32484 Offset: 0xF32484 VA: 0xF32484 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF3248C Offset: 0xF3248C VA: 0xF3248C Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1785B94 Offset: 0x1785B94 VA: 0x1785B94
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1785C08 Offset: 0x1785C08 VA: 0x1785C08
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8F1C Offset: 0xDF8F1C VA: 0xDF8F1C
[Serializable]
