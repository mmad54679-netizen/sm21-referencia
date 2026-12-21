// namespace: System.Globalization
// kind: class
// source: dump.cs lines 74163-74306

public class UmAlQuraCalendar : Calendar // TypeDefIndex: 751
{
	// Fields
	internal const int MinCalendarYear = 1318;
	internal const int MaxCalendarYear = 1500;
	private static readonly UmAlQuraCalendar.DateMapping[] HijriYearInfo; // 0x0
	public const int UmAlQuraEra = 1;
	internal const int DateCycle = 30;
	internal const int DatePartYear = 0;
	internal const int DatePartDayOfYear = 1;
	internal const int DatePartMonth = 2;
	internal const int DatePartDay = 3;
	internal static DateTime minDate; // 0x8
	internal static DateTime maxDate; // 0x10
	private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 1451;

	// Properties
	public override DateTime MinSupportedDateTime { get; }
	public override DateTime MaxSupportedDateTime { get; }
	public override CalendarAlgorithmType AlgorithmType { get; }
	internal override int BaseCalendarID { get; }
	internal override int ID { get; }
	protected override int DaysInYearBeforeMinSupportedYear { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x1E17688 Offset: 0x1E17688 VA: 0x1E17688
	private static UmAlQuraCalendar.DateMapping[] InitDateMapping() { }

	// RVA: 0x1E17830 Offset: 0x1E17830 VA: 0x1E17830 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x1E17898 Offset: 0x1E17898 VA: 0x1E17898 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x1E17900 Offset: 0x1E17900 VA: 0x1E17900 Slot: 9
	public override CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x1E17908 Offset: 0x1E17908 VA: 0x1E17908
	public void .ctor() { }

	// RVA: 0x1E17910 Offset: 0x1E17910 VA: 0x1E17910 Slot: 8
	internal override int get_BaseCalendarID() { }

	// RVA: 0x1E17918 Offset: 0x1E17918 VA: 0x1E17918 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x1E17920 Offset: 0x1E17920 VA: 0x1E17920 Slot: 36
	protected override int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x1E17928 Offset: 0x1E17928 VA: 0x1E17928
	private static void ConvertHijriToGregorian(int HijriYear, int HijriMonth, int HijriDay, ref int yg, ref int mg, ref int dg) { }

	// RVA: 0x1E17A80 Offset: 0x1E17A80 VA: 0x1E17A80
	private static long GetAbsoluteDateUmAlQura(int year, int month, int day) { }

	// RVA: 0x1E17B58 Offset: 0x1E17B58 VA: 0x1E17B58
	internal static void CheckTicksRange(long ticks) { }

	// RVA: 0x1E17D38 Offset: 0x1E17D38 VA: 0x1E17D38
	internal static void CheckEraRange(int era) { }

	// RVA: 0x1E17DDC Offset: 0x1E17DDC VA: 0x1E17DDC
	internal static void CheckYearRange(int year, int era) { }

	// RVA: 0x1E17F40 Offset: 0x1E17F40 VA: 0x1E17F40
	internal static void CheckYearMonthRange(int year, int month, int era) { }

	// RVA: 0x1E18024 Offset: 0x1E18024 VA: 0x1E18024
	private static void ConvertGregorianToHijri(DateTime time, ref int HijriYear, ref int HijriMonth, ref int HijriDay) { }

	// RVA: 0x1E182A0 Offset: 0x1E182A0 VA: 0x1E182A0 Slot: 56
	internal virtual int GetDatePart(DateTime time, int part) { }

	// RVA: 0x1E1841C Offset: 0x1E1841C VA: 0x1E1841C Slot: 16
	public override DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x1E18724 Offset: 0x1E18724 VA: 0x1E18724 Slot: 19
	public override DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x1E1873C Offset: 0x1E1873C VA: 0x1E1873C Slot: 20
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x1E18750 Offset: 0x1E18750 VA: 0x1E18750 Slot: 21
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x1E187C4 Offset: 0x1E187C4 VA: 0x1E187C4 Slot: 22
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x1E187D8 Offset: 0x1E187D8 VA: 0x1E187D8 Slot: 24
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x1E188A8 Offset: 0x1E188A8 VA: 0x1E188A8
	internal static int RealGetDaysInYear(int year) { }

	// RVA: 0x1E18960 Offset: 0x1E18960 VA: 0x1E18960 Slot: 26
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x1E189DC Offset: 0x1E189DC VA: 0x1E189DC Slot: 27
	public override int GetEra(DateTime time) { }

	// RVA: 0x1E18A5C Offset: 0x1E18A5C VA: 0x1E18A5C Slot: 28
	public override int[] get_Eras() { }

	// RVA: 0x1E18AD0 Offset: 0x1E18AD0 VA: 0x1E18AD0 Slot: 32
	public override int GetMonth(DateTime time) { }

	// RVA: 0x1E18AE4 Offset: 0x1E18AE4 VA: 0x1E18AE4 Slot: 34
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x1E18B60 Offset: 0x1E18B60 VA: 0x1E18B60 Slot: 38
	public override int GetYear(DateTime time) { }

	// RVA: 0x1E18B74 Offset: 0x1E18B74 VA: 0x1E18B74 Slot: 40
	public override bool IsLeapDay(int year, int month, int day, int era) { }

	// RVA: 0x1E18D24 Offset: 0x1E18D24 VA: 0x1E18D24 Slot: 44
	public override int GetLeapMonth(int year, int era) { }

	// RVA: 0x1E18DA0 Offset: 0x1E18DA0 VA: 0x1E18DA0 Slot: 42
	public override bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x1E18E24 Offset: 0x1E18E24 VA: 0x1E18E24 Slot: 46
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x1E18EAC Offset: 0x1E18EAC VA: 0x1E18EAC Slot: 48
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x1E19124 Offset: 0x1E19124 VA: 0x1E19124 Slot: 53
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x1E1916C Offset: 0x1E1916C VA: 0x1E1916C Slot: 54
	public override void set_TwoDigitYearMax(int value) { }

	// RVA: 0x1E192C0 Offset: 0x1E192C0 VA: 0x1E192C0 Slot: 55
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x1E19444 Offset: 0x1E19444 VA: 0x1E19444
	private static void .cctor() { }
}

// Namespace: 
