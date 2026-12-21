// namespace: System.Globalization
// kind: class
// source: dump.cs lines 71098-71174

internal class DateTimeFormatInfoScanner // TypeDefIndex: 703
{
	// Fields
	internal const char MonthPostfixChar = '\xe000';
	internal const char IgnorableSymbolChar = '\xe001';
	internal const string CJKYearSuff = "年";
	internal const string CJKMonthSuff = "月";
	internal const string CJKDaySuff = "日";
	internal const string KoreanYearSuff = "년";
	internal const string KoreanMonthSuff = "월";
	internal const string KoreanDaySuff = "일";
	internal const string KoreanHourSuff = "시";
	internal const string KoreanMinuteSuff = "분";
	internal const string KoreanSecondSuff = "초";
	internal const string CJKHourSuff = "時";
	internal const string ChineseHourSuff = "时";
	internal const string CJKMinuteSuff = "分";
	internal const string CJKSecondSuff = "秒";
	internal List<string> m_dateWords; // 0x10
	private static Dictionary<string, string> s_knownWords; // 0x0
	private DateTimeFormatInfoScanner.FoundDatePattern m_ymdFlags; // 0x18

	// Properties
	private static Dictionary<string, string> KnownWords { get; }

	// Methods

	// RVA: 0x1D1A0D8 Offset: 0x1D1A0D8 VA: 0x1D1A0D8
	private static Dictionary<string, string> get_KnownWords() { }

	// RVA: 0x1D1A3D8 Offset: 0x1D1A3D8 VA: 0x1D1A3D8
	internal static int SkipWhiteSpacesAndNonLetter(string pattern, int currentIndex) { }

	// RVA: 0x1D1A4E4 Offset: 0x1D1A4E4 VA: 0x1D1A4E4
	internal void AddDateWordOrPostfix(string formatPostfix, string str) { }

	// RVA: 0x1D1A7BC Offset: 0x1D1A7BC VA: 0x1D1A7BC
	internal int AddDateWords(string pattern, int index, string formatPostfix) { }

	// RVA: 0x1D1A9A8 Offset: 0x1D1A9A8 VA: 0x1D1A9A8
	internal static int ScanRepeatChar(string pattern, char ch, int index, out int count) { }

	// RVA: 0x1D1A6D4 Offset: 0x1D1A6D4 VA: 0x1D1A6D4
	internal void AddIgnorableSymbols(string text) { }

	// RVA: 0x1D1AA30 Offset: 0x1D1AA30 VA: 0x1D1AA30
	internal void ScanDateWord(string pattern) { }

	// RVA: 0x1D19594 Offset: 0x1D19594 VA: 0x1D19594
	internal string[] GetDateWordsOfDTFI(DateTimeFormatInfo dtfi) { }

	// RVA: 0x1D17F44 Offset: 0x1D17F44 VA: 0x1D17F44
	internal static FORMATFLAGS GetFormatFlagGenitiveMonth(string[] monthNames, string[] genitveMonthNames, string[] abbrevMonthNames, string[] genetiveAbbrevMonthNames) { }

	// RVA: 0x1D17F88 Offset: 0x1D17F88 VA: 0x1D17F88
	internal static FORMATFLAGS GetFormatFlagUseSpaceInMonthNames(string[] monthNames, string[] genitveMonthNames, string[] abbrevMonthNames, string[] genetiveAbbrevMonthNames) { }

	// RVA: 0x1D18038 Offset: 0x1D18038 VA: 0x1D18038
	internal static FORMATFLAGS GetFormatFlagUseSpaceInDayNames(string[] dayNames, string[] abbrevDayNames) { }

	// RVA: 0x1D18074 Offset: 0x1D18074 VA: 0x1D18074
	internal static FORMATFLAGS GetFormatFlagUseHebrewCalendar(int calID) { }

	// RVA: 0x1D1AC64 Offset: 0x1D1AC64 VA: 0x1D1AC64
	private static bool EqualStringArrays(string[] array1, string[] array2) { }

	// RVA: 0x1D1AF94 Offset: 0x1D1AF94 VA: 0x1D1AF94
	private static bool ArrayElementsHaveSpace(string[] array) { }

	// RVA: 0x1D1AD20 Offset: 0x1D1AD20 VA: 0x1D1AD20
	private static bool ArrayElementsBeginWithDigit(string[] array) { }

	// RVA: 0x1D19524 Offset: 0x1D19524 VA: 0x1D19524
	public void .ctor() { }
}

// Namespace: 
