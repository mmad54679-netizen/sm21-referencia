// namespace: System.Globalization
// kind: class
// source: dump.cs lines 73637-73742

public class ThaiBuddhistCalendar : Calendar // TypeDefIndex: 736
{
	// Fields
	internal static EraInfo[] thaiBuddhistEraInfo; // 0x0
	public const int ThaiBuddhistEra = 1;
	internal GregorianCalendarHelper helper; // 0x20
	private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 2572;

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C77C Offset: 0xD9C77C VA: 0xD9C77C
	public override DateTime MinSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C790 Offset: 0xD9C790 VA: 0xD9C790
	public override DateTime MaxSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C7A4 Offset: 0xD9C7A4 VA: 0xD9C7A4
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x1E0F6FC Offset: 0x1E0F6FC VA: 0x1E0F6FC Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x1E0F764 Offset: 0x1E0F764 VA: 0x1E0F764 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x1E0F7CC Offset: 0x1E0F7CC VA: 0x1E0F7CC Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x1E0F7D4 Offset: 0x1E0F7D4 VA: 0x1E0F7D4
	public void .ctor() { }

	// RVA: 0x1E0F87C Offset: 0x1E0F87C VA: 0x1E0F87C Slot: 7
	internal override int get_ID() { }

	// RVA: 0x1E0F884 Offset: 0x1E0F884 VA: 0x1E0F884 Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x1E0F8A0 Offset: 0x1E0F8A0 VA: 0x1E0F8A0 Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x1E0F8BC Offset: 0x1E0F8BC VA: 0x1E0F8BC Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x1E0F8D8 Offset: 0x1E0F8D8 VA: 0x1E0F8D8 Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x1E0F8F4 Offset: 0x1E0F8F4 VA: 0x1E0F8F4 Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x1E0F910 Offset: 0x1E0F910 VA: 0x1E0F910 Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x1E0F92C Offset: 0x1E0F92C VA: 0x1E0F92C Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x1E0F948 Offset: 0x1E0F948 VA: 0x1E0F948 Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99DEC Offset: 0xD99DEC VA: 0xD99DEC
	// RVA: 0x1E0F964 Offset: 0x1E0F964 VA: 0x1E0F964 Slot: 37
	public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: 0x1E0F984 Offset: 0x1E0F984 VA: 0x1E0F984 Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x1E0F9A0 Offset: 0x1E0F9A0 VA: 0x1E0F9A0 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x1E0F9BC Offset: 0x1E0F9BC VA: 0x1E0F9BC Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x1E0F9D8 Offset: 0x1E0F9D8 VA: 0x1E0F9D8 Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	// RVA: 0x1E0F9F4 Offset: 0x1E0F9F4 VA: 0x1E0F9F4 Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99E00 Offset: 0xD99E00 VA: 0xD99E00
	// RVA: 0x1E0FA10 Offset: 0x1E0FA10 VA: 0x1E0FA10 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x1E0FA2C Offset: 0x1E0FA2C VA: 0x1E0FA2C Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x1E0FA48 Offset: 0x1E0FA48 VA: 0x1E0FA48 Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x1E0FA70 Offset: 0x1E0FA70 VA: 0x1E0FA70 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x1E0FA8C Offset: 0x1E0FA8C VA: 0x1E0FA8C Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x1E0FAD4 Offset: 0x1E0FAD4 VA: 0x1E0FAD4 Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x1E0FC40 Offset: 0x1E0FC40 VA: 0x1E0FC40 Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x1E0FD1C Offset: 0x1E0FD1C VA: 0x1E0FD1C
	private static void .cctor() { }
}

// Namespace: System.Globalization
