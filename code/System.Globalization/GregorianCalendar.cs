// namespace: System.Globalization
// kind: class
// source: dump.cs lines 71433-71571

public class GregorianCalendar : Calendar // TypeDefIndex: 710
{
	// Fields
	public const int ADEra = 1;
	internal const int DatePartYear = 0;
	internal const int DatePartDayOfYear = 1;
	internal const int DatePartMonth = 2;
	internal const int DatePartDay = 3;
	internal const int MaxYear = 9999;
	internal GregorianCalendarTypes m_type; // 0x1C
	internal static readonly int[] DaysToMonth365; // 0x0
	internal static readonly int[] DaysToMonth366; // 0x8
	private static Calendar s_defaultInstance; // 0x10
	private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 2029;

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C59C Offset: 0xD9C59C VA: 0xD9C59C
	public override DateTime MinSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C5B0 Offset: 0xD9C5B0 VA: 0xD9C5B0
	public override DateTime MaxSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C5C4 Offset: 0xD9C5C4 VA: 0xD9C5C4
	public override CalendarAlgorithmType AlgorithmType { get; }
	public virtual GregorianCalendarTypes CalendarType { get; set; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	[OnDeserializedAttribute] // RVA: 0xD99C14 Offset: 0xD99C14 VA: 0xD99C14
	// RVA: 0x2421068 Offset: 0x2421068 VA: 0x2421068
	private void OnDeserialized(StreamingContext ctx) { }

	// RVA: 0x242116C Offset: 0x242116C VA: 0x242116C Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x24211D4 Offset: 0x24211D4 VA: 0x24211D4 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x242123C Offset: 0x242123C VA: 0x242123C Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x2421244 Offset: 0x2421244 VA: 0x2421244
	internal static Calendar GetDefaultInstance() { }

	// RVA: 0x2421318 Offset: 0x2421318 VA: 0x2421318
	public void .ctor() { }

	// RVA: 0x2421320 Offset: 0x2421320 VA: 0x2421320
	public void .ctor(GregorianCalendarTypes type) { }

	// RVA: 0x2421480 Offset: 0x2421480 VA: 0x2421480 Slot: 56
	public virtual GregorianCalendarTypes get_CalendarType() { }

	// RVA: 0x2421488 Offset: 0x2421488 VA: 0x2421488 Slot: 57
	public virtual void set_CalendarType(GregorianCalendarTypes value) { }

	// RVA: 0x2421558 Offset: 0x2421558 VA: 0x2421558 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x2421560 Offset: 0x2421560 VA: 0x2421560 Slot: 58
	internal virtual int GetDatePart(long ticks, int part) { }

	// RVA: 0x242179C Offset: 0x242179C VA: 0x242179C
	internal static long GetAbsoluteDate(int year, int month, int day) { }

	// RVA: 0x2421994 Offset: 0x2421994 VA: 0x2421994 Slot: 59
	internal virtual long DateToTicks(int year, int month, int day) { }

	// RVA: 0x2421A24 Offset: 0x2421A24 VA: 0x2421A24 Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x2421DF4 Offset: 0x2421DF4 VA: 0x2421DF4 Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x2421E0C Offset: 0x2421E0C VA: 0x2421E0C Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x2421E54 Offset: 0x2421E54 VA: 0x2421E54 Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x2421EC8 Offset: 0x2421EC8 VA: 0x2421EC8 Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x2421F10 Offset: 0x2421F10 VA: 0x2421F10 Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x24221C0 Offset: 0x24221C0 VA: 0x24221C0 Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x2422388 Offset: 0x2422388 VA: 0x2422388 Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x2422390 Offset: 0x2422390 VA: 0x2422390 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x2422404 Offset: 0x2422404 VA: 0x2422404 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x242244C Offset: 0x242244C VA: 0x242244C Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x24225D0 Offset: 0x24225D0 VA: 0x24225D0 Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x2422618 Offset: 0x2422618 VA: 0x2422618 Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	[ComVisibleAttribute] // RVA: 0xD99C24 Offset: 0xD99C24 VA: 0xD99C24
	// RVA: 0x24229F8 Offset: 0x24229F8 VA: 0x24229F8 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x2422B7C Offset: 0x2422B7C VA: 0x2422B7C Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x2422DE4 Offset: 0x2422DE4 VA: 0x2422DE4 Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x2422FB0 Offset: 0x2422FB0 VA: 0x2422FB0 Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x24230C4 Offset: 0x24230C4 VA: 0x24230C4 Slot: 49
	internal override bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result) { }

	// RVA: 0x24231D0 Offset: 0x24231D0 VA: 0x24231D0 Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x2423218 Offset: 0x2423218 VA: 0x2423218 Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x2423368 Offset: 0x2423368 VA: 0x2423368 Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x24234CC Offset: 0x24234CC VA: 0x24234CC
	private static void .cctor() { }
}

// Namespace: System.Globalization
[Serializable]
