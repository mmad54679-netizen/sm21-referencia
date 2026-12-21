// namespace: System.Globalization
// kind: class
// source: dump.cs lines 74404-74619

internal class CultureData // TypeDefIndex: 755
{
	// Fields
	private string sAM1159; // 0x10
	private string sPM2359; // 0x18
	private string sTimeSeparator; // 0x20
	private string[] saLongTimes; // 0x28
	private string[] saShortTimes; // 0x30
	private int iFirstDayOfWeek; // 0x38
	private int iFirstWeekOfYear; // 0x3C
	private int[] waCalendars; // 0x40
	private CalendarData[] calendars; // 0x48
	private string sISO639Language; // 0x50
	private readonly string sRealName; // 0x58
	private bool bUseOverrides; // 0x60
	private int calendarId; // 0x64
	private int numberIndex; // 0x68
	private int iDefaultAnsiCodePage; // 0x6C
	private int iDefaultOemCodePage; // 0x70
	private int iDefaultMacCodePage; // 0x74
	private int iDefaultEbcdicCodePage; // 0x78
	private bool isRightToLeft; // 0x7C
	private string sListSeparator; // 0x80
	private static CultureData s_Invariant; // 0x0

	// Properties
	public static CultureData Invariant { get; }
	internal string[] LongTimes { get; }
	internal string[] ShortTimes { get; }
	internal string SISO639LANGNAME { get; }
	internal int IFIRSTDAYOFWEEK { get; }
	internal int IFIRSTWEEKOFYEAR { get; }
	internal string SAM1159 { get; }
	internal string SPM2359 { get; }
	internal string TimeSeparator { get; }
	internal int[] CalendarIds { get; }
	internal bool IsInvariantCulture { get; }
	internal string CultureName { get; }
	internal string SCOMPAREINFO { get; }
	internal string STEXTINFO { get; }
	internal int ILANGUAGE { get; }
	internal int IDEFAULTANSICODEPAGE { get; }
	internal int IDEFAULTOEMCODEPAGE { get; }
	internal int IDEFAULTMACCODEPAGE { get; }
	internal int IDEFAULTEBCDICCODEPAGE { get; }
	internal bool IsRightToLeft { get; }
	internal string SLIST { get; }
	internal bool UseUserOverride { get; }

	// Methods

	// RVA: 0x1D0B290 Offset: 0x1D0B290 VA: 0x1D0B290
	private void .ctor(string name) { }

	// RVA: 0x1D0B2BC Offset: 0x1D0B2BC VA: 0x1D0B2BC
	public static CultureData get_Invariant() { }

	// RVA: 0x1D0B5C0 Offset: 0x1D0B5C0 VA: 0x1D0B5C0
	public static CultureData GetCultureData(string cultureName, bool useUserOverride) { }

	// RVA: 0x1D0B6BC Offset: 0x1D0B6BC VA: 0x1D0B6BC
	public static CultureData GetCultureData(string cultureName, bool useUserOverride, int datetimeIndex, int calendarId, int numberIndex, string iso2lang, int ansiCodePage, int oemCodePage, int macCodePage, int ebcdicCodePage, bool rightToLeft, string listSeparator) { }

	// RVA: 0x1D0B7F0 Offset: 0x1D0B7F0 VA: 0x1D0B7F0
	internal static CultureData GetCultureData(int culture, bool bUseUserOverride) { }

	// RVA: 0x1D0B7EC Offset: 0x1D0B7EC VA: 0x1D0B7EC
	private void fill_culture_data(int datetimeIndex) { }

	// RVA: 0x1D0B7F8 Offset: 0x1D0B7F8 VA: 0x1D0B7F8
	public CalendarData GetCalendar(int calendarId) { }

	// RVA: 0x1D0B91C Offset: 0x1D0B91C VA: 0x1D0B91C
	internal string[] get_LongTimes() { }

	// RVA: 0x1D0B940 Offset: 0x1D0B940 VA: 0x1D0B940
	internal string[] get_ShortTimes() { }

	// RVA: 0x1D0B964 Offset: 0x1D0B964 VA: 0x1D0B964
	internal string get_SISO639LANGNAME() { }

	// RVA: 0x1D0B96C Offset: 0x1D0B96C VA: 0x1D0B96C
	internal int get_IFIRSTDAYOFWEEK() { }

	// RVA: 0x1D0B974 Offset: 0x1D0B974 VA: 0x1D0B974
	internal int get_IFIRSTWEEKOFYEAR() { }

	// RVA: 0x1D0B97C Offset: 0x1D0B97C VA: 0x1D0B97C
	internal string get_SAM1159() { }

	// RVA: 0x1D0B984 Offset: 0x1D0B984 VA: 0x1D0B984
	internal string get_SPM2359() { }

	// RVA: 0x1D0B98C Offset: 0x1D0B98C VA: 0x1D0B98C
	internal string get_TimeSeparator() { }

	// RVA: 0x1D0B994 Offset: 0x1D0B994 VA: 0x1D0B994
	internal int[] get_CalendarIds() { }

	// RVA: 0x1D0BAE8 Offset: 0x1D0BAE8 VA: 0x1D0BAE8
	internal bool get_IsInvariantCulture() { }

	// RVA: 0x1D0BAF4 Offset: 0x1D0BAF4 VA: 0x1D0BAF4
	internal string get_CultureName() { }

	// RVA: 0x1D0BAFC Offset: 0x1D0BAFC VA: 0x1D0BAFC
	internal string get_SCOMPAREINFO() { }

	// RVA: 0x1D0BB44 Offset: 0x1D0BB44 VA: 0x1D0BB44
	internal string get_STEXTINFO() { }

	// RVA: 0x1D0BB4C Offset: 0x1D0BB4C VA: 0x1D0BB4C
	internal int get_ILANGUAGE() { }

	// RVA: 0x1D0BB54 Offset: 0x1D0BB54 VA: 0x1D0BB54
	internal int get_IDEFAULTANSICODEPAGE() { }

	// RVA: 0x1D0BB5C Offset: 0x1D0BB5C VA: 0x1D0BB5C
	internal int get_IDEFAULTOEMCODEPAGE() { }

	// RVA: 0x1D0BB64 Offset: 0x1D0BB64 VA: 0x1D0BB64
	internal int get_IDEFAULTMACCODEPAGE() { }

	// RVA: 0x1D0BB6C Offset: 0x1D0BB6C VA: 0x1D0BB6C
	internal int get_IDEFAULTEBCDICCODEPAGE() { }

	// RVA: 0x1D0BB74 Offset: 0x1D0BB74 VA: 0x1D0BB74
	internal bool get_IsRightToLeft() { }

	// RVA: 0x1D0BB7C Offset: 0x1D0BB7C VA: 0x1D0BB7C
	internal string get_SLIST() { }

	// RVA: 0x1D0BB84 Offset: 0x1D0BB84 VA: 0x1D0BB84
	internal bool get_UseUserOverride() { }

	// RVA: 0x1D0BB8C Offset: 0x1D0BB8C VA: 0x1D0BB8C
	internal string CalendarName(int calendarId) { }

	// RVA: 0x1D0BBAC Offset: 0x1D0BBAC VA: 0x1D0BBAC
	internal string[] EraNames(int calendarId) { }

	// RVA: 0x1D0BBCC Offset: 0x1D0BBCC VA: 0x1D0BBCC
	internal string[] AbbrevEraNames(int calendarId) { }

	// RVA: 0x1D0BBEC Offset: 0x1D0BBEC VA: 0x1D0BBEC
	internal string[] AbbreviatedEnglishEraNames(int calendarId) { }

	// RVA: 0x1D0BC0C Offset: 0x1D0BC0C VA: 0x1D0BC0C
	internal string[] ShortDates(int calendarId) { }

	// RVA: 0x1D0BC2C Offset: 0x1D0BC2C VA: 0x1D0BC2C
	internal string[] LongDates(int calendarId) { }

	// RVA: 0x1D0BC4C Offset: 0x1D0BC4C VA: 0x1D0BC4C
	internal string[] YearMonths(int calendarId) { }

	// RVA: 0x1D0BC6C Offset: 0x1D0BC6C VA: 0x1D0BC6C
	internal string[] DayNames(int calendarId) { }

	// RVA: 0x1D0BC8C Offset: 0x1D0BC8C VA: 0x1D0BC8C
	internal string[] AbbreviatedDayNames(int calendarId) { }

	// RVA: 0x1D0BCAC Offset: 0x1D0BCAC VA: 0x1D0BCAC
	internal string[] SuperShortDayNames(int calendarId) { }

	// RVA: 0x1D0BCCC Offset: 0x1D0BCCC VA: 0x1D0BCCC
	internal string[] MonthNames(int calendarId) { }

	// RVA: 0x1D0BCEC Offset: 0x1D0BCEC VA: 0x1D0BCEC
	internal string[] GenitiveMonthNames(int calendarId) { }

	// RVA: 0x1D0BD0C Offset: 0x1D0BD0C VA: 0x1D0BD0C
	internal string[] AbbreviatedMonthNames(int calendarId) { }

	// RVA: 0x1D0BD2C Offset: 0x1D0BD2C VA: 0x1D0BD2C
	internal string[] AbbreviatedGenitiveMonthNames(int calendarId) { }

	// RVA: 0x1D0BD4C Offset: 0x1D0BD4C VA: 0x1D0BD4C
	internal string[] LeapYearMonthNames(int calendarId) { }

	// RVA: 0x1D0BD6C Offset: 0x1D0BD6C VA: 0x1D0BD6C
	internal string MonthDay(int calendarId) { }

	// RVA: 0x1D0BD8C Offset: 0x1D0BD8C VA: 0x1D0BD8C
	internal string DateSeparator(int calendarId) { }

	// RVA: 0x1D0BDC8 Offset: 0x1D0BDC8 VA: 0x1D0BDC8
	private static string GetDateSeparator(string format) { }

	// RVA: 0x1D0BE18 Offset: 0x1D0BE18 VA: 0x1D0BE18
	private static string GetSeparator(string format, string timeParts) { }

	// RVA: 0x1D0BF24 Offset: 0x1D0BF24 VA: 0x1D0BF24
	private static int IndexOfTimePart(string format, int startIndex, string timeParts) { }

	// RVA: 0x1D0C01C Offset: 0x1D0C01C VA: 0x1D0C01C
	private static string UnescapeNlsString(string str, int start, int end) { }

	// RVA: 0x1D0C1D0 Offset: 0x1D0C1D0 VA: 0x1D0C1D0
	internal static string[] ReescapeWin32Strings(string[] array) { }

	// RVA: 0x1D0C1D4 Offset: 0x1D0C1D4 VA: 0x1D0C1D4
	internal static string ReescapeWin32String(string str) { }

	// RVA: 0x1D07F84 Offset: 0x1D07F84 VA: 0x1D07F84
	internal static bool IsCustomCultureId(int cultureId) { }

	// RVA: 0x1D0C1D8 Offset: 0x1D0C1D8 VA: 0x1D0C1D8
	internal void GetNFIValues(NumberFormatInfo nfi) { }

	// RVA: 0x1D0C234 Offset: 0x1D0C234 VA: 0x1D0C234
	private static void fill_number_data(NumberFormatInfo nfi, int numberIndex) { }
}

// Namespace: System.Globalization
[Serializable]
