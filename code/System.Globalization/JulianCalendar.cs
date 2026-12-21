// namespace: System.Globalization
// kind: class
// source: dump.cs lines 72395-72522

public class JulianCalendar : Calendar // TypeDefIndex: 725
{
	// Fields
	public static readonly int JulianEra; // 0x0
	private const int DatePartYear = 0;
	private const int DatePartDayOfYear = 1;
	private const int DatePartMonth = 2;
	private const int DatePartDay = 3;
	private const int JulianDaysPerYear = 365;
	private const int JulianDaysPer4Years = 1461;
	private static readonly int[] DaysToMonth365; // 0x8
	private static readonly int[] DaysToMonth366; // 0x10
	internal int MaxYear; // 0x1C

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C650 Offset: 0xD9C650 VA: 0xD9C650
	public override DateTime MinSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C664 Offset: 0xD9C664 VA: 0xD9C664
	public override DateTime MaxSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C678 Offset: 0xD9C678 VA: 0xD9C678
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x242DA58 Offset: 0x242DA58 VA: 0x242DA58 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x242DAC0 Offset: 0x242DAC0 VA: 0x242DAC0 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x242DB28 Offset: 0x242DB28 VA: 0x242DB28 Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x242DB30 Offset: 0x242DB30 VA: 0x242DB30
	public void .ctor() { }

	// RVA: 0x242DB64 Offset: 0x242DB64 VA: 0x242DB64 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x242DB6C Offset: 0x242DB6C VA: 0x242DB6C
	internal static void CheckEraRange(int era) { }

	// RVA: 0x242DC40 Offset: 0x242DC40 VA: 0x242DC40
	internal void CheckYearEraRange(int year, int era) { }

	// RVA: 0x242DDB0 Offset: 0x242DDB0 VA: 0x242DDB0
	internal static void CheckMonthRange(int month) { }

	// RVA: 0x242DE58 Offset: 0x242DE58 VA: 0x242DE58
	internal static void CheckDayRange(int year, int month, int day) { }

	// RVA: 0x242E084 Offset: 0x242E084 VA: 0x242E084
	internal static int GetDatePart(long ticks, int part) { }

	// RVA: 0x242E230 Offset: 0x242E230 VA: 0x242E230
	internal static long DateToTicks(int year, int month, int day) { }

	// RVA: 0x242E340 Offset: 0x242E340 VA: 0x242E340 Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x242E6FC Offset: 0x242E6FC VA: 0x242E6FC Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x242E714 Offset: 0x242E714 VA: 0x242E714 Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x242E794 Offset: 0x242E794 VA: 0x242E794 Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x242E808 Offset: 0x242E808 VA: 0x242E808 Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x242E888 Offset: 0x242E888 VA: 0x242E888 Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x242E9A8 Offset: 0x242E9A8 VA: 0x242E9A8 Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x242E9D4 Offset: 0x242E9D4 VA: 0x242E9D4 Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x242EA3C Offset: 0x242EA3C VA: 0x242EA3C Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x242EABC Offset: 0x242EABC VA: 0x242EABC Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x242EB64 Offset: 0x242EB64 VA: 0x242EB64 Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x242EB7C Offset: 0x242EB7C VA: 0x242EB7C Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x242EBFC Offset: 0x242EBFC VA: 0x242EBFC Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99C74 Offset: 0xD99C74 VA: 0xD99C74
	// RVA: 0x242ED10 Offset: 0x242ED10 VA: 0x242ED10 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x242ED28 Offset: 0x242ED28 VA: 0x242ED28 Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x242EDC0 Offset: 0x242EDC0 VA: 0x242EDC0 Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x242EDE8 Offset: 0x242EDE8 VA: 0x242EDE8 Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x242F054 Offset: 0x242F054 VA: 0x242F054 Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x242F05C Offset: 0x242F05C VA: 0x242F05C Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x242F1B0 Offset: 0x242F1B0 VA: 0x242F1B0 Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x242F314 Offset: 0x242F314 VA: 0x242F314
	private static void .cctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD902C4 Offset: 0xD902C4 VA: 0xD902C4
[Serializable]
