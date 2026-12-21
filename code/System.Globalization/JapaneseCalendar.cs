// namespace: System.Globalization
// kind: class
// source: dump.cs lines 72168-72304

public class JapaneseCalendar : Calendar // TypeDefIndex: 723
{
	// Fields
	internal static readonly DateTime calendarMinValue; // 0x0
	internal static EraInfo[] japaneseEraInfo; // 0x8
	private const string c_japaneseErasHive = "System\\CurrentControlSet\\Control\\Nls\\Calendars\\Japanese\\Eras";
	private const string c_japaneseErasHivePermissionList = "HKEY_LOCAL_MACHINE\\System\\CurrentControlSet\\Control\\Nls\\Calendars\\Japanese\\Eras";
	internal static Calendar s_defaultInstance; // 0x10
	internal GregorianCalendarHelper helper; // 0x20
	private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 99;

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C614 Offset: 0xD9C614 VA: 0xD9C614
	public override DateTime MinSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C628 Offset: 0xD9C628 VA: 0xD9C628
	public override DateTime MaxSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C63C Offset: 0xD9C63C VA: 0xD9C63C
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x242BF30 Offset: 0x242BF30 VA: 0x242BF30 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x242BF98 Offset: 0x242BF98 VA: 0x242BF98 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x242C000 Offset: 0x242C000 VA: 0x242C000 Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x242C008 Offset: 0x242C008 VA: 0x242C008
	internal static EraInfo[] GetEraInfo() { }

	// RVA: 0x242C354 Offset: 0x242C354 VA: 0x242C354
	private static EraInfo[] GetErasFromRegistry() { }

	// RVA: 0x242C35C Offset: 0x242C35C VA: 0x242C35C
	private static int CompareEraRanges(EraInfo a, EraInfo b) { }

	// RVA: 0x242C388 Offset: 0x242C388 VA: 0x242C388
	private static EraInfo GetEraFromValue(string value, string data) { }

	// RVA: 0x242C65C Offset: 0x242C65C VA: 0x242C65C
	internal static Calendar GetDefaultInstance() { }

	// RVA: 0x242C72C Offset: 0x242C72C VA: 0x242C72C
	public void .ctor() { }

	// RVA: 0x242C8C8 Offset: 0x242C8C8 VA: 0x242C8C8 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x242C8D0 Offset: 0x242C8D0 VA: 0x242C8D0 Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x242C8E8 Offset: 0x242C8E8 VA: 0x242C8E8 Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x242C908 Offset: 0x242C908 VA: 0x242C908 Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x242C920 Offset: 0x242C920 VA: 0x242C920 Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x242C938 Offset: 0x242C938 VA: 0x242C938 Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x242C984 Offset: 0x242C984 VA: 0x242C984 Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x242C99C Offset: 0x242C99C VA: 0x242C99C Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x242C9E8 Offset: 0x242C9E8 VA: 0x242C9E8 Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99C4C Offset: 0xD99C4C VA: 0xD99C4C
	// RVA: 0x242CA0C Offset: 0x242CA0C VA: 0x242CA0C Slot: 37
	public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: 0x242CA2C Offset: 0x242CA2C VA: 0x242CA2C Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x242CA44 Offset: 0x242CA44 VA: 0x242CA44 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x242CA90 Offset: 0x242CA90 VA: 0x242CA90 Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x242CAA8 Offset: 0x242CAA8 VA: 0x242CAA8 Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	// RVA: 0x242CAC0 Offset: 0x242CAC0 VA: 0x242CAC0 Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99C60 Offset: 0xD99C60 VA: 0xD99C60
	// RVA: 0x242CB34 Offset: 0x242CB34 VA: 0x242CB34 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x242CB58 Offset: 0x242CB58 VA: 0x242CB58 Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x242CB7C Offset: 0x242CB7C VA: 0x242CB7C Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x242CBA0 Offset: 0x242CBA0 VA: 0x242CBA0 Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x242CD18 Offset: 0x242CD18 VA: 0x242CD18 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x242CD30 Offset: 0x242CD30 VA: 0x242CD30
	internal static string[] EraNames() { }

	// RVA: 0x242CE50 Offset: 0x242CE50 VA: 0x242CE50
	internal static string[] AbbrevEraNames() { }

	// RVA: 0x242CF70 Offset: 0x242CF70 VA: 0x242CF70
	internal static string[] EnglishEraNames() { }

	// RVA: 0x242D090 Offset: 0x242D090 VA: 0x242D090 Slot: 50
	internal override bool IsValidYear(int year, int era) { }

	// RVA: 0x242D0A8 Offset: 0x242D0A8 VA: 0x242D0A8 Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x242D0F0 Offset: 0x242D0F0 VA: 0x242D0F0 Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x242D25C Offset: 0x242D25C VA: 0x242D25C
	private static void .cctor() { }
}

// Namespace: System.Globalization
[Serializable]
