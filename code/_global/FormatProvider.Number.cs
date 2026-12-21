// namespace: (global)
// kind: class
// source: dump.cs lines 308800-308876

private class FormatProvider.Number // TypeDefIndex: 5002
{
	// Fields
	private static string[] s_posCurrencyFormats; // 0x0
	private static string[] s_negCurrencyFormats; // 0x8
	private static string[] s_posPercentFormats; // 0x10
	private static string[] s_negPercentFormats; // 0x18
	private static string[] s_negNumberFormats; // 0x20
	private static string s_posNumberFormat; // 0x28

	// Methods

	// RVA: 0x2B415B0 Offset: 0x2B415B0 VA: 0x2B415B0
	private static bool IsWhite(char ch) { }

	// RVA: 0x2B415D8 Offset: 0x2B415D8 VA: 0x2B415D8
	private static char* MatchChars(char* p, string str) { }

	// RVA: 0x2B41698 Offset: 0x2B41698 VA: 0x2B41698
	private static char* MatchChars(char* p, char* str) { }

	// RVA: 0x2B416E4 Offset: 0x2B416E4 VA: 0x2B416E4
	private static bool ParseNumber(ref char* str, NumberStyles options, ref FormatProvider.Number.NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal) { }

	// RVA: 0x2B41D9C Offset: 0x2B41D9C VA: 0x2B41D9C
	private static bool TrailingZeros(ReadOnlySpan<char> s, int index) { }

	// RVA: 0x2B41394 Offset: 0x2B41394 VA: 0x2B41394
	internal static bool TryStringToNumber(ReadOnlySpan<char> str, NumberStyles options, ref FormatProvider.Number.NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal) { }

	// RVA: 0x2B41E30 Offset: 0x2B41E30 VA: 0x2B41E30
	internal static void Int32ToDecChars(char* buffer, ref int index, uint value, int digits) { }

	// RVA: 0x2B402C8 Offset: 0x2B402C8 VA: 0x2B402C8
	internal static char ParseFormatSpecifier(string format, out int digits) { }

	// RVA: 0x2B40380 Offset: 0x2B40380 VA: 0x2B40380
	internal static string NumberToString(FormatProvider.Number.NumberBuffer number, char format, int nMaxDigits, NumberFormatInfo info, bool isDecimal) { }

	// RVA: 0x2B41F6C Offset: 0x2B41F6C VA: 0x2B41F6C
	private static void FormatCurrency(StringBuilder sb, FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

	// RVA: 0x2B42C44 Offset: 0x2B42C44 VA: 0x2B42C44
	private static int wcslen(char* s) { }

	// RVA: 0x2B42168 Offset: 0x2B42168 VA: 0x2B42168
	private static void FormatFixed(StringBuilder sb, FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, int[] groupDigits, string sDecimal, string sGroup) { }

	// RVA: 0x2B4255C Offset: 0x2B4255C VA: 0x2B4255C
	private static void FormatNumber(StringBuilder sb, FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

	// RVA: 0x2B42744 Offset: 0x2B42744 VA: 0x2B42744
	private static void FormatScientific(StringBuilder sb, FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar) { }

	// RVA: 0x2B42C64 Offset: 0x2B42C64 VA: 0x2B42C64
	private static void FormatExponent(StringBuilder sb, NumberFormatInfo info, int value, char expChar, int minDigits, bool positiveSign) { }

	// RVA: 0x2B42884 Offset: 0x2B42884 VA: 0x2B42884
	private static void FormatGeneral(StringBuilder sb, FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar, bool bSuppressScientific) { }

	// RVA: 0x2B42A48 Offset: 0x2B42A48 VA: 0x2B42A48
	private static void FormatPercent(StringBuilder sb, FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

	// RVA: 0x2B41E88 Offset: 0x2B41E88 VA: 0x2B41E88
	private static void RoundNumber(ref FormatProvider.Number.NumberBuffer number, int pos) { }

	// RVA: 0x2B42DD4 Offset: 0x2B42DD4 VA: 0x2B42DD4
	private static int FindSection(string format, int section) { }

	// RVA: 0x2B4085C Offset: 0x2B4085C VA: 0x2B4085C
	internal static string NumberToStringFormat(FormatProvider.Number.NumberBuffer number, string format, NumberFormatInfo info) { }

	// RVA: 0x2B42E98 Offset: 0x2B42E98 VA: 0x2B42E98
	private static void .cctor() { }
}

// Namespace: 
