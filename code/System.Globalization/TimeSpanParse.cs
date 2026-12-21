// namespace: System.Globalization
// kind: class
// source: dump.cs lines 73835-73919

internal static class TimeSpanParse // TypeDefIndex: 741
{
	// Fields
	internal const int unlimitedDigits = -1;
	internal const int maxFractionDigits = 7;
	internal const int maxDays = 10675199;
	internal const int maxHours = 23;
	internal const int maxMinutes = 59;
	internal const int maxSeconds = 59;
	internal const int maxFraction = 9999999;
	private static readonly TimeSpanParse.TimeSpanToken zero; // 0x0

	// Methods

	// RVA: 0x1E114F0 Offset: 0x1E114F0 VA: 0x1E114F0
	internal static void ValidateStyles(TimeSpanStyles style, string parameterName) { }

	// RVA: 0x1E11598 Offset: 0x1E11598 VA: 0x1E11598
	private static bool TryTimeToTicks(bool positive, TimeSpanParse.TimeSpanToken days, TimeSpanParse.TimeSpanToken hours, TimeSpanParse.TimeSpanToken minutes, TimeSpanParse.TimeSpanToken seconds, TimeSpanParse.TimeSpanToken fraction, out long result) { }

	// RVA: 0x1E1185C Offset: 0x1E1185C VA: 0x1E1185C
	internal static TimeSpan Parse(string input, IFormatProvider formatProvider) { }

	// RVA: 0x1E11CA4 Offset: 0x1E11CA4 VA: 0x1E11CA4
	internal static bool TryParse(string input, IFormatProvider formatProvider, out TimeSpan result) { }

	// RVA: 0x1E11D5C Offset: 0x1E11D5C VA: 0x1E11D5C
	internal static TimeSpan ParseExact(string input, string format, IFormatProvider formatProvider, TimeSpanStyles styles) { }

	// RVA: 0x1E12078 Offset: 0x1E12078 VA: 0x1E12078
	internal static bool TryParseExact(string input, string format, IFormatProvider formatProvider, TimeSpanStyles styles, out TimeSpan result) { }

	// RVA: 0x1E12144 Offset: 0x1E12144 VA: 0x1E12144
	internal static TimeSpan ParseExactMultiple(string input, string[] formats, IFormatProvider formatProvider, TimeSpanStyles styles) { }

	// RVA: 0x1E123C4 Offset: 0x1E123C4 VA: 0x1E123C4
	internal static bool TryParseExactMultiple(string input, string[] formats, IFormatProvider formatProvider, TimeSpanStyles styles, out TimeSpan result) { }

	// RVA: 0x1E11928 Offset: 0x1E11928 VA: 0x1E11928
	private static bool TryParseTimeSpan(string input, TimeSpanParse.TimeSpanStandardStyles style, IFormatProvider formatProvider, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E12864 Offset: 0x1E12864 VA: 0x1E12864
	private static bool ProcessTerminalState(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E155B0 Offset: 0x1E155B0 VA: 0x1E155B0
	private static bool ProcessTerminal_DHMSF(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E142EC Offset: 0x1E142EC VA: 0x1E142EC
	private static bool ProcessTerminal_HMS_F_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E13138 Offset: 0x1E13138 VA: 0x1E13138
	private static bool ProcessTerminal_HM_S_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E12DBC Offset: 0x1E12DBC VA: 0x1E12DBC
	private static bool ProcessTerminal_HM(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E12A58 Offset: 0x1E12A58 VA: 0x1E12A58
	private static bool ProcessTerminal_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E11E30 Offset: 0x1E11E30 VA: 0x1E11E30
	private static bool TryParseExactTimeSpan(string input, string format, IFormatProvider formatProvider, TimeSpanStyles styles, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E1638C Offset: 0x1E1638C VA: 0x1E1638C
	private static bool TryParseByFormat(string input, string format, TimeSpanStyles styles, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E16A88 Offset: 0x1E16A88 VA: 0x1E16A88
	private static bool ParseExactDigits(ref TimeSpanParse.TimeSpanTokenizer tokenizer, int minDigitLength, out int result) { }

	// RVA: 0x1E16B30 Offset: 0x1E16B30 VA: 0x1E16B30
	private static bool ParseExactDigits(ref TimeSpanParse.TimeSpanTokenizer tokenizer, int minDigitLength, int maxDigitLength, out int zeroes, out int result) { }

	// RVA: 0x1E16C0C Offset: 0x1E16C0C VA: 0x1E16C0C
	private static bool ParseExactLiteral(ref TimeSpanParse.TimeSpanTokenizer tokenizer, StringBuilder enquotedString) { }

	// RVA: 0x1E16358 Offset: 0x1E16358 VA: 0x1E16358
	private static bool TryParseTimeSpanConstant(string input, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E12218 Offset: 0x1E12218 VA: 0x1E12218
	private static bool TryParseExactMultipleTimeSpan(string input, string[] formats, IFormatProvider formatProvider, TimeSpanStyles styles, ref TimeSpanParse.TimeSpanResult result) { }

	// RVA: 0x1E16EEC Offset: 0x1E16EEC VA: 0x1E16EEC
	private static void .cctor() { }
}

// Namespace: 
