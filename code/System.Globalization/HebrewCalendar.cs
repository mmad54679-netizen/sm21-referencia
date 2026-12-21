// namespace: System.Globalization
// kind: class
// source: dump.cs lines 71749-71892

public class HebrewCalendar : Calendar // TypeDefIndex: 714
{
	// Fields
	public static readonly int HebrewEra; // 0x0
	internal const int DatePartYear = 0;
	internal const int DatePartDayOfYear = 1;
	internal const int DatePartMonth = 2;
	internal const int DatePartDay = 3;
	internal const int DatePartDayOfWeek = 4;
	private const int HebrewYearOf1AD = 3760;
	private const int FirstGregorianTableYear = 1583;
	private const int LastGregorianTableYear = 2239;
	private const int TABLESIZE = 656;
	private const int MinHebrewYear = 5343;
	private const int MaxHebrewYear = 5999;
	private static readonly int[] HebrewTable; // 0x8
	private static readonly int[,] LunarMonthLen; // 0x10
	internal static readonly DateTime calendarMinValue; // 0x18
	internal static readonly DateTime calendarMaxValue; // 0x20
	private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 5790;

	// Properties
	public override DateTime MinSupportedDateTime { get; }
	public override DateTime MaxSupportedDateTime { get; }
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x2425568 Offset: 0x2425568 VA: 0x2425568 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x24255D0 Offset: 0x24255D0 VA: 0x24255D0 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x2425638 Offset: 0x2425638 VA: 0x2425638 Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x2425640 Offset: 0x2425640 VA: 0x2425640
	public void .ctor() { }

	// RVA: 0x2425648 Offset: 0x2425648 VA: 0x2425648 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x2425650 Offset: 0x2425650 VA: 0x2425650
	private static void CheckHebrewYearValue(int y, int era, string varName) { }

	// RVA: 0x2425888 Offset: 0x2425888 VA: 0x2425888
	private void CheckHebrewMonthValue(int year, int month, int era) { }

	// RVA: 0x24259EC Offset: 0x24259EC VA: 0x24259EC
	private void CheckHebrewDayValue(int year, int month, int day, int era) { }

	// RVA: 0x24257B4 Offset: 0x24257B4 VA: 0x24257B4
	internal static void CheckEraRange(int era) { }

	// RVA: 0x2425B60 Offset: 0x2425B60 VA: 0x2425B60
	private static void CheckTicksRange(long ticks) { }

	// RVA: 0x2425D54 Offset: 0x2425D54 VA: 0x2425D54
	internal static int GetResult(HebrewCalendar.__DateBuffer result, int part) { }

	// RVA: 0x2425E2C Offset: 0x2425E2C VA: 0x2425E2C
	internal static int GetLunarMonthDay(int gregorianYear, HebrewCalendar.__DateBuffer lunarDate) { }

	// RVA: 0x2425FB0 Offset: 0x2425FB0 VA: 0x2425FB0 Slot: 56
	internal virtual int GetDatePart(long ticks, int part) { }

	// RVA: 0x242645C Offset: 0x242645C VA: 0x242645C Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x24267EC Offset: 0x24267EC VA: 0x24267EC Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x2426A24 Offset: 0x2426A24 VA: 0x2426A24 Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x2426A6C Offset: 0x2426A6C VA: 0x2426A6C Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x2426AE0 Offset: 0x2426AE0 VA: 0x2426AE0
	internal static int GetHebrewYearType(int year, int era) { }

	// RVA: 0x2426BA0 Offset: 0x2426BA0 VA: 0x2426BA0 Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x2426C84 Offset: 0x2426C84 VA: 0x2426C84 Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x2426DDC Offset: 0x2426DDC VA: 0x2426DDC Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x2426E70 Offset: 0x2426E70 VA: 0x2426E70 Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x2426ED8 Offset: 0x2426ED8 VA: 0x2426ED8 Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x2426F80 Offset: 0x2426F80 VA: 0x2426F80 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x2426FC8 Offset: 0x2426FC8 VA: 0x2426FC8 Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x2426FF4 Offset: 0x2426FF4 VA: 0x2426FF4 Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x242703C Offset: 0x242703C VA: 0x242703C Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	// RVA: 0x2427100 Offset: 0x2427100 VA: 0x2427100 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x242712C Offset: 0x242712C VA: 0x242712C Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x242719C Offset: 0x242719C VA: 0x242719C Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x2427258 Offset: 0x2427258 VA: 0x2427258
	private static int GetDayDifference(int lunarYearType, int month1, int day1, int month2, int day2) { }

	// RVA: 0x24273D8 Offset: 0x24273D8 VA: 0x24273D8
	private static DateTime HebrewToGregorian(int hebrewYear, int hebrewMonth, int hebrewDay, int hour, int minute, int second, int millisecond) { }

	// RVA: 0x2427598 Offset: 0x2427598 VA: 0x2427598 Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x24276C0 Offset: 0x24276C0 VA: 0x24276C0 Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x2427708 Offset: 0x2427708 VA: 0x2427708 Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x24277AC Offset: 0x24277AC VA: 0x24277AC Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x2427934 Offset: 0x2427934 VA: 0x2427934
	private static void .cctor() { }
}

// Namespace: 
