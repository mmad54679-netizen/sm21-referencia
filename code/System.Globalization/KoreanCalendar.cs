// namespace: System.Globalization
// kind: class
// source: dump.cs lines 72523-72629

public class KoreanCalendar : Calendar // TypeDefIndex: 726
{
	// Fields
	public const int KoreanEra = 1;
	internal static EraInfo[] koreanEraInfo; // 0x0
	internal GregorianCalendarHelper helper; // 0x20
	private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 4362;

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C68C Offset: 0xD9C68C VA: 0xD9C68C
	public override DateTime MinSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C6A0 Offset: 0xD9C6A0 VA: 0xD9C6A0
	public override DateTime MaxSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C6B4 Offset: 0xD9C6B4 VA: 0xD9C6B4
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x242F3D8 Offset: 0x242F3D8 VA: 0x242F3D8 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x242F440 Offset: 0x242F440 VA: 0x242F440 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x242F4A8 Offset: 0x242F4A8 VA: 0x242F4A8 Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x242F4B0 Offset: 0x242F4B0 VA: 0x242F4B0
	public void .ctor() { }

	// RVA: 0x242F64C Offset: 0x242F64C VA: 0x242F64C Slot: 7
	internal override int get_ID() { }

	// RVA: 0x242F654 Offset: 0x242F654 VA: 0x242F654 Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x242F66C Offset: 0x242F66C VA: 0x242F66C Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x242F68C Offset: 0x242F68C VA: 0x242F68C Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x242F6A4 Offset: 0x242F6A4 VA: 0x242F6A4 Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x242F6BC Offset: 0x242F6BC VA: 0x242F6BC Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x242F708 Offset: 0x242F708 VA: 0x242F708 Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x242F720 Offset: 0x242F720 VA: 0x242F720 Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x242F76C Offset: 0x242F76C VA: 0x242F76C Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99C88 Offset: 0xD99C88 VA: 0xD99C88
	// RVA: 0x242F790 Offset: 0x242F790 VA: 0x242F790 Slot: 37
	public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: 0x242F7B0 Offset: 0x242F7B0 VA: 0x242F7B0 Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x242F7C8 Offset: 0x242F7C8 VA: 0x242F7C8 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x242F814 Offset: 0x242F814 VA: 0x242F814 Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x242F82C Offset: 0x242F82C VA: 0x242F82C Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	// RVA: 0x242F844 Offset: 0x242F844 VA: 0x242F844 Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99C9C Offset: 0xD99C9C VA: 0xD99C9C
	// RVA: 0x242F8B8 Offset: 0x242F8B8 VA: 0x242F8B8 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x242F8DC Offset: 0x242F8DC VA: 0x242F8DC Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x242F900 Offset: 0x242F900 VA: 0x242F900 Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x242F924 Offset: 0x242F924 VA: 0x242F924 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x242F93C Offset: 0x242F93C VA: 0x242F93C Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x242F984 Offset: 0x242F984 VA: 0x242F984 Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x242FAF0 Offset: 0x242FAF0 VA: 0x242FAF0 Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x242FBC8 Offset: 0x242FBC8 VA: 0x242FBC8
	private static void .cctor() { }
}

// Namespace: System.Globalization
[Serializable]
