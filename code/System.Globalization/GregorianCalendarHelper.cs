// namespace: System.Globalization
// kind: class
// source: dump.cs lines 71598-71733

internal class GregorianCalendarHelper // TypeDefIndex: 712
{
	// Fields
	internal const long TicksPerMillisecond = 10000;
	internal const long TicksPerSecond = 10000000;
	internal const long TicksPerMinute = 600000000;
	internal const long TicksPerHour = 36000000000;
	internal const long TicksPerDay = 864000000000;
	internal const int MillisPerSecond = 1000;
	internal const int MillisPerMinute = 60000;
	internal const int MillisPerHour = 3600000;
	internal const int MillisPerDay = 86400000;
	internal const int DaysPerYear = 365;
	internal const int DaysPer4Years = 1461;
	internal const int DaysPer100Years = 36524;
	internal const int DaysPer400Years = 146097;
	internal const int DaysTo10000 = 3652059;
	internal const long MaxMillis = 315537897600000;
	internal const int DatePartYear = 0;
	internal const int DatePartDayOfYear = 1;
	internal const int DatePartMonth = 2;
	internal const int DatePartDay = 3;
	internal static readonly int[] DaysToMonth365; // 0x0
	internal static readonly int[] DaysToMonth366; // 0x8
	[OptionalFieldAttribute] // RVA: 0xD96794 Offset: 0xD96794 VA: 0xD96794
	internal int m_maxYear; // 0x10
	[OptionalFieldAttribute] // RVA: 0xD967CC Offset: 0xD967CC VA: 0xD967CC
	internal int m_minYear; // 0x14
	internal Calendar m_Cal; // 0x18
	[OptionalFieldAttribute] // RVA: 0xD96804 Offset: 0xD96804 VA: 0xD96804
	internal EraInfo[] m_EraInfo; // 0x20
	[OptionalFieldAttribute] // RVA: 0xD9683C Offset: 0xD9683C VA: 0xD9683C
	internal int[] m_eras; // 0x28
	[OptionalFieldAttribute] // RVA: 0xD96874 Offset: 0xD96874 VA: 0xD96874
	internal DateTime m_minDate; // 0x30

	// Properties
	internal int MaxYear { get; }
	public int[] Eras { get; }

	// Methods

	// RVA: 0x2423580 Offset: 0x2423580 VA: 0x2423580
	internal int get_MaxYear() { }

	// RVA: 0x2423588 Offset: 0x2423588 VA: 0x2423588
	internal void .ctor(Calendar cal, EraInfo[] eraInfo) { }

	// RVA: 0x2423628 Offset: 0x2423628 VA: 0x2423628
	internal int GetGregorianYear(int year, int era) { }

	// RVA: 0x2423890 Offset: 0x2423890 VA: 0x2423890
	internal bool IsValidYear(int year, int era) { }

	// RVA: 0x2423948 Offset: 0x2423948 VA: 0x2423948 Slot: 4
	internal virtual int GetDatePart(long ticks, int part) { }

	// RVA: 0x2423D64 Offset: 0x2423D64 VA: 0x2423D64
	internal static long GetAbsoluteDate(int year, int month, int day) { }

	// RVA: 0x2423F5C Offset: 0x2423F5C VA: 0x2423F5C
	internal static long DateToTicks(int year, int month, int day) { }

	// RVA: 0x2423FEC Offset: 0x2423FEC VA: 0x2423FEC
	internal static long TimeToTicks(int hour, int minute, int second, int millisecond) { }

	// RVA: 0x2423B94 Offset: 0x2423B94 VA: 0x2423B94
	internal void CheckTicksRange(long ticks) { }

	// RVA: 0x24241B4 Offset: 0x24241B4 VA: 0x24241B4
	public DateTime AddMonths(DateTime time, int months) { }

	// RVA: 0x24245AC Offset: 0x24245AC VA: 0x24245AC
	public DateTime AddYears(DateTime time, int years) { }

	// RVA: 0x24245B8 Offset: 0x24245B8 VA: 0x24245B8
	public int GetDayOfMonth(DateTime time) { }

	// RVA: 0x24245FC Offset: 0x24245FC VA: 0x24245FC
	public DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x242468C Offset: 0x242468C VA: 0x242468C
	public int GetDayOfYear(DateTime time) { }

	// RVA: 0x24246D0 Offset: 0x24246D0 VA: 0x24246D0
	public int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x2424878 Offset: 0x2424878 VA: 0x2424878
	public int GetDaysInYear(int year, int era) { }

	// RVA: 0x24248E0 Offset: 0x24248E0 VA: 0x24248E0
	public int GetEra(DateTime time) { }

	// RVA: 0x24249E0 Offset: 0x24249E0 VA: 0x24249E0
	public int[] get_Eras() { }

	// RVA: 0x2424AE8 Offset: 0x2424AE8 VA: 0x2424AE8
	public int GetMonth(DateTime time) { }

	// RVA: 0x2424B2C Offset: 0x2424B2C VA: 0x2424B2C
	public int GetMonthsInYear(int year, int era) { }

	// RVA: 0x2424B44 Offset: 0x2424B44 VA: 0x2424B44
	public int GetYear(DateTime time) { }

	// RVA: 0x2424C64 Offset: 0x2424C64 VA: 0x2424C64
	public int GetYear(int year, DateTime time) { }

	// RVA: 0x2424D6C Offset: 0x2424D6C VA: 0x2424D6C
	public bool IsLeapDay(int year, int month, int day, int era) { }

	// RVA: 0x2424FC4 Offset: 0x2424FC4 VA: 0x2424FC4
	public int GetLeapMonth(int year, int era) { }

	// RVA: 0x2424FDC Offset: 0x2424FDC VA: 0x2424FDC
	public bool IsLeapMonth(int year, int month, int era) { }

	// RVA: 0x2424F5C Offset: 0x2424F5C VA: 0x2424F5C
	public bool IsLeapYear(int year, int era) { }

	// RVA: 0x2425134 Offset: 0x2425134 VA: 0x2425134
	public DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x2425244 Offset: 0x2425244 VA: 0x2425244 Slot: 5
	public virtual int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: 0x2425300 Offset: 0x2425300 VA: 0x2425300
	public int ToFourDigitYear(int year, int twoDigitYearMax) { }

	// RVA: 0x24254B4 Offset: 0x24254B4 VA: 0x24254B4
	private static void .cctor() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD90260 Offset: 0xD90260 VA: 0xD90260
[Serializable]
