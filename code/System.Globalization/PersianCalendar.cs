// namespace: System.Globalization
// kind: class
// source: dump.cs lines 69481-69618

public class PersianCalendar : Calendar // TypeDefIndex: 686
{
	// Fields
	public static readonly int PersianEra; // 0x0
	internal static long PersianEpoch; // 0x8
	private const int ApproximateHalfYear = 180;
	internal const int DatePartYear = 0;
	internal const int DatePartDayOfYear = 1;
	internal const int DatePartMonth = 2;
	internal const int DatePartDay = 3;
	internal const int MonthsPerYear = 12;
	internal static int[] DaysToMonth; // 0x10
	internal const int MaxCalendarYear = 9378;
	internal const int MaxCalendarMonth = 10;
	internal const int MaxCalendarDay = 13;
	internal static DateTime minDate; // 0x18
	internal static DateTime maxDate; // 0x20
	private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 1410;

	// Properties
	public override DateTime MinSupportedDateTime { get; }
	public override DateTime MaxSupportedDateTime { get; }
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal override int BaseCalendarID { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x2432E30 Offset: 0x2432E30 VA: 0x2432E30 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x2432E98 Offset: 0x2432E98 VA: 0x2432E98 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x2432F00 Offset: 0x2432F00 VA: 0x2432F00 Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x2432F08 Offset: 0x2432F08 VA: 0x2432F08
	public void .ctor() { }

	// RVA: 0x2432F10 Offset: 0x2432F10 VA: 0x2432F10 Slot: 8
	internal override int get_BaseCalendarID() { }

	// RVA: 0x2432F18 Offset: 0x2432F18 VA: 0x2432F18 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x2432F20 Offset: 0x2432F20 VA: 0x2432F20
	private long GetAbsoluteDatePersian(int year, int month, int day) { }

	// RVA: 0x24330FC Offset: 0x24330FC VA: 0x24330FC
	internal static void CheckTicksRange(long ticks) { }

	// RVA: 0x24332DC Offset: 0x24332DC VA: 0x24332DC
	internal static void CheckEraRange(int era) { }

	// RVA: 0x24333B0 Offset: 0x24333B0 VA: 0x24333B0
	internal static void CheckYearRange(int year, int era) { }

	// RVA: 0x2433518 Offset: 0x2433518 VA: 0x2433518
	internal static void CheckYearMonthRange(int year, int month, int era) { }

	// RVA: 0x24336B0 Offset: 0x24336B0 VA: 0x24336B0
	private static int MonthFromOrdinalDay(int ordinalDay) { }

	// RVA: 0x2433064 Offset: 0x2433064 VA: 0x2433064
	private static int DaysInPreviousMonths(int month) { }

	// RVA: 0x2433764 Offset: 0x2433764 VA: 0x2433764
	internal int GetDatePart(long ticks, int part) { }

	// RVA: 0x24339C8 Offset: 0x24339C8 VA: 0x24339C8 Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x2433C88 Offset: 0x2433C88 VA: 0x2433C88 Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x2433CA0 Offset: 0x2433CA0 VA: 0x2433CA0 Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x2433CDC Offset: 0x2433CDC VA: 0x2433CDC Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x2433D50 Offset: 0x2433D50 VA: 0x2433D50 Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x2433D8C Offset: 0x2433D8C VA: 0x2433D8C Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x2433EC8 Offset: 0x2433EC8 VA: 0x2433EC8 Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x2433FC8 Offset: 0x2433FC8 VA: 0x2433FC8 Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x2434058 Offset: 0x2434058 VA: 0x2434058 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x2434100 Offset: 0x2434100 VA: 0x2434100 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x243413C Offset: 0x243413C VA: 0x243413C Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x24341C8 Offset: 0x24341C8 VA: 0x24341C8 Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x2434204 Offset: 0x2434204 VA: 0x2434204 Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	// RVA: 0x24343B0 Offset: 0x24343B0 VA: 0x24343B0 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x243442C Offset: 0x243442C VA: 0x243442C Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x24344B0 Offset: 0x24344B0 VA: 0x24344B0 Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x243456C Offset: 0x243456C VA: 0x243456C Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x2434788 Offset: 0x2434788 VA: 0x2434788 Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x24347D0 Offset: 0x24347D0 VA: 0x24347D0 Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x2434920 Offset: 0x2434920 VA: 0x2434920 Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x2434AA4 Offset: 0x2434AA4 VA: 0x2434AA4
	private static void .cctor() { }
}

// Namespace: System.Globalization
[Serializable]
