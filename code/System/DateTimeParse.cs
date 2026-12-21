// namespace: System
// kind: class
// source: dump.cs lines 48219-48462

internal static class DateTimeParse // TypeDefIndex: 226
{
	// Fields
	internal static DateTimeParse.MatchNumberDelegate m_hebrewNumberParser; // 0x0
	private static DateTimeParse.DS[][] dateParsingStates; // 0x8

	// Methods

	// RVA: 0x21F0964 Offset: 0x21F0964 VA: 0x21F0964
	internal static DateTime ParseExact(string s, string format, DateTimeFormatInfo dtfi, DateTimeStyles style) { }

	// RVA: 0x21F1930 Offset: 0x21F1930 VA: 0x21F1930
	internal static bool TryParseExact(string s, string format, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result) { }

	// RVA: 0x21F6CF0 Offset: 0x21F6CF0 VA: 0x21F6CF0
	internal static bool TryParseExact(string s, string format, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result, out TimeSpan offset) { }

	// RVA: 0x21F7350 Offset: 0x21F7350 VA: 0x21F7350
	internal static bool TryParseExact(string s, string format, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result) { }

	// RVA: 0x21F0C14 Offset: 0x21F0C14 VA: 0x21F0C14
	internal static DateTime ParseExactMultiple(string s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style) { }

	// RVA: 0x21F6F9C Offset: 0x21F6F9C VA: 0x21F6F9C
	internal static bool TryParseExactMultiple(string s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result, out TimeSpan offset) { }

	// RVA: 0x21F7C40 Offset: 0x21F7C40 VA: 0x21F7C40
	internal static bool TryParseExactMultiple(string s, string[] formats, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result) { }

	// RVA: 0x21F7E1C Offset: 0x21F7E1C VA: 0x21F7E1C
	private static bool MatchWord(ref __DTString str, string target) { }

	// RVA: 0x21F7F64 Offset: 0x21F7F64 VA: 0x21F7F64
	private static bool GetTimeZoneName(ref __DTString str) { }

	// RVA: 0x21F8014 Offset: 0x21F8014 VA: 0x21F8014
	internal static bool IsDigit(char ch) { }

	// RVA: 0x21F8028 Offset: 0x21F8028 VA: 0x21F8028
	private static bool ParseFraction(ref __DTString str, out double result) { }

	// RVA: 0x21F810C Offset: 0x21F810C VA: 0x21F810C
	private static bool ParseTimeZone(ref __DTString str, ref TimeSpan result) { }

	// RVA: 0x21F8384 Offset: 0x21F8384 VA: 0x21F8384
	private static bool HandleTimeZone(ref __DTString str, ref DateTimeResult result) { }

	// RVA: 0x21F84F8 Offset: 0x21F84F8 VA: 0x21F84F8
	private static bool Lex(DateTimeParse.DS dps, ref __DTString str, ref DateTimeToken dtok, ref DateTimeRawInfo raw, ref DateTimeResult result, ref DateTimeFormatInfo dtfi, DateTimeStyles styles) { }

	// RVA: 0x21F95CC Offset: 0x21F95CC VA: 0x21F95CC
	private static bool VerifyValidPunctuation(ref __DTString str) { }

	// RVA: 0x21F9744 Offset: 0x21F9744 VA: 0x21F9744
	private static bool GetYearMonthDayOrder(string datePattern, DateTimeFormatInfo dtfi, out int order) { }

	// RVA: 0x21F99EC Offset: 0x21F99EC VA: 0x21F99EC
	private static bool GetYearMonthOrder(string pattern, DateTimeFormatInfo dtfi, out int order) { }

	// RVA: 0x21F9BA8 Offset: 0x21F9BA8 VA: 0x21F9BA8
	private static bool GetMonthDayOrder(string pattern, DateTimeFormatInfo dtfi, out int order) { }

	// RVA: 0x21F9DAC Offset: 0x21F9DAC VA: 0x21F9DAC
	private static bool TryAdjustYear(ref DateTimeResult result, int year, out int adjustedYear) { }

	// RVA: 0x21F9EAC Offset: 0x21F9EAC VA: 0x21F9EAC
	private static bool SetDateYMD(ref DateTimeResult result, int year, int month, int day) { }

	// RVA: 0x21F9F20 Offset: 0x21F9F20 VA: 0x21F9F20
	private static bool SetDateMDY(ref DateTimeResult result, int month, int day, int year) { }

	// RVA: 0x21F9FAC Offset: 0x21F9FAC VA: 0x21F9FAC
	private static bool SetDateDMY(ref DateTimeResult result, int day, int month, int year) { }

	// RVA: 0x21FA038 Offset: 0x21FA038 VA: 0x21FA038
	private static bool SetDateYDM(ref DateTimeResult result, int year, int day, int month) { }

	// RVA: 0x21FA0C4 Offset: 0x21FA0C4 VA: 0x21FA0C4
	private static void GetDefaultYear(ref DateTimeResult result, ref DateTimeStyles styles) { }

	// RVA: 0x21FA268 Offset: 0x21FA268 VA: 0x21FA268
	private static bool GetDayOfNN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FA3FC Offset: 0x21FA3FC VA: 0x21FA3FC
	private static bool GetDayOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FA6CC Offset: 0x21FA6CC VA: 0x21FA6CC
	private static bool GetDayOfMN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FA8F8 Offset: 0x21FA8F8 VA: 0x21FA8F8
	private static bool GetHebrewDayOfNM(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FAA44 Offset: 0x21FAA44 VA: 0x21FAA44
	private static bool GetDayOfNM(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FAC70 Offset: 0x21FAC70 VA: 0x21FAC70
	private static bool GetDayOfMNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FAF60 Offset: 0x21FAF60 VA: 0x21FAF60
	private static bool GetDayOfYNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FB0BC Offset: 0x21FB0BC VA: 0x21FB0BC
	private static bool GetDayOfNNY(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FB240 Offset: 0x21FB240 VA: 0x21FB240
	private static bool GetDayOfYMN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FB308 Offset: 0x21FB308 VA: 0x21FB308
	private static bool GetDayOfYN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FB3D0 Offset: 0x21FB3D0 VA: 0x21FB3D0
	private static bool GetDayOfYM(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FB490 Offset: 0x21FB490 VA: 0x21FB490
	private static void AdjustTimeMark(DateTimeFormatInfo dtfi, ref DateTimeRawInfo raw) { }

	// RVA: 0x21FB504 Offset: 0x21FB504 VA: 0x21FB504
	private static bool AdjustHour(ref int hour, DateTimeParse.TM timeMark) { }

	// RVA: 0x21FB54C Offset: 0x21FB54C VA: 0x21FB54C
	private static bool GetTimeOfN(DateTimeFormatInfo dtfi, ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x21FB5E4 Offset: 0x21FB5E4 VA: 0x21FB5E4
	private static bool GetTimeOfNN(DateTimeFormatInfo dtfi, ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x21FB67C Offset: 0x21FB67C VA: 0x21FB67C
	private static bool GetTimeOfNNN(DateTimeFormatInfo dtfi, ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x21FB720 Offset: 0x21FB720 VA: 0x21FB720
	private static bool GetDateOfDSN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x21FB7B4 Offset: 0x21FB7B4 VA: 0x21FB7B4
	private static bool GetDateOfNDS(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x21FB87C Offset: 0x21FB87C VA: 0x21FB87C
	private static bool GetDateOfNNDS(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21FBACC Offset: 0x21FBACC VA: 0x21FBACC
	private static bool ProcessDateTimeSuffix(ref DateTimeResult result, ref DateTimeRawInfo raw, ref DateTimeToken dtok) { }

	// RVA: 0x21FBBC4 Offset: 0x21FBBC4 VA: 0x21FBBC4
	internal static bool ProcessHebrewTerminalState(DateTimeParse.DS dps, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21F91CC Offset: 0x21F91CC VA: 0x21F91CC
	internal static bool ProcessTerminaltState(DateTimeParse.DS dps, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x21F0714 Offset: 0x21F0714 VA: 0x21F0714
	internal static DateTime Parse(string s, DateTimeFormatInfo dtfi, DateTimeStyles styles) { }

	// RVA: 0x21F652C Offset: 0x21F652C VA: 0x21F652C
	internal static DateTime Parse(string s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out TimeSpan offset) { }

	// RVA: 0x21F1734 Offset: 0x21F1734 VA: 0x21F1734
	internal static bool TryParse(string s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result) { }

	// RVA: 0x21F6A54 Offset: 0x21F6A54 VA: 0x21F6A54
	internal static bool TryParse(string s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result, out TimeSpan offset) { }

	// RVA: 0x21FBEA8 Offset: 0x21FBEA8 VA: 0x21FBEA8
	internal static bool TryParse(string s, DateTimeFormatInfo dtfi, DateTimeStyles styles, ref DateTimeResult result) { }

	// RVA: 0x21FCD14 Offset: 0x21FCD14 VA: 0x21FCD14
	private static bool DetermineTimeZoneAdjustments(ref DateTimeResult result, DateTimeStyles styles, bool bTimeOnly) { }

	// RVA: 0x21FCF08 Offset: 0x21FCF08 VA: 0x21FCF08
	private static bool DateTimeOffsetTimeZonePostProcessing(ref DateTimeResult result, DateTimeStyles styles) { }

	// RVA: 0x21FD0FC Offset: 0x21FD0FC VA: 0x21FD0FC
	private static bool AdjustTimeZoneToUniversal(ref DateTimeResult result) { }

	// RVA: 0x21FD1C4 Offset: 0x21FD1C4 VA: 0x21FD1C4
	private static bool AdjustTimeZoneToLocal(ref DateTimeResult result, bool bTimeOnly) { }

	// RVA: 0x21FC5B8 Offset: 0x21FC5B8 VA: 0x21FC5B8
	private static bool ParseISO8601(ref DateTimeRawInfo raw, ref __DTString str, DateTimeStyles styles, ref DateTimeResult result) { }

	// RVA: 0x21FD450 Offset: 0x21FD450 VA: 0x21FD450
	internal static bool MatchHebrewDigits(ref __DTString str, int digitLen, out int number) { }

	// RVA: 0x21FD3A8 Offset: 0x21FD3A8 VA: 0x21FD3A8
	internal static bool ParseDigits(ref __DTString str, int digitLen, out int result) { }

	// RVA: 0x21FD53C Offset: 0x21FD53C VA: 0x21FD53C
	internal static bool ParseDigits(ref __DTString str, int minDigitLen, int maxDigitLen, out int result) { }

	// RVA: 0x21FD5F8 Offset: 0x21FD5F8 VA: 0x21FD5F8
	private static bool ParseFractionExact(ref __DTString str, int maxDigitLen, ref double result) { }

	// RVA: 0x21FD728 Offset: 0x21FD728 VA: 0x21FD728
	private static bool ParseSign(ref __DTString str, ref bool result) { }

	// RVA: 0x21FD790 Offset: 0x21FD790 VA: 0x21FD790
	private static bool ParseTimeZoneOffset(ref __DTString str, int len, ref TimeSpan result) { }

	// RVA: 0x21FD94C Offset: 0x21FD94C VA: 0x21FD94C
	private static bool MatchAbbreviatedMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x21FDAC4 Offset: 0x21FDAC4 VA: 0x21FDAC4
	private static bool MatchMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x21FDC78 Offset: 0x21FDC78 VA: 0x21FDC78
	private static bool MatchAbbreviatedDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x21FDD8C Offset: 0x21FDD8C VA: 0x21FDD8C
	private static bool MatchDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x21FDEA0 Offset: 0x21FDEA0 VA: 0x21FDEA0
	private static bool MatchEraName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x21FDFE4 Offset: 0x21FDFE4 VA: 0x21FDFE4
	private static bool MatchTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref DateTimeParse.TM result) { }

	// RVA: 0x21FE0F0 Offset: 0x21FE0F0 VA: 0x21FE0F0
	private static bool MatchAbbreviatedTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref DateTimeParse.TM result) { }

	// RVA: 0x21FE1B4 Offset: 0x21FE1B4 VA: 0x21FE1B4
	private static bool CheckNewValue(ref int currentValue, int newValue, char patternChar, ref DateTimeResult result) { }

	// RVA: 0x21FA170 Offset: 0x21FA170 VA: 0x21FA170
	private static DateTime GetDateTimeNow(ref DateTimeResult result, ref DateTimeStyles styles) { }

	// RVA: 0x21FCA90 Offset: 0x21FCA90 VA: 0x21FCA90
	private static bool CheckDefaultDateTime(ref DateTimeResult result, ref Calendar cal, DateTimeStyles styles) { }

	// RVA: 0x21FE268 Offset: 0x21FE268 VA: 0x21FE268
	private static string ExpandPredefinedFormat(string format, ref DateTimeFormatInfo dtfi, ref ParsingInfo parseInfo, ref DateTimeResult result) { }

	// RVA: 0x21FE608 Offset: 0x21FE608 VA: 0x21FE608
	private static bool ParseByFormat(ref __DTString str, ref __DTString format, ref ParsingInfo parseInfo, DateTimeFormatInfo dtfi, ref DateTimeResult result) { }

	// RVA: 0x21FF7FC Offset: 0x21FF7FC VA: 0x21FF7FC
	internal static bool TryParseQuoteString(string format, int pos, StringBuilder result, out int returnValue) { }

	// RVA: 0x21F761C Offset: 0x21F761C VA: 0x21F761C
	private static bool DoStrictParse(string s, string formatParam, DateTimeStyles styles, DateTimeFormatInfo dtfi, ref DateTimeResult result) { }

	// RVA: 0x21F7478 Offset: 0x21F7478 VA: 0x21F7478
	private static Exception GetDateTimeParseException(ref DateTimeResult result) { }

	// RVA: 0x21FF8E8 Offset: 0x21FF8E8 VA: 0x21FF8E8
	private static void .cctor() { }
}

// Namespace: 
