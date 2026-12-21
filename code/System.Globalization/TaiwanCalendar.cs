// namespace: System.Globalization
// kind: class
// source: dump.cs lines 73173-73283

public class TaiwanCalendar : Calendar // TypeDefIndex: 732
{
	// Fields
	internal static EraInfo[] taiwanEraInfo; // 0x0
	internal static Calendar s_defaultInstance; // 0x8
	internal GregorianCalendarHelper helper; // 0x20
	internal static readonly DateTime calendarMinValue; // 0x10
	private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 99;

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C6F0 Offset: 0xD9C6F0 VA: 0xD9C6F0
	public override DateTime MinSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C704 Offset: 0xD9C704 VA: 0xD9C704
	public override DateTime MaxSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C718 Offset: 0xD9C718 VA: 0xD9C718
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x2436884 Offset: 0x2436884 VA: 0x2436884
	internal static Calendar GetDefaultInstance() { }

	// RVA: 0x2436AF0 Offset: 0x2436AF0 VA: 0x2436AF0 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x2436B58 Offset: 0x2436B58 VA: 0x2436B58 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x2436BC0 Offset: 0x2436BC0 VA: 0x2436BC0 Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x2436954 Offset: 0x2436954 VA: 0x2436954
	public void .ctor() { }

	// RVA: 0x2436BC8 Offset: 0x2436BC8 VA: 0x2436BC8 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x2436BD0 Offset: 0x2436BD0 VA: 0x2436BD0 Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x2436BE8 Offset: 0x2436BE8 VA: 0x2436BE8 Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x2436C08 Offset: 0x2436C08 VA: 0x2436C08 Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x2436C20 Offset: 0x2436C20 VA: 0x2436C20 Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x2436C38 Offset: 0x2436C38 VA: 0x2436C38 Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x2436C84 Offset: 0x2436C84 VA: 0x2436C84 Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x2436C9C Offset: 0x2436C9C VA: 0x2436C9C Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x2436CE8 Offset: 0x2436CE8 VA: 0x2436CE8 Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99D28 Offset: 0xD99D28 VA: 0xD99D28
	// RVA: 0x2436D0C Offset: 0x2436D0C VA: 0x2436D0C Slot: 37
	public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: 0x2436D2C Offset: 0x2436D2C VA: 0x2436D2C Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x2436D44 Offset: 0x2436D44 VA: 0x2436D44 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x2436D90 Offset: 0x2436D90 VA: 0x2436D90 Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x2436DA8 Offset: 0x2436DA8 VA: 0x2436DA8 Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	// RVA: 0x2436DC0 Offset: 0x2436DC0 VA: 0x2436DC0 Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99D3C Offset: 0xD99D3C VA: 0xD99D3C
	// RVA: 0x2436E34 Offset: 0x2436E34 VA: 0x2436E34 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x2436E58 Offset: 0x2436E58 VA: 0x2436E58 Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x2436E7C Offset: 0x2436E7C VA: 0x2436E7C Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x2436EA0 Offset: 0x2436EA0 VA: 0x2436EA0 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x2436EB8 Offset: 0x2436EB8 VA: 0x2436EB8 Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x2436F00 Offset: 0x2436F00 VA: 0x2436F00 Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x243706C Offset: 0x243706C VA: 0x243706C Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x24371E4 Offset: 0x24371E4 VA: 0x24371E4
	private static void .cctor() { }
}

// Namespace: System.Globalization
[Serializable]
