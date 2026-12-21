// namespace: System.Globalization
// kind: class
// source: dump.cs lines 71254-71418

public abstract class EastAsianLunisolarCalendar : Calendar // TypeDefIndex: 708
{
	// Fields
	internal const int LeapMonth = 0;
	internal const int Jan1Month = 1;
	internal const int Jan1Date = 2;
	internal const int nDaysPerMonth = 3;
	internal static readonly int[] DaysToMonth365; // 0x0
	internal static readonly int[] DaysToMonth366; // 0x8
	internal const int DatePartYear = 0;
	internal const int DatePartDayOfYear = 1;
	internal const int DatePartMonth = 2;
	internal const int DatePartDay = 3;
	internal const int MaxCalendarMonth = 13;
	internal const int MaxCalendarDay = 30;
	private const int DEFAULT_GREGORIAN_TWO_DIGIT_YEAR_MAX = 2029;

	// Properties
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal abstract int MinCalendarYear { get; }
	internal abstract int MaxCalendarYear { get; }
	internal abstract EraInfo[] CalEraInfo { get; }
	internal abstract DateTime MinDate { get; }
	internal abstract DateTime MaxDate { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x1D1B100 Offset: 0x1D1B100 VA: 0x1D1B100 Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x1D1B108 Offset: 0x1D1B108 VA: 0x1D1B108 Slot: 56
	public virtual int GetSexagenaryYear(DateTime time) { }

	// RVA: 0x1D1B444 Offset: 0x1D1B444 VA: 0x1D1B444
	public int GetCelestialStem(int sexagenaryYear) { }

	// RVA: 0x1D1B5B0 Offset: 0x1D1B5B0 VA: 0x1D1B5B0
	public int GetTerrestrialBranch(int sexagenaryYear) { }

	// RVA: -1 Offset: -1 Slot: 57
	internal abstract int GetYearInfo(int LunarYear, int Index);

	// RVA: -1 Offset: -1 Slot: 58
	internal abstract int GetYear(int year, DateTime time);

	// RVA: -1 Offset: -1 Slot: 59
	internal abstract int GetGregorianYear(int year, int era);

	// RVA: -1 Offset: -1 Slot: 60
	internal abstract int get_MinCalendarYear();

	// RVA: -1 Offset: -1 Slot: 61
	internal abstract int get_MaxCalendarYear();

	// RVA: -1 Offset: -1 Slot: 62
	internal abstract EraInfo[] get_CalEraInfo();

	// RVA: -1 Offset: -1 Slot: 63
	internal abstract DateTime get_MinDate();

	// RVA: -1 Offset: -1 Slot: 64
	internal abstract DateTime get_MaxDate();

	// RVA: 0x1D1B71C Offset: 0x1D1B71C VA: 0x1D1B71C
	internal int MinEraCalendarYear(int era) { }

	// RVA: 0x1D1B8F0 Offset: 0x1D1B8F0 VA: 0x1D1B8F0
	internal int MaxEraCalendarYear(int era) { }

	// RVA: 0x1D1BAC4 Offset: 0x1D1BAC4 VA: 0x1D1BAC4
	internal void .ctor() { }

	// RVA: 0x1D1B198 Offset: 0x1D1B198 VA: 0x1D1B198
	internal void CheckTicksRange(long ticks) { }

	// RVA: 0x1D1BACC Offset: 0x1D1BACC VA: 0x1D1BACC
	internal void CheckEraRange(int era) { }

	// RVA: 0x1D1BBF4 Offset: 0x1D1BBF4 VA: 0x1D1BBF4
	internal int CheckYearRange(int year, int era) { }

	// RVA: 0x1D1BDC4 Offset: 0x1D1BDC4 VA: 0x1D1BDC4
	internal int CheckYearMonthRange(int year, int month, int era) { }

	// RVA: 0x1D1BEC8 Offset: 0x1D1BEC8 VA: 0x1D1BEC8
	internal int InternalGetDaysInMonth(int year, int month) { }

	// RVA: 0x1D1BF0C Offset: 0x1D1BF0C VA: 0x1D1BF0C Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x1D1BF64 Offset: 0x1D1BF64 VA: 0x1D1BF64
	private static int GregorianIsLeapYear(int y) { }

	// RVA: 0x1D1BFBC Offset: 0x1D1BFBC VA: 0x1D1BFBC Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x1D1C50C Offset: 0x1D1C50C VA: 0x1D1C50C
	internal void GregorianToLunar(int nSYear, int nSMonth, int nSDate, ref int nLYear, ref int nLMonth, ref int nLDate) { }

	// RVA: 0x1D1C228 Offset: 0x1D1C228 VA: 0x1D1C228
	internal bool LunarToGregorian(int nLYear, int nLMonth, int nLDate, ref int nSolarYear, ref int nSolarMonth, ref int nSolarDay) { }

	// RVA: 0x1D1C86C Offset: 0x1D1C86C VA: 0x1D1C86C
	internal DateTime LunarToTime(DateTime time, int year, int month, int day) { }

	// RVA: 0x1D1B340 Offset: 0x1D1B340 VA: 0x1D1B340
	internal void TimeToLunar(DateTime time, ref int year, ref int month, ref int day) { }

	// RVA: 0x1D1C9AC Offset: 0x1D1C9AC VA: 0x1D1C9AC Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x1D1CCFC Offset: 0x1D1CCFC VA: 0x1D1CCFC Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x1D1CE88 Offset: 0x1D1CE88 VA: 0x1D1CE88 Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x1D1CF60 Offset: 0x1D1CF60 VA: 0x1D1CF60 Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x1D1CFC4 Offset: 0x1D1CFC4 VA: 0x1D1CFC4 Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x1D1D070 Offset: 0x1D1D070 VA: 0x1D1D070 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x1D1D0D4 Offset: 0x1D1D0D4 VA: 0x1D1D0D4 Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x1D1D150 Offset: 0x1D1D150 VA: 0x1D1D150 Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x1D1D1E0 Offset: 0x1D1D1E0 VA: 0x1D1D1E0 Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x1D1D228 Offset: 0x1D1D228 VA: 0x1D1D228 Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	// RVA: 0x1D1D410 Offset: 0x1D1D410 VA: 0x1D1D410 Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x1D1D468 Offset: 0x1D1D468 VA: 0x1D1D468 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x1D1CCD0 Offset: 0x1D1CCD0 VA: 0x1D1CCD0
	internal bool InternalIsLeapYear(int year) { }

	// RVA: 0x1D1D4AC Offset: 0x1D1D4AC VA: 0x1D1D4AC Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x1D1D4F0 Offset: 0x1D1D4F0 VA: 0x1D1D4F0 Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x1D1D57C Offset: 0x1D1D57C VA: 0x1D1D57C Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x1D1D710 Offset: 0x1D1D710 VA: 0x1D1D710 Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x1D1D7E4 Offset: 0x1D1D7E4 VA: 0x1D1D7E4
	private static void .cctor() { }
}

// Namespace: System.Globalization
