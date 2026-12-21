// namespace: System.Globalization
// kind: class
// source: dump.cs lines 69923-69983

internal class CalendarData // TypeDefIndex: 690
{
	// Fields
	internal const int MAX_CALENDARS = 23;
	internal string sNativeName; // 0x10
	internal string[] saShortDates; // 0x18
	internal string[] saYearMonths; // 0x20
	internal string[] saLongDates; // 0x28
	internal string sMonthDay; // 0x30
	internal string[] saEraNames; // 0x38
	internal string[] saAbbrevEraNames; // 0x40
	internal string[] saAbbrevEnglishEraNames; // 0x48
	internal string[] saDayNames; // 0x50
	internal string[] saAbbrevDayNames; // 0x58
	internal string[] saSuperShortDayNames; // 0x60
	internal string[] saMonthNames; // 0x68
	internal string[] saAbbrevMonthNames; // 0x70
	internal string[] saMonthGenitiveNames; // 0x78
	internal string[] saAbbrevMonthGenitiveNames; // 0x80
	internal string[] saLeapYearMonthNames; // 0x88
	internal int iTwoDigitYearMax; // 0x90
	internal int iCurrentEra; // 0x94
	internal bool bUseUserOverrides; // 0x98
	internal static CalendarData Invariant; // 0x0

	// Methods

	// RVA: 0x2129F1C Offset: 0x2129F1C VA: 0x2129F1C
	private void .ctor() { }

	// RVA: 0x2129F2C Offset: 0x2129F2C VA: 0x2129F2C
	private static void .cctor() { }

	// RVA: 0x212ABDC Offset: 0x212ABDC VA: 0x212ABDC
	internal void .ctor(string localeName, int calendarId, bool bUseUserOverrides) { }

	// RVA: 0x212B1A4 Offset: 0x212B1A4 VA: 0x212B1A4
	private void InitializeEraNames(string localeName, int calendarId) { }

	// RVA: 0x212B500 Offset: 0x212B500 VA: 0x212B500
	private void InitializeAbbreviatedEraNames(string localeName, int calendarId) { }

	// RVA: 0x2128B18 Offset: 0x2128B18 VA: 0x2128B18
	internal static CalendarData GetCalendarData(int calendarId) { }

	// RVA: 0x212B778 Offset: 0x212B778 VA: 0x212B778
	private static string CalendarIdToCultureName(int calendarId) { }

	// RVA: 0x2129F14 Offset: 0x2129F14 VA: 0x2129F14
	public static int nativeGetTwoDigitYearMax(int calID) { }

	// RVA: 0x212B160 Offset: 0x212B160 VA: 0x212B160
	private static bool nativeGetCalendarData(CalendarData data, string localeName, int calendarId) { }

	// RVA: 0x212B7E0 Offset: 0x212B7E0 VA: 0x212B7E0
	private bool fill_calendar_data(string localeName, int datetimeIndex) { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD900EC Offset: 0xD900EC VA: 0xD900EC
[Serializable]
