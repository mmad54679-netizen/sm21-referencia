// namespace: System.Data.SqlTypes
// kind: struct
// source: dump.cs lines 329592-329884

public struct SqlDecimal : INullable, IComparable, IXmlSerializable // TypeDefIndex: 5450
{
	// Fields
	internal byte _bStatus; // 0x0
	internal byte _bLen; // 0x1
	internal byte _bPrec; // 0x2
	internal byte _bScale; // 0x3
	internal uint _data1; // 0x4
	internal uint _data2; // 0x8
	internal uint _data3; // 0xC
	internal uint _data4; // 0x10
	private static readonly byte s_NUMERIC_MAX_PRECISION; // 0x0
	public static readonly byte MaxPrecision; // 0x1
	public static readonly byte MaxScale; // 0x2
	private static readonly byte s_bNullMask; // 0x3
	private static readonly byte s_bIsNull; // 0x4
	private static readonly byte s_bNotNull; // 0x5
	private static readonly byte s_bReverseNullMask; // 0x6
	private static readonly byte s_bSignMask; // 0x7
	private static readonly byte s_bPositive; // 0x8
	private static readonly byte s_bNegative; // 0x9
	private static readonly byte s_bReverseSignMask; // 0xA
	private static readonly uint s_uiZero; // 0xC
	private static readonly int s_cNumeMax; // 0x10
	private static readonly long s_lInt32Base; // 0x18
	private static readonly ulong s_ulInt32Base; // 0x20
	private static readonly ulong s_ulInt32BaseForMod; // 0x28
	internal static readonly ulong s_llMax; // 0x30
	private static readonly uint s_ulBase10; // 0x38
	private static readonly double s_DUINT_BASE; // 0x40
	private static readonly double s_DUINT_BASE2; // 0x48
	private static readonly double s_DUINT_BASE3; // 0x50
	private static readonly double s_DMAX_NUME; // 0x58
	private static readonly uint s_DBL_DIG; // 0x60
	private static readonly byte s_cNumeDivScaleMin; // 0x64
	private static readonly uint[] s_rgulShiftBase; // 0x68
	private static readonly uint[] s_decimalHelpersLo; // 0x70
	private static readonly uint[] s_decimalHelpersMid; // 0x78
	private static readonly uint[] s_decimalHelpersHi; // 0x80
	private static readonly uint[] s_decimalHelpersHiHi; // 0x88
	private static readonly byte[] s_rgCLenFromPrec; // 0x90
	private static readonly uint s_ulT1; // 0x98
	private static readonly uint s_ulT2; // 0x9C
	private static readonly uint s_ulT3; // 0xA0
	private static readonly uint s_ulT4; // 0xA4
	private static readonly uint s_ulT5; // 0xA8
	private static readonly uint s_ulT6; // 0xAC
	private static readonly uint s_ulT7; // 0xB0
	private static readonly uint s_ulT8; // 0xB4
	private static readonly uint s_ulT9; // 0xB8
	private static readonly ulong s_dwlT10; // 0xC0
	private static readonly ulong s_dwlT11; // 0xC8
	private static readonly ulong s_dwlT12; // 0xD0
	private static readonly ulong s_dwlT13; // 0xD8
	private static readonly ulong s_dwlT14; // 0xE0
	private static readonly ulong s_dwlT15; // 0xE8
	private static readonly ulong s_dwlT16; // 0xF0
	private static readonly ulong s_dwlT17; // 0xF8
	private static readonly ulong s_dwlT18; // 0x100
	private static readonly ulong s_dwlT19; // 0x108
	public static readonly SqlDecimal Null; // 0x110
	public static readonly SqlDecimal MinValue; // 0x124
	public static readonly SqlDecimal MaxValue; // 0x138

	// Properties
	public bool IsNull { get; }
	public Decimal Value { get; }
	public bool IsPositive { get; }
	public byte Scale { get; }
	public int[] Data { get; }

	// Methods

	// RVA: 0xF4082C Offset: 0xF4082C VA: 0xF4082C
	private byte CalculatePrecision() { }

	// RVA: 0xF40834 Offset: 0xF40834 VA: 0xF40834
	private bool VerifyPrecision(byte precision) { }

	// RVA: 0xF4083C Offset: 0xF4083C VA: 0xF4083C
	private void .ctor(bool fNull) { }

	// RVA: 0xF40848 Offset: 0xF40848 VA: 0xF40848
	public void .ctor(Decimal value) { }

	// RVA: 0xF40850 Offset: 0xF40850 VA: 0xF40850
	public void .ctor(int value) { }

	// RVA: 0xF40858 Offset: 0xF40858 VA: 0xF40858
	public void .ctor(long value) { }

	// RVA: 0xF40860 Offset: 0xF40860 VA: 0xF40860
	private void .ctor(uint[] rglData, byte bLen, byte bPrec, byte bScale, bool fPositive) { }

	// RVA: 0xF4086C Offset: 0xF4086C VA: 0xF4086C Slot: 4
	public bool get_IsNull() { }

	// RVA: 0xF40874 Offset: 0xF40874 VA: 0xF40874
	public Decimal get_Value() { }

	// RVA: 0xF4087C Offset: 0xF4087C VA: 0xF4087C
	public bool get_IsPositive() { }

	// RVA: 0xF40884 Offset: 0xF40884 VA: 0xF40884
	private void SetPositive() { }

	// RVA: 0xF4088C Offset: 0xF4088C VA: 0xF4088C
	private void SetSignBit(bool fPositive) { }

	// RVA: 0xF40898 Offset: 0xF40898 VA: 0xF40898
	public byte get_Scale() { }

	// RVA: 0xF408A0 Offset: 0xF408A0 VA: 0xF408A0
	public int[] get_Data() { }

	// RVA: 0xF408A8 Offset: 0xF408A8 VA: 0xF408A8 Slot: 3
	public override string ToString() { }

	// RVA: 0x1B7BD08 Offset: 0x1B7BD08 VA: 0x1B7BD08
	public static SqlDecimal Parse(string s) { }

	// RVA: 0xF408B0 Offset: 0xF408B0 VA: 0xF408B0
	public double ToDouble() { }

	// RVA: 0xF408B8 Offset: 0xF408B8 VA: 0xF408B8
	private Decimal ToDecimal() { }

	// RVA: 0x1B7C6F8 Offset: 0x1B7C6F8 VA: 0x1B7C6F8
	public static SqlDecimal op_Implicit(Decimal x) { }

	// RVA: 0x1B7C710 Offset: 0x1B7C710 VA: 0x1B7C710
	public static SqlDecimal op_Implicit(long x) { }

	// RVA: 0x1B7C75C Offset: 0x1B7C75C VA: 0x1B7C75C
	public static SqlDecimal op_UnaryNegation(SqlDecimal x) { }

	// RVA: 0x1B7C854 Offset: 0x1B7C854 VA: 0x1B7C854
	public static SqlDecimal op_Addition(SqlDecimal x, SqlDecimal y) { }

	// RVA: 0x1B7D34C Offset: 0x1B7D34C VA: 0x1B7D34C
	public static SqlDecimal op_Subtraction(SqlDecimal x, SqlDecimal y) { }

	// RVA: 0x1B7D420 Offset: 0x1B7D420 VA: 0x1B7D420
	public static SqlDecimal op_Multiply(SqlDecimal x, SqlDecimal y) { }

	// RVA: 0x1B7DD90 Offset: 0x1B7DD90 VA: 0x1B7DD90
	public static SqlDecimal op_Division(SqlDecimal x, SqlDecimal y) { }

	// RVA: 0x1B7EB38 Offset: 0x1B7EB38 VA: 0x1B7EB38
	public static SqlDecimal op_Implicit(SqlByte x) { }

	// RVA: 0x1B7EBF0 Offset: 0x1B7EBF0 VA: 0x1B7EBF0
	public static SqlDecimal op_Implicit(SqlInt16 x) { }

	// RVA: 0x1B7ECA8 Offset: 0x1B7ECA8 VA: 0x1B7ECA8
	public static SqlDecimal op_Implicit(SqlInt32 x) { }

	// RVA: 0x1B7ED60 Offset: 0x1B7ED60 VA: 0x1B7ED60
	public static SqlDecimal op_Implicit(SqlInt64 x) { }

	// RVA: 0x1B7EE18 Offset: 0x1B7EE18 VA: 0x1B7EE18
	public static SqlDecimal op_Implicit(SqlMoney x) { }

	// RVA: 0x1B7EAB0 Offset: 0x1B7EAB0 VA: 0x1B7EAB0
	private static void ZeroToMaxLen(uint[] rgulData, int cUI4sCur) { }

	// RVA: 0xF408C0 Offset: 0xF408C0 VA: 0xF408C0
	private bool FZero() { }

	// RVA: 0xF408E0 Offset: 0xF408E0 VA: 0xF408E0
	private bool FGt10_38() { }

	// RVA: 0xF40954 Offset: 0xF40954 VA: 0xF40954
	private bool FGt10_38(uint[] rglData) { }

	// RVA: 0x1B7AB30 Offset: 0x1B7AB30 VA: 0x1B7AB30
	private static byte BGetPrecUI4(uint value) { }

	// RVA: 0x1B7ADF4 Offset: 0x1B7ADF4 VA: 0x1B7ADF4
	private static byte BGetPrecUI8(ulong dwlVal) { }

	// RVA: 0xF40958 Offset: 0xF40958 VA: 0xF40958
	private void AddULong(uint ulAdd) { }

	// RVA: 0xF40960 Offset: 0xF40960 VA: 0xF40960
	private void MultByULong(uint uiMultiplier) { }

	// RVA: 0xF40968 Offset: 0xF40968 VA: 0xF40968
	private uint DivByULong(uint iDivisor) { }

	// RVA: 0xF40970 Offset: 0xF40970 VA: 0xF40970
	internal void AdjustScale(int digits, bool fRound) { }

	// RVA: 0xF4097C Offset: 0xF4097C VA: 0xF4097C
	private int LAbsCmp(SqlDecimal snumOp) { }

	// RVA: 0x1B7F178 Offset: 0x1B7F178 VA: 0x1B7F178
	private static void MpMove(uint[] rgulS, int ciulS, uint[] rgulD, out int ciulD) { }

	// RVA: 0x1B7F1E8 Offset: 0x1B7F1E8 VA: 0x1B7F1E8
	private static void MpSet(uint[] rgulD, out int ciulD, uint iulN) { }

	// RVA: 0x1B7F220 Offset: 0x1B7F220 VA: 0x1B7F220
	private static void MpNormalize(uint[] rgulU, ref int ciulU) { }

	// RVA: 0x1B7F278 Offset: 0x1B7F278 VA: 0x1B7F278
	private static void MpMul1(uint[] piulD, ref int ciulD, uint iulX) { }

	// RVA: 0x1B7BC00 Offset: 0x1B7BC00 VA: 0x1B7BC00
	private static void MpDiv1(uint[] rgulU, ref int ciulU, uint iulD, out uint iulR) { }

	// RVA: 0x1B7F390 Offset: 0x1B7F390 VA: 0x1B7F390
	internal static ulong DWL(uint lo, uint hi) { }

	// RVA: 0x1B7F384 Offset: 0x1B7F384 VA: 0x1B7F384
	private static uint HI(ulong x) { }

	// RVA: 0x1B7F38C Offset: 0x1B7F38C VA: 0x1B7F38C
	private static uint LO(ulong x) { }

	// RVA: 0x1B7E1B4 Offset: 0x1B7E1B4 VA: 0x1B7E1B4
	private static void MpDiv(uint[] rgulU, int ciulU, uint[] rgulD, int ciulD, uint[] rgulQ, out int ciulQ, uint[] rgulR, out int ciulR) { }

	// RVA: 0xF409B0 Offset: 0xF409B0 VA: 0xF409B0
	private EComparison CompareNm(SqlDecimal snumOp) { }

	// RVA: 0x1B7B2E4 Offset: 0x1B7B2E4 VA: 0x1B7B2E4
	private static void CheckValidPrecScale(byte bPrec, byte bScale) { }

	// RVA: 0x1B7F5B4 Offset: 0x1B7F5B4 VA: 0x1B7F5B4
	public static SqlBoolean op_Equality(SqlDecimal x, SqlDecimal y) { }

	// RVA: 0x1B7F67C Offset: 0x1B7F67C VA: 0x1B7F67C
	public static SqlBoolean op_LessThan(SqlDecimal x, SqlDecimal y) { }

	// RVA: 0x1B7F744 Offset: 0x1B7F744 VA: 0x1B7F744
	public static SqlBoolean op_GreaterThan(SqlDecimal x, SqlDecimal y) { }

	// RVA: 0x1B7F80C Offset: 0x1B7F80C VA: 0x1B7F80C
	public static SqlBoolean LessThan(SqlDecimal x, SqlDecimal y) { }

	// RVA: 0x1B7F8D0 Offset: 0x1B7F8D0 VA: 0x1B7F8D0
	public static SqlBoolean GreaterThan(SqlDecimal x, SqlDecimal y) { }

	// RVA: 0xF409E4 Offset: 0xF409E4 VA: 0xF409E4
	public SqlDouble ToSqlDouble() { }

	// RVA: 0xF409EC Offset: 0xF409EC VA: 0xF409EC
	public SqlInt64 ToSqlInt64() { }

	// RVA: 0xF409F4 Offset: 0xF409F4 VA: 0xF409F4
	public SqlMoney ToSqlMoney() { }

	// RVA: 0x1B7BD00 Offset: 0x1B7BD00 VA: 0x1B7BD00
	private static char ChFromDigit(uint uiDigit) { }

	// RVA: 0xF409FC Offset: 0xF409FC VA: 0xF409FC
	private void StoreFromWorkingArray(uint[] rguiData) { }

	// RVA: 0xF40A04 Offset: 0xF40A04 VA: 0xF40A04
	private void SetToZero() { }

	// RVA: 0xF40A0C Offset: 0xF40A0C VA: 0xF40A0C Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF40A14 Offset: 0xF40A14 VA: 0xF40A14
	public int CompareTo(SqlDecimal value) { }

	// RVA: 0xF40A48 Offset: 0xF40A48 VA: 0xF40A48 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF40A50 Offset: 0xF40A50 VA: 0xF40A50 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF40A58 Offset: 0xF40A58 VA: 0xF40A58 Slot: 6
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0xF40A60 Offset: 0xF40A60 VA: 0xF40A60 Slot: 7
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0xF40A68 Offset: 0xF40A68 VA: 0xF40A68 Slot: 8
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x1B802DC Offset: 0x1B802DC VA: 0x1B802DC
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	// RVA: 0x1B80350 Offset: 0x1B80350 VA: 0x1B80350
	private static void .cctor() { }
}

// Namespace: System.Data.SqlTypes
[XmlSchemaProviderAttribute] // RVA: 0xDF8EE4 Offset: 0xDF8EE4 VA: 0xDF8EE4
[Serializable]
