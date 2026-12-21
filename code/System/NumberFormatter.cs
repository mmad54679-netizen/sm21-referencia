// namespace: System
// kind: class
// source: dump.cs lines 56716-57002

internal sealed class NumberFormatter // TypeDefIndex: 381
{
	// Fields
	private static readonly ulong* MantissaBitsTable; // 0x0
	private static readonly int* TensExponentTable; // 0x8
	private static readonly char* DigitLowerTable; // 0x10
	private static readonly char* DigitUpperTable; // 0x18
	private static readonly long* TenPowersList; // 0x20
	private static readonly int* DecHexDigits; // 0x28
	private NumberFormatInfo _nfi; // 0x10
	private char[] _cbuf; // 0x18
	private bool _NaN; // 0x20
	private bool _infinity; // 0x21
	private bool _isCustomFormat; // 0x22
	private bool _specifierIsUpper; // 0x23
	private bool _positive; // 0x24
	private char _specifier; // 0x26
	private int _precision; // 0x28
	private int _defPrecision; // 0x2C
	private int _digitsLen; // 0x30
	private int _offset; // 0x34
	private int _decPointPos; // 0x38
	private uint _val1; // 0x3C
	private uint _val2; // 0x40
	private uint _val3; // 0x44
	private uint _val4; // 0x48
	private int _ind; // 0x4C
	[ThreadStaticAttribute] // RVA: 0xD95E5C Offset: 0xD95E5C VA: 0xD95E5C
	private static NumberFormatter threadNumberFormatter; // 0x80000000
	[ThreadStaticAttribute] // RVA: 0xD95E6C Offset: 0xD95E6C VA: 0xD95E6C
	private static NumberFormatter userFormatProvider; // 0x80000008

	// Properties
	private CultureInfo CurrentCulture { set; }
	private int IntegerDigits { get; }
	private int DecimalDigits { get; }
	private bool IsFloatingSource { get; }
	private bool IsZero { get; }
	private bool IsZeroInteger { get; }

	// Methods

	// RVA: 0x1FDEAA4 Offset: 0x1FDEAA4 VA: 0x1FDEAA4
	private static void GetFormatterTables(out ulong* MantissaBitsTable, out int* TensExponentTable, out char* DigitLowerTable, out char* DigitUpperTable, out long* TenPowersList, out int* DecHexDigits) { }

	// RVA: 0x1FDEAA8 Offset: 0x1FDEAA8 VA: 0x1FDEAA8
	private static void .cctor() { }

	// RVA: 0x1FDEB08 Offset: 0x1FDEB08 VA: 0x1FDEB08
	private static long GetTenPowerOf(int i) { }

	// RVA: 0x1FDEB78 Offset: 0x1FDEB78 VA: 0x1FDEB78
	private void InitDecHexDigits(uint value) { }

	// RVA: 0x1FDEDD4 Offset: 0x1FDEDD4 VA: 0x1FDEDD4
	private void InitDecHexDigits(ulong value) { }

	// RVA: 0x1FDEEF8 Offset: 0x1FDEEF8 VA: 0x1FDEEF8
	private void InitDecHexDigits(uint hi, ulong lo) { }

	// RVA: 0x1FDEC40 Offset: 0x1FDEC40 VA: 0x1FDEC40
	private static uint FastToDecHex(int val) { }

	// RVA: 0x1FDED10 Offset: 0x1FDED10 VA: 0x1FDED10
	private static uint ToDecHex(int val) { }

	// RVA: 0x1FDF0C4 Offset: 0x1FDF0C4 VA: 0x1FDF0C4
	private static int FastDecHexLen(int val) { }

	// RVA: 0x1FDF0EC Offset: 0x1FDF0EC VA: 0x1FDF0EC
	private static int DecHexLen(uint val) { }

	// RVA: 0x1FDF1B4 Offset: 0x1FDF1B4 VA: 0x1FDF1B4
	private int DecHexLen() { }

	// RVA: 0x1FDF2D8 Offset: 0x1FDF2D8 VA: 0x1FDF2D8
	private static int ScaleOrder(long hi) { }

	// RVA: 0x1FDF36C Offset: 0x1FDF36C VA: 0x1FDF36C
	private int InitialFloatingPrecision() { }

	// RVA: 0x1FDF444 Offset: 0x1FDF444 VA: 0x1FDF444
	private static int ParsePrecision(string format) { }

	// RVA: 0x1FDF4E0 Offset: 0x1FDF4E0 VA: 0x1FDF4E0
	private void .ctor(Thread current) { }

	// RVA: 0x1FDF5E0 Offset: 0x1FDF5E0 VA: 0x1FDF5E0
	private void Init(string format) { }

	// RVA: 0x1FDF708 Offset: 0x1FDF708 VA: 0x1FDF708
	private void InitHex(ulong value) { }

	// RVA: 0x1FDF750 Offset: 0x1FDF750 VA: 0x1FDF750
	private void Init(string format, int value, int defPrecision) { }

	// RVA: 0x1FDF7F4 Offset: 0x1FDF7F4 VA: 0x1FDF7F4
	private void Init(string format, uint value, int defPrecision) { }

	// RVA: 0x1FDF87C Offset: 0x1FDF87C VA: 0x1FDF87C
	private void Init(string format, long value) { }

	// RVA: 0x1FDF908 Offset: 0x1FDF908 VA: 0x1FDF908
	private void Init(string format, ulong value) { }

	// RVA: 0x1FDF98C Offset: 0x1FDF98C VA: 0x1FDF98C
	private void Init(string format, double value, int defPrecision) { }

	// RVA: 0x1FDFD94 Offset: 0x1FDFD94 VA: 0x1FDFD94
	private void Init(string format, Decimal value) { }

	// RVA: 0x1FDFF08 Offset: 0x1FDFF08 VA: 0x1FDFF08
	private void ResetCharBuf(int size) { }

	// RVA: 0x1FDFF88 Offset: 0x1FDFF88 VA: 0x1FDFF88
	private void Resize(int len) { }

	// RVA: 0x1FDFFE8 Offset: 0x1FDFFE8 VA: 0x1FDFFE8
	private void Append(char c) { }

	// RVA: 0x1FE006C Offset: 0x1FE006C VA: 0x1FE006C
	private void Append(char c, int cnt) { }

	// RVA: 0x1FE0110 Offset: 0x1FE0110 VA: 0x1FE0110
	private void Append(string s) { }

	// RVA: 0x1FE01D0 Offset: 0x1FE01D0 VA: 0x1FE01D0
	private NumberFormatInfo GetNumberFormatInstance(IFormatProvider fp) { }

	// RVA: 0x1FDF594 Offset: 0x1FDF594 VA: 0x1FDF594
	private void set_CurrentCulture(CultureInfo value) { }

	// RVA: 0x1FE01EC Offset: 0x1FE01EC VA: 0x1FE01EC
	private int get_IntegerDigits() { }

	// RVA: 0x1FE01FC Offset: 0x1FE01FC VA: 0x1FE01FC
	private int get_DecimalDigits() { }

	// RVA: 0x1FE0210 Offset: 0x1FE0210 VA: 0x1FE0210
	private bool get_IsFloatingSource() { }

	// RVA: 0x1FE0224 Offset: 0x1FE0224 VA: 0x1FE0224
	private bool get_IsZero() { }

	// RVA: 0x1FE0234 Offset: 0x1FE0234 VA: 0x1FE0234
	private bool get_IsZeroInteger() { }

	// RVA: 0x1FE0254 Offset: 0x1FE0254 VA: 0x1FE0254
	private void RoundPos(int pos) { }

	// RVA: 0x1FE03CC Offset: 0x1FE03CC VA: 0x1FE03CC
	private bool RoundDecimal(int decimals) { }

	// RVA: 0x1FE0260 Offset: 0x1FE0260 VA: 0x1FE0260
	private bool RoundBits(int shift) { }

	// RVA: 0x1FE0514 Offset: 0x1FE0514 VA: 0x1FE0514
	private void RemoveTrailingZeros() { }

	// RVA: 0x1FE03E0 Offset: 0x1FE03E0 VA: 0x1FE03E0
	private void AddOneToDecHex() { }

	// RVA: 0x1FE0558 Offset: 0x1FE0558 VA: 0x1FE0558
	private static uint AddOneToDecHex(uint val) { }

	// RVA: 0x1FDFC70 Offset: 0x1FDFC70 VA: 0x1FDFC70
	private int CountTrailingZeros() { }

	// RVA: 0x1FE0600 Offset: 0x1FE0600 VA: 0x1FE0600
	private static int CountTrailingZeros(uint val) { }

	// RVA: 0x1FE0654 Offset: 0x1FE0654 VA: 0x1FE0654
	private static NumberFormatter GetInstance(IFormatProvider fp) { }

	// RVA: 0x1FE07CC Offset: 0x1FE07CC VA: 0x1FE07CC
	private void Release() { }

	// RVA: 0x1FDC544 Offset: 0x1FDC544 VA: 0x1FDC544
	public static string NumberToString(string format, uint value, IFormatProvider fp) { }

	// RVA: 0x1FDC414 Offset: 0x1FDC414 VA: 0x1FDC414
	public static string NumberToString(string format, int value, IFormatProvider fp) { }

	// RVA: 0x1FDC7A0 Offset: 0x1FDC7A0 VA: 0x1FDC7A0
	public static string NumberToString(string format, ulong value, IFormatProvider fp) { }

	// RVA: 0x1FDC674 Offset: 0x1FDC674 VA: 0x1FDC674
	public static string NumberToString(string format, long value, IFormatProvider fp) { }

	// RVA: 0x1FDC8D4 Offset: 0x1FDC8D4 VA: 0x1FDC8D4
	public static string NumberToString(string format, float value, IFormatProvider fp) { }

	// RVA: 0x1FDC270 Offset: 0x1FDC270 VA: 0x1FDC270
	public static string NumberToString(string format, double value, IFormatProvider fp) { }

	// RVA: 0x1FDC114 Offset: 0x1FDC114 VA: 0x1FDC114
	public static string NumberToString(string format, Decimal value, IFormatProvider fp) { }

	// RVA: 0x1FE0864 Offset: 0x1FE0864 VA: 0x1FE0864
	private string IntegerToString(string format, IFormatProvider fp) { }

	// RVA: 0x1FE0AE0 Offset: 0x1FE0AE0 VA: 0x1FE0AE0
	private string NumberToString(string format, NumberFormatInfo nfi) { }

	// RVA: 0x1FE0D84 Offset: 0x1FE0D84 VA: 0x1FE0D84
	private string FormatCurrency(int precision, NumberFormatInfo nfi) { }

	// RVA: 0x1FE0FEC Offset: 0x1FE0FEC VA: 0x1FE0FEC
	private string FormatDecimal(int precision, NumberFormatInfo nfi) { }

	// RVA: 0x1FE161C Offset: 0x1FE161C VA: 0x1FE161C
	private string FormatHexadecimal(int precision) { }

	// RVA: 0x1FE1108 Offset: 0x1FE1108 VA: 0x1FE1108
	private string FormatFixedPoint(int precision, NumberFormatInfo nfi) { }

	// RVA: 0x1FE0C80 Offset: 0x1FE0C80 VA: 0x1FE0C80
	private string FormatRoundtrip(double origval, NumberFormatInfo nfi) { }

	// RVA: 0x1FE0A4C Offset: 0x1FE0A4C VA: 0x1FE0A4C
	private string FormatRoundtrip(float origval, NumberFormatInfo nfi) { }

	// RVA: 0x1FE11F0 Offset: 0x1FE11F0 VA: 0x1FE11F0
	private string FormatGeneral(int precision, NumberFormatInfo nfi) { }

	// RVA: 0x1FE1340 Offset: 0x1FE1340 VA: 0x1FE1340
	private string FormatNumber(int precision, NumberFormatInfo nfi) { }

	// RVA: 0x1FE14B4 Offset: 0x1FE14B4 VA: 0x1FE14B4
	private string FormatPercent(int precision, NumberFormatInfo nfi) { }

	// RVA: 0x1FE10B4 Offset: 0x1FE10B4 VA: 0x1FE10B4
	private string FormatExponential(int precision, NumberFormatInfo nfi) { }

	// RVA: 0x1FE2244 Offset: 0x1FE2244 VA: 0x1FE2244
	private string FormatExponential(int precision, NumberFormatInfo nfi, int expDigits) { }

	// RVA: 0x1FE1770 Offset: 0x1FE1770 VA: 0x1FE1770
	private string FormatCustom(string format, NumberFormatInfo nfi) { }

	// RVA: 0x1FE2FA8 Offset: 0x1FE2FA8 VA: 0x1FE2FA8
	private static void ZeroTrimEnd(StringBuilder sb, bool canEmpty) { }

	// RVA: 0x1FE2EB8 Offset: 0x1FE2EB8 VA: 0x1FE2EB8
	private static bool IsZeroOnly(StringBuilder sb) { }

	// RVA: 0x1FE2D0C Offset: 0x1FE2D0C VA: 0x1FE2D0C
	private static void AppendNonNegativeNumber(StringBuilder sb, int v) { }

	// RVA: 0x1FE2E14 Offset: 0x1FE2E14 VA: 0x1FE2E14
	private void AppendIntegerString(int minLength, StringBuilder sb) { }

	// RVA: 0x1FE2174 Offset: 0x1FE2174 VA: 0x1FE2174
	private void AppendIntegerString(int minLength) { }

	// RVA: 0x1FE2E98 Offset: 0x1FE2E98 VA: 0x1FE2E98
	private void AppendDecimalString(int precision, StringBuilder sb) { }

	// RVA: 0x1FE1EE8 Offset: 0x1FE1EE8 VA: 0x1FE1EE8
	private void AppendDecimalString(int precision) { }

	// RVA: 0x1FE1CA0 Offset: 0x1FE1CA0 VA: 0x1FE1CA0
	private void AppendIntegerStringWithGroupSeparator(int[] groups, string groupSeparator) { }

	// RVA: 0x1FE2410 Offset: 0x1FE2410 VA: 0x1FE2410
	private void AppendExponent(NumberFormatInfo nfi, int exponent, int minDigits) { }

	// RVA: 0x1FE2334 Offset: 0x1FE2334 VA: 0x1FE2334
	private void AppendOneDigit(int start) { }

	// RVA: 0x1FE1F00 Offset: 0x1FE1F00 VA: 0x1FE1F00
	private void AppendDigits(int start, int end) { }

	// RVA: 0x1FE37E4 Offset: 0x1FE37E4 VA: 0x1FE37E4
	private void AppendDigits(int start, int end, StringBuilder sb) { }

	// RVA: 0x1FE2314 Offset: 0x1FE2314 VA: 0x1FE2314
	private void Multiply10(int count) { }

	// RVA: 0x1FE2CEC Offset: 0x1FE2CEC VA: 0x1FE2CEC
	private void Divide10(int count) { }

	// RVA: 0x1FE21DC Offset: 0x1FE21DC VA: 0x1FE21DC
	private NumberFormatter GetClone() { }
}

// Namespace: 
