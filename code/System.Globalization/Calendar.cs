// namespace: System.Globalization
// kind: class
// source: dump.cs lines 69651-69911

public abstract class Calendar : ICloneable // TypeDefIndex: 688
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
	internal const int CAL_GREGORIAN = 1;
	internal const int CAL_GREGORIAN_US = 2;
	internal const int CAL_JAPAN = 3;
	internal const int CAL_TAIWAN = 4;
	internal const int CAL_KOREA = 5;
	internal const int CAL_HIJRI = 6;
	internal const int CAL_THAI = 7;
	internal const int CAL_HEBREW = 8;
	internal const int CAL_GREGORIAN_ME_FRENCH = 9;
	internal const int CAL_GREGORIAN_ARABIC = 10;
	internal const int CAL_GREGORIAN_XLIT_ENGLISH = 11;
	internal const int CAL_GREGORIAN_XLIT_FRENCH = 12;
	internal const int CAL_JULIAN = 13;
	internal const int CAL_JAPANESELUNISOLAR = 14;
	internal const int CAL_CHINESELUNISOLAR = 15;
	internal const int CAL_SAKA = 16;
	internal const int CAL_LUNAR_ETO_CHN = 17;
	internal const int CAL_LUNAR_ETO_KOR = 18;
	internal const int CAL_LUNAR_ETO_ROKUYOU = 19;
	internal const int CAL_KOREANLUNISOLAR = 20;
	internal const int CAL_TAIWANLUNISOLAR = 21;
	internal const int CAL_PERSIAN = 22;
	internal const int CAL_UMALQURA = 23;
	internal int m_currentEraValue; // 0x10
	[OptionalFieldAttribute] // RVA: 0xD9613C Offset: 0xD9613C VA: 0xD9613C
	private bool m_isReadOnly; // 0x14
	public const int CurrentEra = 0;
	internal int twoDigitYearMax; // 0x18

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C4AC Offset: 0xD9C4AC VA: 0xD9C4AC
	public virtual DateTime MinSupportedDateTime { get; }
	[ComVisibleAttribute] // RVA: 0xD9C4C0 Offset: 0xD9C4C0 VA: 0xD9C4C0
	public virtual DateTime MaxSupportedDateTime { get; }
	internal virtual int ID { get; }
	internal virtual int BaseCalendarID { get; }
	[ComVisibleAttribute] // RVA: 0xD9C4D4 Offset: 0xD9C4D4 VA: 0xD9C4D4
	public virtual CalendarAlgorithmType AlgorithmType { get; }
	[ComVisibleAttribute] // RVA: 0xD9C4E8 Offset: 0xD9C4E8 VA: 0xD9C4E8
	public bool IsReadOnly { get; }
	internal virtual int CurrentEraValue { get; }
	public abstract int[] Eras { get; }
	protected virtual int DaysInYearBeforeMinSupportedYear { get; }
	public virtual int TwoDigitYearMax { get; set; }

	// Methods

	// RVA: 0x2128768 Offset: 0x2128768 VA: 0x2128768 Slot: 5
	public virtual DateTime get_MinSupportedDateTime() { }

	// RVA: 0x21287D0 Offset: 0x21287D0 VA: 0x21287D0 Slot: 6
	public virtual DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x2128838 Offset: 0x2128838 VA: 0x2128838
	protected void .ctor() { }

	// RVA: 0x212884C Offset: 0x212884C VA: 0x212884C Slot: 7
	internal virtual int get_ID() { }

	// RVA: 0x2128854 Offset: 0x2128854 VA: 0x2128854 Slot: 8
	internal virtual int get_BaseCalendarID() { }

	// RVA: 0x2128860 Offset: 0x2128860 VA: 0x2128860 Slot: 9
	public virtual CalendarAlgorithmType get_AlgorithmType() { }

	// RVA: 0x2128868 Offset: 0x2128868 VA: 0x2128868
	public bool get_IsReadOnly() { }

	[ComVisibleAttribute] // RVA: 0xD99B10 Offset: 0xD99B10 VA: 0xD99B10
	// RVA: 0x2128870 Offset: 0x2128870 VA: 0x2128870 Slot: 10
	public virtual object Clone() { }

	[ComVisibleAttribute] // RVA: 0xD99B24 Offset: 0xD99B24 VA: 0xD99B24
	// RVA: 0x2128900 Offset: 0x2128900 VA: 0x2128900
	public static Calendar ReadOnly(Calendar calendar) { }

	// RVA: 0x21289E8 Offset: 0x21289E8 VA: 0x21289E8
	internal void VerifyWritable() { }

	// RVA: 0x2128A70 Offset: 0x2128A70 VA: 0x2128A70
	internal void SetReadOnlyState(bool readOnly) { }

	// RVA: 0x2128A7C Offset: 0x2128A7C VA: 0x2128A7C Slot: 11
	internal virtual int get_CurrentEraValue() { }

	// RVA: 0x2128BCC Offset: 0x2128BCC VA: 0x2128BCC
	internal static void CheckAddResult(long ticks, DateTime minValue, DateTime maxValue) { }

	// RVA: 0x2128D08 Offset: 0x2128D08 VA: 0x2128D08
	internal DateTime Add(DateTime time, double value, int scale) { }

	// RVA: 0x2128E58 Offset: 0x2128E58 VA: 0x2128E58 Slot: 12
	public virtual DateTime AddMilliseconds(DateTime time, double milliseconds) { }

	// RVA: 0x2128E60 Offset: 0x2128E60 VA: 0x2128E60 Slot: 13
	public virtual DateTime AddDays(DateTime time, int days) { }

	// RVA: 0x2128E70 Offset: 0x2128E70 VA: 0x2128E70 Slot: 14
	public virtual DateTime AddHours(DateTime time, int hours) { }

	// RVA: 0x2128E80 Offset: 0x2128E80 VA: 0x2128E80 Slot: 15
	public virtual DateTime AddMinutes(DateTime time, int minutes) { }

	// RVA: -1 Offset: -1 Slot: 16
	public abstract DateTime AddMonths(DateTime time, int months);

	// RVA: 0x2128E8C Offset: 0x2128E8C VA: 0x2128E8C Slot: 17
	public virtual DateTime AddSeconds(DateTime time, int seconds) { }

	// RVA: 0x2128E98 Offset: 0x2128E98 VA: 0x2128E98 Slot: 18
	public virtual DateTime AddWeeks(DateTime time, int weeks) { }

	// RVA: -1 Offset: -1 Slot: 19
	public abstract DateTime AddYears(DateTime time, int years);

	// RVA: -1 Offset: -1 Slot: 20
	public abstract int GetDayOfMonth(DateTime time);

	// RVA: -1 Offset: -1 Slot: 21
	public abstract DayOfWeek GetDayOfWeek(DateTime time);

	// RVA: -1 Offset: -1 Slot: 22
	public abstract int GetDayOfYear(DateTime time);

	// RVA: 0x2128EB0 Offset: 0x2128EB0 VA: 0x2128EB0 Slot: 23
	public virtual int GetDaysInMonth(int year, int month) { }

	// RVA: -1 Offset: -1 Slot: 24
	public abstract int GetDaysInMonth(int year, int month, int era);

	// RVA: 0x2128EC4 Offset: 0x2128EC4 VA: 0x2128EC4 Slot: 25
	public virtual int GetDaysInYear(int year) { }

	// RVA: -1 Offset: -1 Slot: 26
	public abstract int GetDaysInYear(int year, int era);

	// RVA: -1 Offset: -1 Slot: 27
	public abstract int GetEra(DateTime time);

	// RVA: -1 Offset: -1 Slot: 28
	public abstract int[] get_Eras();

	// RVA: 0x2128ED8 Offset: 0x2128ED8 VA: 0x2128ED8 Slot: 29
	public virtual int GetHour(DateTime time) { }

	// RVA: 0x2128F40 Offset: 0x2128F40 VA: 0x2128F40 Slot: 30
	public virtual double GetMilliseconds(DateTime time) { }

	// RVA: 0x2128FAC Offset: 0x2128FAC VA: 0x2128FAC Slot: 31
	public virtual int GetMinute(DateTime time) { }

	// RVA: -1 Offset: -1 Slot: 32
	public abstract int GetMonth(DateTime time);

	// RVA: 0x2129014 Offset: 0x2129014 VA: 0x2129014 Slot: 33
	public virtual int GetMonthsInYear(int year) { }

	// RVA: -1 Offset: -1 Slot: 34
	public abstract int GetMonthsInYear(int year, int era);

	// RVA: 0x2129028 Offset: 0x2129028 VA: 0x2129028 Slot: 35
	public virtual int GetSecond(DateTime time) { }

	// RVA: 0x2129094 Offset: 0x2129094 VA: 0x2129094
	internal int GetFirstDayWeekOfYear(DateTime time, int firstDayOfWeek) { }

	// RVA: 0x2129158 Offset: 0x2129158 VA: 0x2129158
	private int GetWeekOfYearFullDays(DateTime time, int firstDayOfWeek, int fullDays) { }

	// RVA: 0x2129320 Offset: 0x2129320 VA: 0x2129320
	private int GetWeekOfYearOfMinSupportedDateTime(int firstDayOfWeek, int minimumDaysInFirstWeek) { }

	// RVA: 0x2129488 Offset: 0x2129488 VA: 0x2129488 Slot: 36
	protected virtual int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x2129490 Offset: 0x2129490 VA: 0x2129490 Slot: 37
	public virtual int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: -1 Offset: -1 Slot: 38
	public abstract int GetYear(DateTime time);

	// RVA: 0x2129790 Offset: 0x2129790 VA: 0x2129790 Slot: 39
	public virtual bool IsLeapDay(int year, int month, int day) { }

	// RVA: -1 Offset: -1 Slot: 40
	public abstract bool IsLeapDay(int year, int month, int day, int era);

	// RVA: 0x21297A4 Offset: 0x21297A4 VA: 0x21297A4 Slot: 41
	public virtual bool IsLeapMonth(int year, int month) { }

	// RVA: -1 Offset: -1 Slot: 42
	public abstract bool IsLeapMonth(int year, int month, int era);

	[ComVisibleAttribute] // RVA: 0xD99B38 Offset: 0xD99B38 VA: 0xD99B38
	// RVA: 0x21297B8 Offset: 0x21297B8 VA: 0x21297B8 Slot: 43
	public virtual int GetLeapMonth(int year) { }

	[ComVisibleAttribute] // RVA: 0xD99B4C Offset: 0xD99B4C VA: 0xD99B4C
	// RVA: 0x21297CC Offset: 0x21297CC VA: 0x21297CC Slot: 44
	public virtual int GetLeapMonth(int year, int era) { }

	// RVA: 0x2129878 Offset: 0x2129878 VA: 0x2129878 Slot: 45
	public virtual bool IsLeapYear(int year) { }

	// RVA: -1 Offset: -1 Slot: 46
	public abstract bool IsLeapYear(int year, int era);

	// RVA: 0x212988C Offset: 0x212988C VA: 0x212988C Slot: 47
	public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond) { }

	// RVA: -1 Offset: -1 Slot: 48
	public abstract DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era);

	// RVA: 0x21298BC Offset: 0x21298BC VA: 0x21298BC Slot: 49
	internal virtual bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result) { }

	// RVA: 0x2129A34 Offset: 0x2129A34 VA: 0x2129A34 Slot: 50
	internal virtual bool IsValidYear(int year, int era) { }

	// RVA: 0x2129ABC Offset: 0x2129ABC VA: 0x2129ABC Slot: 51
	internal virtual bool IsValidMonth(int year, int month, int era) { }

	// RVA: 0x2129B38 Offset: 0x2129B38 VA: 0x2129B38 Slot: 52
	internal virtual bool IsValidDay(int year, int month, int day, int era) { }

	// RVA: 0x2129BC4 Offset: 0x2129BC4 VA: 0x2129BC4 Slot: 53
	public virtual int get_TwoDigitYearMax() { }

	// RVA: 0x2129BCC Offset: 0x2129BCC VA: 0x2129BCC Slot: 54
	public virtual void set_TwoDigitYearMax(int value) { }

	// RVA: 0x2129BF4 Offset: 0x2129BF4 VA: 0x2129BF4 Slot: 55
	public virtual int ToFourDigitYear(int year) { }

	// RVA: 0x2129D08 Offset: 0x2129D08 VA: 0x2129D08
	internal static long TimeToTicks(int hour, int minute, int second, int millisecond) { }

	// RVA: 0x2129EB0 Offset: 0x2129EB0 VA: 0x2129EB0
	internal static int GetSystemTwoDigitYearSetting(int CalID, int defaultYearValue) { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD900D8 Offset: 0xD900D8 VA: 0xD900D8
