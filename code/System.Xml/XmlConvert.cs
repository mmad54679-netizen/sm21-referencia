// namespace: System.Xml
// kind: class
// source: dump.cs lines 188607-188945

public class XmlConvert // TypeDefIndex: 1989
{
	// Fields
	private static XmlCharType xmlCharType; // 0x0
	internal static char[] crt; // 0x8
	private static readonly int c_EncodedCharLength; // 0x10
	private static Regex c_EncodeCharPattern; // 0x18
	private static Regex c_DecodeCharPattern; // 0x20
	private static string[] s_allDateTimeFormats; // 0x28
	internal static readonly char[] WhitespaceChars; // 0x30

	// Properties
	private static string[] AllDateTimeFormats { get; }

	// Methods

	// RVA: 0x1ABCC14 Offset: 0x1ABCC14 VA: 0x1ABCC14
	public static string EncodeName(string name) { }

	// RVA: 0x1ABD674 Offset: 0x1ABD674 VA: 0x1ABD674
	public static string EncodeLocalName(string name) { }

	// RVA: 0x1ABD6E0 Offset: 0x1ABD6E0 VA: 0x1ABD6E0
	public static string DecodeName(string name) { }

	// RVA: 0x1ABCC80 Offset: 0x1ABCC80 VA: 0x1ABCC80
	private static string EncodeName(string name, bool first, bool local) { }

	// RVA: 0x1ABE060 Offset: 0x1ABE060 VA: 0x1ABE060
	private static int FromHex(char digit) { }

	// RVA: 0x1ABE090 Offset: 0x1ABE090 VA: 0x1ABE090
	internal static byte[] FromBinHexString(string s) { }

	// RVA: 0x1ABE0F8 Offset: 0x1ABE0F8 VA: 0x1ABE0F8
	internal static byte[] FromBinHexString(string s, bool allowOddCount) { }

	// RVA: 0x1ABE198 Offset: 0x1ABE198 VA: 0x1ABE198
	internal static string ToBinHexString(byte[] inArray) { }

	// RVA: 0x1ABE228 Offset: 0x1ABE228 VA: 0x1ABE228
	public static string VerifyName(string name) { }

	// RVA: 0x1ABE44C Offset: 0x1ABE44C VA: 0x1ABE44C
	internal static Exception TryVerifyName(string name) { }

	// RVA: 0x1ABE580 Offset: 0x1ABE580 VA: 0x1ABE580
	internal static string VerifyQName(string name, ExceptionType exceptionType) { }

	// RVA: 0x1AAAEC4 Offset: 0x1AAAEC4 VA: 0x1AAAEC4
	public static string VerifyNCName(string name) { }

	// RVA: 0x1ABE7A4 Offset: 0x1ABE7A4 VA: 0x1ABE7A4
	internal static string VerifyNCName(string name, ExceptionType exceptionType) { }

	// RVA: 0x1ABE914 Offset: 0x1ABE914 VA: 0x1ABE914
	internal static Exception TryVerifyNCName(string name) { }

	// RVA: 0x1ABE9D8 Offset: 0x1ABE9D8 VA: 0x1ABE9D8
	public static string VerifyTOKEN(string token) { }

	// RVA: 0x1ABEB08 Offset: 0x1ABEB08 VA: 0x1ABEB08
	internal static Exception TryVerifyTOKEN(string token) { }

	// RVA: 0x1ABEC2C Offset: 0x1ABEC2C VA: 0x1ABEC2C
	internal static Exception TryVerifyNMTOKEN(string name) { }

	// RVA: 0x1ABED44 Offset: 0x1ABED44 VA: 0x1ABED44
	internal static Exception TryVerifyNormalizedString(string str) { }

	// RVA: 0x1ABEE04 Offset: 0x1ABEE04 VA: 0x1ABEE04
	public static string ToString(bool value) { }

	// RVA: 0x1ABEE60 Offset: 0x1ABEE60 VA: 0x1ABEE60
	public static string ToString(char value) { }

	// RVA: 0x1ABEE8C Offset: 0x1ABEE8C VA: 0x1ABEE8C
	public static string ToString(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xD9E530 Offset: 0xD9E530 VA: 0xD9E530
	// RVA: 0x1ABEEC4 Offset: 0x1ABEEC4 VA: 0x1ABEEC4
	public static string ToString(sbyte value) { }

	// RVA: 0x1ABEEFC Offset: 0x1ABEEFC VA: 0x1ABEEFC
	public static string ToString(short value) { }

	// RVA: 0x1ABEF34 Offset: 0x1ABEF34 VA: 0x1ABEF34
	public static string ToString(int value) { }

	// RVA: 0x1ABEF6C Offset: 0x1ABEF6C VA: 0x1ABEF6C
	public static string ToString(long value) { }

	// RVA: 0x1ABEFA4 Offset: 0x1ABEFA4 VA: 0x1ABEFA4
	public static string ToString(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xD9E544 Offset: 0xD9E544 VA: 0xD9E544
	// RVA: 0x1ABEFDC Offset: 0x1ABEFDC VA: 0x1ABEFDC
	public static string ToString(ushort value) { }

	[CLSCompliantAttribute] // RVA: 0xD9E558 Offset: 0xD9E558 VA: 0xD9E558
	// RVA: 0x1ABF014 Offset: 0x1ABF014 VA: 0x1ABF014
	public static string ToString(uint value) { }

	[CLSCompliantAttribute] // RVA: 0xD9E56C Offset: 0xD9E56C VA: 0xD9E56C
	// RVA: 0x1ABF04C Offset: 0x1ABF04C VA: 0x1ABF04C
	public static string ToString(ulong value) { }

	// RVA: 0x1ABF084 Offset: 0x1ABF084 VA: 0x1ABF084
	public static string ToString(float value) { }

	// RVA: 0x1ABF1F4 Offset: 0x1ABF1F4 VA: 0x1ABF1F4
	public static string ToString(double value) { }

	// RVA: 0x1ABF314 Offset: 0x1ABF314 VA: 0x1ABF314
	public static string ToString(TimeSpan value) { }

	// RVA: 0x1ABF370 Offset: 0x1ABF370 VA: 0x1ABF370
	public static string ToString(DateTime value, string format) { }

	// RVA: 0x1ABF3F8 Offset: 0x1ABF3F8 VA: 0x1ABF3F8
	public static string ToString(DateTime value, XmlDateTimeSerializationMode dateTimeOption) { }

	// RVA: 0x1ABF6E8 Offset: 0x1ABF6E8 VA: 0x1ABF6E8
	public static string ToString(DateTimeOffset value) { }

	// RVA: 0x1ABF724 Offset: 0x1ABF724 VA: 0x1ABF724
	public static string ToString(Guid value) { }

	// RVA: 0x1ABF74C Offset: 0x1ABF74C VA: 0x1ABF74C
	public static bool ToBoolean(string s) { }

	// RVA: 0x1ABF964 Offset: 0x1ABF964 VA: 0x1ABF964
	internal static Exception TryToBoolean(string s, out bool result) { }

	// RVA: 0x1ABFB3C Offset: 0x1ABFB3C VA: 0x1ABFB3C
	public static char ToChar(string s) { }

	// RVA: 0x1ABFC24 Offset: 0x1ABFC24 VA: 0x1ABFC24
	internal static Exception TryToChar(string s, out char result) { }

	// RVA: 0x1ABFD7C Offset: 0x1ABFD7C VA: 0x1ABFD7C
	public static Decimal ToDecimal(string s) { }

	// RVA: 0x1ABFDFC Offset: 0x1ABFDFC VA: 0x1ABFDFC
	internal static Exception TryToDecimal(string s, out Decimal result) { }

	// RVA: 0x1ABFF6C Offset: 0x1ABFF6C VA: 0x1ABFF6C
	internal static Decimal ToInteger(string s) { }

	// RVA: 0x1ABFFEC Offset: 0x1ABFFEC VA: 0x1ABFFEC
	internal static Exception TryToInteger(string s, out Decimal result) { }

	[CLSCompliantAttribute] // RVA: 0xD9E580 Offset: 0xD9E580 VA: 0xD9E580
	// RVA: 0x1AC015C Offset: 0x1AC015C VA: 0x1AC015C
	public static sbyte ToSByte(string s) { }

	// RVA: 0x1AC0190 Offset: 0x1AC0190 VA: 0x1AC0190
	internal static Exception TryToSByte(string s, out sbyte result) { }

	// RVA: 0x1AC02D8 Offset: 0x1AC02D8 VA: 0x1AC02D8
	public static short ToInt16(string s) { }

	// RVA: 0x1AC030C Offset: 0x1AC030C VA: 0x1AC030C
	internal static Exception TryToInt16(string s, out short result) { }

	// RVA: 0x1AC0454 Offset: 0x1AC0454 VA: 0x1AC0454
	public static int ToInt32(string s) { }

	// RVA: 0x1AC0488 Offset: 0x1AC0488 VA: 0x1AC0488
	internal static Exception TryToInt32(string s, out int result) { }

	// RVA: 0x1AC05D0 Offset: 0x1AC05D0 VA: 0x1AC05D0
	public static long ToInt64(string s) { }

	// RVA: 0x1AC0604 Offset: 0x1AC0604 VA: 0x1AC0604
	internal static Exception TryToInt64(string s, out long result) { }

	// RVA: 0x1AC074C Offset: 0x1AC074C VA: 0x1AC074C
	public static byte ToByte(string s) { }

	// RVA: 0x1AC0780 Offset: 0x1AC0780 VA: 0x1AC0780
	internal static Exception TryToByte(string s, out byte result) { }

	[CLSCompliantAttribute] // RVA: 0xD9E594 Offset: 0xD9E594 VA: 0xD9E594
	// RVA: 0x1AC08C8 Offset: 0x1AC08C8 VA: 0x1AC08C8
	public static ushort ToUInt16(string s) { }

	// RVA: 0x1AC08FC Offset: 0x1AC08FC VA: 0x1AC08FC
	internal static Exception TryToUInt16(string s, out ushort result) { }

	[CLSCompliantAttribute] // RVA: 0xD9E5A8 Offset: 0xD9E5A8 VA: 0xD9E5A8
	// RVA: 0x1AC0A44 Offset: 0x1AC0A44 VA: 0x1AC0A44
	public static uint ToUInt32(string s) { }

	// RVA: 0x1AC0A78 Offset: 0x1AC0A78 VA: 0x1AC0A78
	internal static Exception TryToUInt32(string s, out uint result) { }

	[CLSCompliantAttribute] // RVA: 0xD9E5BC Offset: 0xD9E5BC VA: 0xD9E5BC
	// RVA: 0x1AC0BC0 Offset: 0x1AC0BC0 VA: 0x1AC0BC0
	public static ulong ToUInt64(string s) { }

	// RVA: 0x1AC0BF4 Offset: 0x1AC0BF4 VA: 0x1AC0BF4
	internal static Exception TryToUInt64(string s, out ulong result) { }

	// RVA: 0x1AC0D3C Offset: 0x1AC0D3C VA: 0x1AC0D3C
	public static float ToSingle(string s) { }

	// RVA: 0x1AC0E50 Offset: 0x1AC0E50 VA: 0x1AC0E50
	internal static Exception TryToSingle(string s, out float result) { }

	// RVA: 0x1AC1050 Offset: 0x1AC1050 VA: 0x1AC1050
	public static double ToDouble(string s) { }

	// RVA: 0x1AC118C Offset: 0x1AC118C VA: 0x1AC118C
	internal static Exception TryToDouble(string s, out double result) { }

	// RVA: 0x1AC13B4 Offset: 0x1AC13B4 VA: 0x1AC13B4
	internal static double ToXPathDouble(object o) { }

	// RVA: 0x1AC1638 Offset: 0x1AC1638 VA: 0x1AC1638
	internal static double XPathRound(double value) { }

	// RVA: 0x1AC1728 Offset: 0x1AC1728 VA: 0x1AC1728
	public static TimeSpan ToTimeSpan(string s) { }

	// RVA: 0x1AC18D8 Offset: 0x1AC18D8 VA: 0x1AC18D8
	internal static Exception TryToTimeSpan(string s, out TimeSpan result) { }

	// RVA: 0x1AC199C Offset: 0x1AC199C VA: 0x1AC199C
	private static string[] get_AllDateTimeFormats() { }

	// RVA: 0x1AC1A54 Offset: 0x1AC1A54 VA: 0x1AC1A54
	private static void CreateAllDateTimeFormats() { }

	[ObsoleteAttribute] // RVA: 0xD9E5D0 Offset: 0xD9E5D0 VA: 0xD9E5D0
	// RVA: 0x1AC200C Offset: 0x1AC200C VA: 0x1AC200C
	public static DateTime ToDateTime(string s) { }

	// RVA: 0x1AC2078 Offset: 0x1AC2078 VA: 0x1AC2078
	public static DateTime ToDateTime(string s, string[] formats) { }

	// RVA: 0x1AC2128 Offset: 0x1AC2128 VA: 0x1AC2128
	public static DateTime ToDateTime(string s, XmlDateTimeSerializationMode dateTimeOption) { }

	// RVA: 0x1AC234C Offset: 0x1AC234C VA: 0x1AC234C
	public static DateTimeOffset ToDateTimeOffset(string s) { }

	// RVA: 0x1AC2418 Offset: 0x1AC2418 VA: 0x1AC2418
	public static Guid ToGuid(string s) { }

	// RVA: 0x1AC2448 Offset: 0x1AC2448 VA: 0x1AC2448
	internal static Exception TryToGuid(string s, out Guid result) { }

	// RVA: 0x1ABF5F0 Offset: 0x1ABF5F0 VA: 0x1ABF5F0
	private static DateTime SwitchToLocalTime(DateTime value) { }

	// RVA: 0x1ABF66C Offset: 0x1ABF66C VA: 0x1ABF66C
	private static DateTime SwitchToUtcTime(DateTime value) { }

	// RVA: 0x1AAAF2C Offset: 0x1AAAF2C VA: 0x1AAAF2C
	internal static Uri ToUri(string s) { }

	// RVA: 0x1AC264C Offset: 0x1AC264C VA: 0x1AC264C
	internal static Exception TryToUri(string s, out Uri result) { }

	// RVA: 0x1AC2838 Offset: 0x1AC2838 VA: 0x1AC2838
	internal static bool StrEqual(char[] chars, int strPos1, int strLen1, string str2) { }

	// RVA: 0x1ABF8E8 Offset: 0x1ABF8E8 VA: 0x1ABF8E8
	internal static string TrimString(string value) { }

	// RVA: 0x1AC2914 Offset: 0x1AC2914 VA: 0x1AC2914
	internal static string TrimStringStart(string value) { }

	// RVA: 0x1AC2990 Offset: 0x1AC2990 VA: 0x1AC2990
	internal static string TrimStringEnd(string value) { }

	// RVA: 0x1AC2A0C Offset: 0x1AC2A0C VA: 0x1AC2A0C
	internal static string[] SplitString(string value) { }

	// RVA: 0x1ABF170 Offset: 0x1ABF170 VA: 0x1ABF170
	internal static bool IsNegativeZero(double value) { }

	// RVA: 0x1AC2A8C Offset: 0x1AC2A8C VA: 0x1AC2A8C
	private static long DoubleToInt64Bits(double value) { }

	// RVA: 0x1AC2A94 Offset: 0x1AC2A94 VA: 0x1AC2A94
	internal static void VerifyCharData(string data, ExceptionType invCharExceptionType, ExceptionType invSurrogateExceptionType) { }

	// RVA: 0x1AC2CA8 Offset: 0x1AC2CA8 VA: 0x1AC2CA8
	internal static Exception CreateException(string res, ExceptionType exceptionType, int lineNo, int linePos) { }

	// RVA: 0x1AC2FD0 Offset: 0x1AC2FD0 VA: 0x1AC2FD0
	internal static Exception CreateException(string res, string arg, ExceptionType exceptionType, int lineNo, int linePos) { }

	// RVA: 0x1AC30FC Offset: 0x1AC30FC VA: 0x1AC30FC
	internal static Exception CreateException(string res, string[] args, ExceptionType exceptionType) { }

	// RVA: 0x1ABE6D4 Offset: 0x1ABE6D4 VA: 0x1ABE6D4
	internal static Exception CreateException(string res, string[] args, ExceptionType exceptionType, int lineNo, int linePos) { }

	// RVA: 0x1AC3180 Offset: 0x1AC3180 VA: 0x1AC3180
	internal static Exception CreateInvalidSurrogatePairException(char low, char hi) { }

	// RVA: 0x1AC31F8 Offset: 0x1AC31F8 VA: 0x1AC31F8
	internal static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType) { }

	// RVA: 0x1AC2D84 Offset: 0x1AC2D84 VA: 0x1AC2D84
	internal static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType, int lineNo, int linePos) { }

	// RVA: 0x1AC327C Offset: 0x1AC327C VA: 0x1AC327C
	internal static Exception CreateInvalidHighSurrogateCharException(char hi) { }

	// RVA: 0x1AC32E4 Offset: 0x1AC32E4 VA: 0x1AC32E4
	internal static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType) { }

	// RVA: 0x1AC3360 Offset: 0x1AC3360 VA: 0x1AC3360
	internal static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType, int lineNo, int linePos) { }

	// RVA: 0x1AC2F2C Offset: 0x1AC2F2C VA: 0x1AC2F2C
	internal static Exception CreateInvalidCharException(string data, int invCharPos, ExceptionType exceptionType) { }

	// RVA: 0x1AC3450 Offset: 0x1AC3450 VA: 0x1AC3450
	internal static Exception CreateInvalidCharException(char invChar, char nextChar) { }

	// RVA: 0x1AC34C8 Offset: 0x1AC34C8 VA: 0x1AC34C8
	internal static Exception CreateInvalidCharException(char invChar, char nextChar, ExceptionType exceptionType) { }

	// RVA: 0x1ABE394 Offset: 0x1ABE394 VA: 0x1ABE394
	internal static Exception CreateInvalidNameCharException(string name, int index, ExceptionType exceptionType) { }

	// RVA: 0x1AC3564 Offset: 0x1AC3564 VA: 0x1AC3564
	internal static ArgumentException CreateInvalidNameArgumentException(string name, string argumentName) { }

	// RVA: 0x1AC361C Offset: 0x1AC361C VA: 0x1AC361C
	private static void .cctor() { }
}

// Namespace: System.Xml
