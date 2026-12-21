// namespace: System
// kind: struct
// source: dump.cs lines 44808-45024

public struct Char : IComparable, IConvertible, IComparable<char>, IEquatable<char> // TypeDefIndex: 183
{
	// Fields
	internal char m_value; // 0x0
	public const char MaxValue = '\xffff';
	public const char MinValue = '\x0';
	private static readonly byte[] categoryForLatin1; // 0x0
	internal const int UNICODE_PLANE00_END = 65535;
	internal const int UNICODE_PLANE01_START = 65536;
	internal const int UNICODE_PLANE16_END = 1114111;
	internal const int HIGH_SURROGATE_START = 55296;
	internal const int LOW_SURROGATE_END = 57343;

	// Methods

	// RVA: 0x1FFEB40 Offset: 0x1FFEB40 VA: 0x1FFEB40
	private static bool IsLatin1(char ch) { }

	// RVA: 0x1FFEB50 Offset: 0x1FFEB50 VA: 0x1FFEB50
	private static bool IsAscii(char ch) { }

	// RVA: 0x1FFEB60 Offset: 0x1FFEB60 VA: 0x1FFEB60
	private static UnicodeCategory GetLatin1UnicodeCategory(char ch) { }

	// RVA: 0xF4B130 Offset: 0xF4B130 VA: 0xF4B130 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF4B13C Offset: 0xF4B13C VA: 0xF4B13C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4B144 Offset: 0xF4B144 VA: 0xF4B144 Slot: 23
	public bool Equals(char obj) { }

	// RVA: 0xF4B154 Offset: 0xF4B154 VA: 0xF4B154 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF4B15C Offset: 0xF4B15C VA: 0xF4B15C Slot: 22
	public int CompareTo(char value) { }

	// RVA: 0xF4B168 Offset: 0xF4B168 VA: 0xF4B168 Slot: 3
	public override string ToString() { }

	// RVA: 0xF4B170 Offset: 0xF4B170 VA: 0xF4B170 Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x1FFEDEC Offset: 0x1FFEDEC VA: 0x1FFEDEC
	public static string ToString(char c) { }

	// RVA: 0x1FFEE74 Offset: 0x1FFEE74 VA: 0x1FFEE74
	public static char Parse(string s) { }

	// RVA: 0x1FFEF58 Offset: 0x1FFEF58 VA: 0x1FFEF58
	public static bool TryParse(string s, out char result) { }

	// RVA: 0x1FFEFA4 Offset: 0x1FFEFA4 VA: 0x1FFEFA4
	public static bool IsDigit(char c) { }

	// RVA: 0x1FFF058 Offset: 0x1FFF058 VA: 0x1FFF058
	internal static bool CheckLetter(UnicodeCategory uc) { }

	// RVA: 0x1FFF064 Offset: 0x1FFF064 VA: 0x1FFF064
	public static bool IsLetter(char c) { }

	// RVA: 0x1FFF184 Offset: 0x1FFF184 VA: 0x1FFF184
	private static bool IsWhiteSpaceLatin1(char c) { }

	// RVA: 0x1FFC8B8 Offset: 0x1FFC8B8 VA: 0x1FFC8B8
	public static bool IsWhiteSpace(char c) { }

	// RVA: 0x1FFF1CC Offset: 0x1FFF1CC VA: 0x1FFF1CC
	public static bool IsUpper(char c) { }

	// RVA: 0x1FFF2C8 Offset: 0x1FFF2C8 VA: 0x1FFF2C8
	public static bool IsLower(char c) { }

	// RVA: 0x1FFF3C4 Offset: 0x1FFF3C4 VA: 0x1FFF3C4
	internal static bool CheckPunctuation(UnicodeCategory uc) { }

	// RVA: 0x1FFF3D4 Offset: 0x1FFF3D4 VA: 0x1FFF3D4
	public static bool IsPunctuation(char c) { }

	// RVA: 0x1FFF4C0 Offset: 0x1FFF4C0 VA: 0x1FFF4C0
	internal static bool CheckLetterOrDigit(UnicodeCategory uc) { }

	// RVA: 0x1FFF4DC Offset: 0x1FFF4DC VA: 0x1FFF4DC
	public static bool IsLetterOrDigit(char c) { }

	// RVA: 0x1FFF5D8 Offset: 0x1FFF5D8 VA: 0x1FFF5D8
	public static char ToUpper(char c, CultureInfo culture) { }

	// RVA: 0x1FFF68C Offset: 0x1FFF68C VA: 0x1FFF68C
	public static char ToUpper(char c) { }

	// RVA: 0x1FFF724 Offset: 0x1FFF724 VA: 0x1FFF724
	public static char ToUpperInvariant(char c) { }

	// RVA: 0x1FFF7BC Offset: 0x1FFF7BC VA: 0x1FFF7BC
	public static char ToLower(char c, CultureInfo culture) { }

	// RVA: 0x1FFF870 Offset: 0x1FFF870 VA: 0x1FFF870
	public static char ToLower(char c) { }

	// RVA: 0x1FFF908 Offset: 0x1FFF908 VA: 0x1FFF908
	public static char ToLowerInvariant(char c) { }

	// RVA: 0xF4B178 Offset: 0xF4B178 VA: 0xF4B178 Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0xF4B180 Offset: 0xF4B180 VA: 0xF4B180 Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF4B18C Offset: 0xF4B18C VA: 0xF4B18C Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF4B194 Offset: 0xF4B194 VA: 0xF4B194 Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF4B19C Offset: 0xF4B19C VA: 0xF4B19C Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF4B1A4 Offset: 0xF4B1A4 VA: 0xF4B1A4 Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF4B1AC Offset: 0xF4B1AC VA: 0xF4B1AC Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF4B1B4 Offset: 0xF4B1B4 VA: 0xF4B1B4 Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF4B1BC Offset: 0xF4B1BC VA: 0xF4B1BC Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF4B1C4 Offset: 0xF4B1C4 VA: 0xF4B1C4 Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF4B1CC Offset: 0xF4B1CC VA: 0xF4B1CC Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF4B1D4 Offset: 0xF4B1D4 VA: 0xF4B1D4 Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF4B1E0 Offset: 0xF4B1E0 VA: 0xF4B1E0 Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF4B1EC Offset: 0xF4B1EC VA: 0xF4B1EC Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF4B1F8 Offset: 0xF4B1F8 VA: 0xF4B1F8 Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF4B204 Offset: 0xF4B204 VA: 0xF4B204 Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x2000270 Offset: 0x2000270 VA: 0x2000270
	public static bool IsControl(char c) { }

	// RVA: 0x2000334 Offset: 0x2000334 VA: 0x2000334
	public static bool IsLetterOrDigit(string s, int index) { }

	// RVA: 0x20004C8 Offset: 0x20004C8 VA: 0x20004C8
	internal static bool CheckNumber(UnicodeCategory uc) { }

	// RVA: 0x20004D8 Offset: 0x20004D8 VA: 0x20004D8
	public static bool IsNumber(char c) { }

	// RVA: 0x20005F8 Offset: 0x20005F8 VA: 0x20005F8
	public static bool IsNumber(string s, int index) { }

	// RVA: 0x20007B0 Offset: 0x20007B0 VA: 0x20007B0
	internal static bool CheckSeparator(UnicodeCategory uc) { }

	// RVA: 0x20007C0 Offset: 0x20007C0 VA: 0x20007C0
	private static bool IsSeparatorLatin1(char c) { }

	// RVA: 0x20007D4 Offset: 0x20007D4 VA: 0x20007D4
	public static bool IsSeparator(char c) { }

	// RVA: 0x20008C4 Offset: 0x20008C4 VA: 0x20008C4
	public static bool IsSurrogate(char c) { }

	// RVA: 0x20008D4 Offset: 0x20008D4 VA: 0x20008D4
	public static bool IsSurrogate(string s, int index) { }

	// RVA: 0x20009D4 Offset: 0x20009D4 VA: 0x20009D4
	public static bool IsWhiteSpace(string s, int index) { }

	// RVA: 0x1FECA34 Offset: 0x1FECA34 VA: 0x1FECA34
	public static UnicodeCategory GetUnicodeCategory(char c) { }

	// RVA: 0x2000B44 Offset: 0x2000B44 VA: 0x2000B44
	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	// RVA: 0x2000CB4 Offset: 0x2000CB4 VA: 0x2000CB4
	public static double GetNumericValue(char c) { }

	// RVA: 0x2000D1C Offset: 0x2000D1C VA: 0x2000D1C
	public static bool IsHighSurrogate(char c) { }

	// RVA: 0x2000D2C Offset: 0x2000D2C VA: 0x2000D2C
	public static bool IsHighSurrogate(string s, int index) { }

	// RVA: 0x2000E30 Offset: 0x2000E30 VA: 0x2000E30
	public static bool IsLowSurrogate(char c) { }

	// RVA: 0x2000E40 Offset: 0x2000E40 VA: 0x2000E40
	public static bool IsSurrogatePair(char highSurrogate, char lowSurrogate) { }

	// RVA: 0x2000E64 Offset: 0x2000E64 VA: 0x2000E64
	public static int ConvertToUtf32(char highSurrogate, char lowSurrogate) { }

	// RVA: 0x2000FA8 Offset: 0x2000FA8 VA: 0x2000FA8
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D98C Offset: 0xD8D98C VA: 0xD8D98C
[Serializable]
