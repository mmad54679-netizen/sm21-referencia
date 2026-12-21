// namespace: System
// kind: struct
// source: dump.cs lines 46812-47182

public struct Decimal : IFormattable, IComparable, IConvertible, IDeserializationCallback, IComparable<Decimal>, IEquatable<Decimal> // TypeDefIndex: 202
{
	// Fields
	private const int SignMask = -2147483648;
	private const byte DECIMAL_NEG = 128;
	private const byte DECIMAL_ADD = 0;
	private const int ScaleMask = 16711680;
	private const int ScaleShift = 16;
	private const int MaxInt32Scale = 9;
	private static uint[] Powers10; // 0x0
	[DecimalConstantAttribute] // RVA: 0xD95C18 Offset: 0xD95C18 VA: 0xD95C18
	public static readonly Decimal Zero; // 0x8
	[DecimalConstantAttribute] // RVA: 0xD95C3C Offset: 0xD95C3C VA: 0xD95C3C
	public static readonly Decimal One; // 0x18
	[DecimalConstantAttribute] // RVA: 0xD95C60 Offset: 0xD95C60 VA: 0xD95C60
	public static readonly Decimal MinusOne; // 0x28
	[DecimalConstantAttribute] // RVA: 0xD95C84 Offset: 0xD95C84 VA: 0xD95C84
	public static readonly Decimal MaxValue; // 0x38
	[DecimalConstantAttribute] // RVA: 0xD95CA8 Offset: 0xD95CA8 VA: 0xD95CA8
	public static readonly Decimal MinValue; // 0x48
	[DecimalConstantAttribute] // RVA: 0xD95CCC Offset: 0xD95CCC VA: 0xD95CCC
	private static readonly Decimal NearNegativeZero; // 0x58
	[DecimalConstantAttribute] // RVA: 0xD95CF0 Offset: 0xD95CF0 VA: 0xD95CF0
	private static readonly Decimal NearPositiveZero; // 0x68
	private int flags; // 0x0
	private int hi; // 0x4
	private int lo; // 0x8
	private int mid; // 0xC

	// Methods

	// RVA: 0xF52640 Offset: 0xF52640 VA: 0xF52640
	public void .ctor(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97B00 Offset: 0xD97B00 VA: 0xD97B00
	// RVA: 0xF52664 Offset: 0xF52664 VA: 0xF52664
	public void .ctor(uint value) { }

	// RVA: 0xF52670 Offset: 0xF52670 VA: 0xF52670
	public void .ctor(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD97B14 Offset: 0xD97B14 VA: 0xD97B14
	// RVA: 0xF52698 Offset: 0xF52698 VA: 0xF52698
	public void .ctor(ulong value) { }

	// RVA: 0xF526A8 Offset: 0xF526A8 VA: 0xF526A8
	public void .ctor(float value) { }

	// RVA: 0xF526B0 Offset: 0xF526B0 VA: 0xF526B0
	public void .ctor(double value) { }

	// RVA: 0xF526B8 Offset: 0xF526B8 VA: 0xF526B8
	public void .ctor(int[] bits) { }

	// RVA: 0xF526C0 Offset: 0xF526C0 VA: 0xF526C0
	private void SetBits(int[] bits) { }

	// RVA: 0xF526C8 Offset: 0xF526C8 VA: 0xF526C8
	public void .ctor(int lo, int mid, int hi, bool isNegative, byte scale) { }

	[OnSerializingAttribute] // RVA: 0xD97B28 Offset: 0xD97B28 VA: 0xD97B28
	// RVA: 0xF526D4 Offset: 0xF526D4 VA: 0xF526D4
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0xF526DC Offset: 0xF526DC VA: 0xF526DC Slot: 23
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0xF526E4 Offset: 0xF526E4 VA: 0xF526E4
	private void .ctor(int lo, int mid, int hi, int flags) { }

	// RVA: 0x22008A4 Offset: 0x22008A4 VA: 0x22008A4
	internal static Decimal Abs(Decimal d) { }

	// RVA: 0x22008D8 Offset: 0x22008D8 VA: 0x22008D8
	public static Decimal Add(Decimal d1, Decimal d2) { }

	// RVA: 0x2200958 Offset: 0x2200958 VA: 0x2200958
	private static void FCallAddSub(ref Decimal d1, ref Decimal d2, byte bSign) { }

	// RVA: 0x220095C Offset: 0x220095C VA: 0x220095C
	public static Decimal Ceiling(Decimal d) { }

	[ReliabilityContractAttribute] // RVA: 0xD97B38 Offset: 0xD97B38 VA: 0xD97B38
	// RVA: 0x2200AC0 Offset: 0x2200AC0 VA: 0x2200AC0
	public static int Compare(Decimal d1, Decimal d2) { }

	[ReliabilityContractAttribute] // RVA: 0xD97B50 Offset: 0xD97B50 VA: 0xD97B50
	// RVA: 0x2200B38 Offset: 0x2200B38 VA: 0x2200B38
	private static int FCallCompare(ref Decimal d1, ref Decimal d2) { }

	// RVA: 0xF526EC Offset: 0xF526EC VA: 0xF526EC Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF526F4 Offset: 0xF526F4 VA: 0xF526F4 Slot: 24
	public int CompareTo(Decimal value) { }

	// RVA: 0x2200CB4 Offset: 0x2200CB4 VA: 0x2200CB4
	public static Decimal Divide(Decimal d1, Decimal d2) { }

	// RVA: 0x2200D30 Offset: 0x2200D30 VA: 0x2200D30
	private static void FCallDivide(ref Decimal d1, ref Decimal d2) { }

	// RVA: 0xF526FC Offset: 0xF526FC VA: 0xF526FC Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF52704 Offset: 0xF52704 VA: 0xF52704 Slot: 25
	public bool Equals(Decimal value) { }

	// RVA: 0xF5270C Offset: 0xF5270C VA: 0xF5270C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2200A4C Offset: 0x2200A4C VA: 0x2200A4C
	public static Decimal Floor(Decimal d) { }

	// RVA: 0x2200E70 Offset: 0x2200E70 VA: 0x2200E70
	private static void FCallFloor(ref Decimal d) { }

	// RVA: 0xF52714 Offset: 0xF52714 VA: 0xF52714 Slot: 3
	public override string ToString() { }

	// RVA: 0xF5274C Offset: 0xF5274C VA: 0xF5274C Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF52788 Offset: 0xF52788 VA: 0xF52788 Slot: 4
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x2200F30 Offset: 0x2200F30 VA: 0x2200F30
	public static Decimal Parse(string s) { }

	// RVA: 0x2200F64 Offset: 0x2200F64 VA: 0x2200F64
	public static Decimal Parse(string s, IFormatProvider provider) { }

	// RVA: 0x2200F9C Offset: 0x2200F9C VA: 0x2200F9C
	public static Decimal Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x2200FF0 Offset: 0x2200FF0 VA: 0x2200FF0
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out Decimal result) { }

	// RVA: 0x22005E0 Offset: 0x22005E0 VA: 0x22005E0
	public static int[] GetBits(Decimal d) { }

	// RVA: 0x220104C Offset: 0x220104C VA: 0x220104C
	internal static void GetBytes(Decimal d, byte[] buffer) { }

	// RVA: 0x2201168 Offset: 0x2201168 VA: 0x2201168
	internal static Decimal ToDecimal(byte[] buffer) { }

	// RVA: 0x2201294 Offset: 0x2201294 VA: 0x2201294
	private static void InternalAddUInt32RawUnchecked(ref Decimal value, uint i) { }

	// RVA: 0x22012D8 Offset: 0x22012D8 VA: 0x22012D8
	private static uint InternalDivRemUInt32(ref Decimal value, uint divisor) { }

	// RVA: 0x2201344 Offset: 0x2201344 VA: 0x2201344
	private static void InternalRoundFromZero(ref Decimal d, int decimalCount) { }

	[ReliabilityContractAttribute] // RVA: 0xD97B68 Offset: 0xD97B68 VA: 0xD97B68
	// RVA: 0x2201494 Offset: 0x2201494 VA: 0x2201494
	internal static Decimal Max(Decimal d1, Decimal d2) { }

	[ReliabilityContractAttribute] // RVA: 0xD97B80 Offset: 0xD97B80 VA: 0xD97B80
	// RVA: 0x2201530 Offset: 0x2201530 VA: 0x2201530
	internal static Decimal Min(Decimal d1, Decimal d2) { }

	// RVA: 0x22015CC Offset: 0x22015CC VA: 0x22015CC
	public static Decimal Multiply(Decimal d1, Decimal d2) { }

	// RVA: 0x2201648 Offset: 0x2201648 VA: 0x2201648
	private static void FCallMultiply(ref Decimal d1, ref Decimal d2) { }

	// RVA: 0x220164C Offset: 0x220164C VA: 0x220164C
	public static Decimal Negate(Decimal d) { }

	// RVA: 0x2201680 Offset: 0x2201680 VA: 0x2201680
	public static Decimal Round(Decimal d, int decimals) { }

	// RVA: 0x2201700 Offset: 0x2201700 VA: 0x2201700
	public static Decimal Round(Decimal d, int decimals, MidpointRounding mode) { }

	// RVA: 0x22016FC Offset: 0x22016FC VA: 0x22016FC
	private static void FCallRound(ref Decimal d, int decimals) { }

	// RVA: 0x22018EC Offset: 0x22018EC VA: 0x22018EC
	public static byte ToByte(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xD97B98 Offset: 0xD97B98 VA: 0xD97B98
	// RVA: 0x2201B70 Offset: 0x2201B70 VA: 0x2201B70
	public static sbyte ToSByte(Decimal value) { }

	// RVA: 0x2201E04 Offset: 0x2201E04 VA: 0x2201E04
	public static short ToInt16(Decimal value) { }

	// RVA: 0x2201F94 Offset: 0x2201F94 VA: 0x2201F94
	public static double ToDouble(Decimal d) { }

	// RVA: 0x2201F98 Offset: 0x2201F98 VA: 0x2201F98
	internal static int FCallToInt32(Decimal d) { }

	// RVA: 0x2201D00 Offset: 0x2201D00 VA: 0x2201D00
	public static int ToInt32(Decimal d) { }

	// RVA: 0x2201FA0 Offset: 0x2201FA0 VA: 0x2201FA0
	public static long ToInt64(Decimal d) { }

	[CLSCompliantAttribute] // RVA: 0xD97BAC Offset: 0xD97BAC VA: 0xD97BAC
	// RVA: 0x220209C Offset: 0x220209C VA: 0x220209C
	public static ushort ToUInt16(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xD97BC0 Offset: 0xD97BC0 VA: 0xD97BC0
	// RVA: 0x2201A78 Offset: 0x2201A78 VA: 0x2201A78
	public static uint ToUInt32(Decimal d) { }

	[CLSCompliantAttribute] // RVA: 0xD97BD4 Offset: 0xD97BD4 VA: 0xD97BD4
	// RVA: 0x2202228 Offset: 0x2202228 VA: 0x2202228
	public static ulong ToUInt64(Decimal d) { }

	// RVA: 0x2202318 Offset: 0x2202318 VA: 0x2202318
	public static float ToSingle(Decimal d) { }

	// RVA: 0x220231C Offset: 0x220231C VA: 0x220231C
	public static Decimal Truncate(Decimal d) { }

	// RVA: 0x2201F9C Offset: 0x2201F9C VA: 0x2201F9C
	private static void FCallTruncate(ref Decimal d) { }

	// RVA: 0x2202390 Offset: 0x2202390 VA: 0x2202390
	public static Decimal op_Implicit(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xD97BE8 Offset: 0xD97BE8 VA: 0xD97BE8
	// RVA: 0x220239C Offset: 0x220239C VA: 0x220239C
	public static Decimal op_Implicit(sbyte value) { }

	// RVA: 0x22023B4 Offset: 0x22023B4 VA: 0x22023B4
	public static Decimal op_Implicit(short value) { }

	[CLSCompliantAttribute] // RVA: 0xD97BFC Offset: 0xD97BFC VA: 0xD97BFC
	// RVA: 0x22023CC Offset: 0x22023CC VA: 0x22023CC
	public static Decimal op_Implicit(ushort value) { }

	// RVA: 0x22023D8 Offset: 0x22023D8 VA: 0x22023D8
	public static Decimal op_Implicit(char value) { }

	// RVA: 0x22023E4 Offset: 0x22023E4 VA: 0x22023E4
	public static Decimal op_Implicit(int value) { }

	[CLSCompliantAttribute] // RVA: 0xD97C10 Offset: 0xD97C10 VA: 0xD97C10
	// RVA: 0x22023F4 Offset: 0x22023F4 VA: 0x22023F4
	public static Decimal op_Implicit(uint value) { }

	// RVA: 0x2202400 Offset: 0x2202400 VA: 0x2202400
	public static Decimal op_Implicit(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD97C24 Offset: 0xD97C24 VA: 0xD97C24
	// RVA: 0x2202414 Offset: 0x2202414 VA: 0x2202414
	public static Decimal op_Implicit(ulong value) { }

	// RVA: 0x2202420 Offset: 0x2202420 VA: 0x2202420
	public static Decimal op_Explicit(float value) { }

	// RVA: 0x2202448 Offset: 0x2202448 VA: 0x2202448
	public static Decimal op_Explicit(double value) { }

	// RVA: 0x2202470 Offset: 0x2202470 VA: 0x2202470
	public static byte op_Explicit(Decimal value) { }

	// RVA: 0x22024E4 Offset: 0x22024E4 VA: 0x22024E4
	public static int op_Explicit(Decimal value) { }

	// RVA: 0x2202558 Offset: 0x2202558 VA: 0x2202558
	public static long op_Explicit(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xD97C38 Offset: 0xD97C38 VA: 0xD97C38
	// RVA: 0x22025CC Offset: 0x22025CC VA: 0x22025CC
	public static ulong op_Explicit(Decimal value) { }

	// RVA: 0x2202640 Offset: 0x2202640 VA: 0x2202640
	public static float op_Explicit(Decimal value) { }

	// RVA: 0x22026B4 Offset: 0x22026B4 VA: 0x22026B4
	public static double op_Explicit(Decimal value) { }

	// RVA: 0x22009D8 Offset: 0x22009D8 VA: 0x22009D8
	public static Decimal op_UnaryNegation(Decimal d) { }

	// RVA: 0x2202728 Offset: 0x2202728 VA: 0x2202728
	public static Decimal op_Increment(Decimal d) { }

	// RVA: 0x22027A8 Offset: 0x22027A8 VA: 0x22027A8
	public static Decimal op_Addition(Decimal d1, Decimal d2) { }

	// RVA: 0x2202828 Offset: 0x2202828 VA: 0x2202828
	public static Decimal op_Subtraction(Decimal d1, Decimal d2) { }

	// RVA: 0x22028A8 Offset: 0x22028A8 VA: 0x22028A8
	public static Decimal op_Multiply(Decimal d1, Decimal d2) { }

	// RVA: 0x2202924 Offset: 0x2202924 VA: 0x2202924
	public static Decimal op_Division(Decimal d1, Decimal d2) { }

	// RVA: 0x22029A0 Offset: 0x22029A0 VA: 0x22029A0
	public static bool op_Equality(Decimal d1, Decimal d2) { }

	// RVA: 0x2202A20 Offset: 0x2202A20 VA: 0x2202A20
	public static bool op_Inequality(Decimal d1, Decimal d2) { }

	// RVA: 0x2202AA0 Offset: 0x2202AA0 VA: 0x2202AA0
	public static bool op_LessThan(Decimal d1, Decimal d2) { }

	// RVA: 0x2202B1C Offset: 0x2202B1C VA: 0x2202B1C
	public static bool op_LessThanOrEqual(Decimal d1, Decimal d2) { }

	// RVA: 0x2202B9C Offset: 0x2202B9C VA: 0x2202B9C
	public static bool op_GreaterThan(Decimal d1, Decimal d2) { }

	// RVA: 0x2202C1C Offset: 0x2202C1C VA: 0x2202C1C
	public static bool op_GreaterThanOrEqual(Decimal d1, Decimal d2) { }

	// RVA: 0xF527D0 Offset: 0xF527D0 VA: 0xF527D0 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF527D8 Offset: 0xF527D8 VA: 0xF527D8 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF527E0 Offset: 0xF527E0 VA: 0xF527E0 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF527EC Offset: 0xF527EC VA: 0xF527EC Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF527F4 Offset: 0xF527F4 VA: 0xF527F4 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF527FC Offset: 0xF527FC VA: 0xF527FC Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF52804 Offset: 0xF52804 VA: 0xF52804 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF5280C Offset: 0xF5280C VA: 0xF5280C Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF52814 Offset: 0xF52814 VA: 0xF52814 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF5281C Offset: 0xF5281C VA: 0xF5281C Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF52824 Offset: 0xF52824 VA: 0xF52824 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF5282C Offset: 0xF5282C VA: 0xF5282C Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF52834 Offset: 0xF52834 VA: 0xF52834 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF5283C Offset: 0xF5283C VA: 0xF5283C Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF52848 Offset: 0xF52848 VA: 0xF52848 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF52854 Offset: 0xF52854 VA: 0xF52854 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x2203410 Offset: 0x2203410 VA: 0x2203410
	private static void .cctor() { }
}

// Namespace: System
[Serializable]
