// namespace: System.Globalization
// kind: class
// source: dump.cs lines 72017-72167

public class HijriCalendar : Calendar // TypeDefIndex: 722
{
	// Fields
	public static readonly int HijriEra; // 0x0
	internal const int DatePartYear = 0;
	internal const int DatePartDayOfYear = 1;
	internal const int DatePartMonth = 2;
	internal const int DatePartDay = 3;
	internal const int MinAdvancedHijri = -2;
	internal const int MaxAdvancedHijri = 2;
	internal static readonly int[] HijriMonthDays; // 0x8
	private const string HijriAdvanceRegKeyEntry = "AddHijriDate";
	private int m_HijriAdvance; // 0x1C
	internal const int MaxCalendarYear = 9666;
	internal const int MaxCalendarMonth = 4;
	internal const int MaxCalendarDay = 3;
	internal static readonly DateTime calendarMinValue; // 0x10
	internal static readonly DateTime calendarMaxValue; // 0x18
	private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 1451;

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C5D8 Offset: 0xD9C5D8 VA: 0xD9C5D8
	public override DateTime MinSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C5EC Offset: 0xD9C5EC VA: 0xD9C5EC
	public override DateTime MaxSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C600 Offset: 0xD9C600 VA: 0xD9C600
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal override int ID { get; }
	protected override int DaysInYearBeforeMinSupportedYear { get; }
	public int HijriAdjustment { get; set; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x2428DBC Offset: 0x2428DBC VA: 0x2428DBC Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x2428E24 Offset: 0x2428E24 VA: 0x2428E24 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x2428E8C Offset: 0x2428E8C VA: 0x2428E8C Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x2428E94 Offset: 0x2428E94 VA: 0x2428E94
	public void .ctor() { }

	// RVA: 0x2428EA4 Offset: 0x2428EA4 VA: 0x2428EA4 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x2428EAC Offset: 0x2428EAC VA: 0x2428EAC Slot: 36
	protected override int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x2428EB4 Offset: 0x2428EB4 VA: 0x2428EB4
	private long GetAbsoluteDateHijri(int y, int m, int d) { }

	// RVA: 0x2428F94 Offset: 0x2428F94 VA: 0x2428F94
	private long DaysUpToHijriYear(int HijriYear) { }

	// RVA: 0x2429054 Offset: 0x2429054 VA: 0x2429054
	public int get_HijriAdjustment() { }

	// RVA: 0x24290D4 Offset: 0x24290D4 VA: 0x24290D4
	public void set_HijriAdjustment(int value) { }

	// RVA: 0x24290CC Offset: 0x24290CC VA: 0x24290CC
	private static int GetAdvanceHijriDate() { }

	// RVA: 0x2429220 Offset: 0x2429220 VA: 0x2429220
	internal static void CheckTicksRange(long ticks) { }

	// RVA: 0x2429414 Offset: 0x2429414 VA: 0x2429414
	internal static void CheckEraRange(int era) { }

	// RVA: 0x24294E8 Offset: 0x24294E8 VA: 0x24294E8
	internal static void CheckYearRange(int year, int era) { }

	// RVA: 0x2429650 Offset: 0x2429650 VA: 0x2429650
	internal static void CheckYearMonthRange(int year, int month, int era) { }

	// RVA: 0x24297E8 Offset: 0x24297E8 VA: 0x24297E8 Slot: 56
	internal virtual int GetDatePart(long ticks, int part) { }

	// RVA: 0x2429A8C Offset: 0x2429A8C VA: 0x2429A8C Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x2429D74 Offset: 0x2429D74 VA: 0x2429D74 Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x2429D8C Offset: 0x2429D8C VA: 0x2429D8C Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x2429DD4 Offset: 0x2429DD4 VA: 0x2429DD4 Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x2429E48 Offset: 0x2429E48 VA: 0x2429E48 Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x2429E90 Offset: 0x2429E90 VA: 0x2429E90 Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x2429F6C Offset: 0x2429F6C VA: 0x2429F6C Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x242A010 Offset: 0x242A010 VA: 0x242A010 Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x242A0A0 Offset: 0x242A0A0 VA: 0x242A0A0 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x242A148 Offset: 0x242A148 VA: 0x242A148 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x242A190 Offset: 0x242A190 VA: 0x242A190 Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x242A20C Offset: 0x242A20C VA: 0x242A20C Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x242A254 Offset: 0x242A254 VA: 0x242A254 Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99C38 Offset: 0xD99C38 VA: 0xD99C38
	// RVA: 0x242A400 Offset: 0x242A400 VA: 0x242A400 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x242A47C Offset: 0x242A47C VA: 0x242A47C Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x242A500 Offset: 0x242A500 VA: 0x242A500 Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x242A5B0 Offset: 0x242A5B0 VA: 0x242A5B0 Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x242A7D0 Offset: 0x242A7D0 VA: 0x242A7D0 Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x242A818 Offset: 0x242A818 VA: 0x242A818 Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x242A968 Offset: 0x242A968 VA: 0x242A968 Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x242AAEC Offset: 0x242AAEC VA: 0x242AAEC
	private static void .cctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD9029C Offset: 0xD9029C VA: 0xD9029C
[Serializable]
