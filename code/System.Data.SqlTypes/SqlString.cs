// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 330708-330818

public struct SqlString : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5459
{
	// Fields
	private string m_value; // 0x0
	private CompareInfo m_cmpInfo; // 0x8
	private int m_lcid; // 0x10
	private SqlCompareOptions m_flag; // 0x14
	private bool m_fNotNull; // 0x18
	public static readonly SqlString Null; // 0x0
	internal static readonly UnicodeEncoding s_unicodeEncoding; // 0x20
	public static readonly int IgnoreCase; // 0x28
	public static readonly int IgnoreWidth; // 0x2C
	public static readonly int IgnoreNonSpace; // 0x30
	public static readonly int IgnoreKanaType; // 0x34
	public static readonly int BinarySort; // 0x38
	public static readonly int BinarySort2; // 0x3C
	private static readonly SqlCompareOptions s_iDefaultFlag; // 0x40
	private static readonly CompareOptions s_iValidCompareOptionMask; // 0x44
	internal static readonly SqlCompareOptions s_iValidSqlCompareOptionMask; // 0x48
	internal static readonly int s_lcidUSEnglish; // 0x4C
	private static readonly int s_lcidBinary; // 0x50

	// Properties
	public bool IsNull { get; }
	public string Value { get; }

	// Methods

	// RVA: 0xF32A3C Offset: 0xF32A3C VA: 0xF32A3C
	private void .ctor(bool fNull) { }

	// RVA: 0xF32A4C Offset: 0xF32A4C VA: 0xF32A4C
	public void .ctor(string data, int lcid, SqlCompareOptions compareOptions) { }

	// RVA: 0xF32A54 Offset: 0xF32A54 VA: 0xF32A54
	public void .ctor(string data) { }

	// RVA: 0xF32A5C Offset: 0xF32A5C VA: 0xF32A5C
	private void .ctor(int lcid, SqlCompareOptions compareOptions, string data, CompareInfo cmpInfo) { }

	// RVA: 0xF32A64 Offset: 0xF32A64 VA: 0xF32A64 Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF32A74 Offset: 0xF32A74 VA: 0xF32A74
	public string get_Value() { }

	// RVA: 0xF32A7C Offset: 0xF32A7C VA: 0xF32A7C
	private void SetCompareInfo() { }

	// RVA: 0x178D7CC Offset: 0x178D7CC VA: 0x178D7CC
	public static SqlString op_Implicit(string x) { }

	// RVA: 0xF32A84 Offset: 0xF32A84 VA: 0xF32A84 Slot: 3
	public override string ToString() { }

	// RVA: 0x178D7F8 Offset: 0x178D7F8 VA: 0x178D7F8
	public static SqlString op_Addition(SqlString x, SqlString y) { }

	// RVA: 0x178D96C Offset: 0x178D96C VA: 0x178D96C
	private static int StringCompare(SqlString x, SqlString y) { }

	// RVA: 0x178DFCC Offset: 0x178DFCC VA: 0x178DFCC
	private static SqlBoolean Compare(SqlString x, SqlString y, EComparison ecExpectedResult) { }

	// RVA: 0x178E11C Offset: 0x178E11C VA: 0x178E11C
	public static SqlBoolean op_Equality(SqlString x, SqlString y) { }

	// RVA: 0x178D494 Offset: 0x178D494 VA: 0x178D494
	private static void ValidateSqlCompareOptions(SqlCompareOptions compareOptions) { }

	// RVA: 0x178DF10 Offset: 0x178DF10 VA: 0x178DF10
	public static CompareOptions CompareOptionsFromSqlCompareOptions(SqlCompareOptions compareOptions) { }

	// RVA: 0xF32A9C Offset: 0xF32A9C VA: 0xF32A9C
	private bool FBinarySort() { }

	// RVA: 0x178DBBC Offset: 0x178DBBC VA: 0x178DBBC
	private static int CompareBinary(SqlString x, SqlString y) { }

	// RVA: 0x178DD94 Offset: 0x178DD94 VA: 0x178DD94
	private static int CompareBinary2(SqlString x, SqlString y) { }

	// RVA: 0xF32ABC Offset: 0xF32ABC VA: 0xF32ABC Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF32AC4 Offset: 0xF32AC4 VA: 0xF32AC4
	public int CompareTo(SqlString value) { }

	// RVA: 0xF32AF0 Offset: 0xF32AF0 VA: 0xF32AF0 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF32AF8 Offset: 0xF32AF8 VA: 0xF32AF8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF32B00 Offset: 0xF32B00 VA: 0xF32B00 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF32B08 Offset: 0xF32B08 VA: 0xF32B08 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF32B10 Offset: 0xF32B10 VA: 0xF32B10 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x178EA74 Offset: 0x178EA74 VA: 0x178EA74
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x178EAE8 Offset: 0x178EAE8 VA: 0x178EAE8
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
