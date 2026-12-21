// namespace: System
// kind: struct
// source: dump.cs lines 52332-52519

public struct TimeSpan : IComparable, IComparable<TimeSpan>, IEquatable<TimeSpan>, IFormattable // TypeDefIndex: 312
{
	// Fields
	public const long TicksPerMillisecond = 10000;
	private const double MillisecondsPerTick = 0.0001;
	public const long TicksPerSecond = 10000000;
	private const double SecondsPerTick = 1E-07;
	public const long TicksPerMinute = 600000000;
	private const double MinutesPerTick = 1.6666666666666667E-09;
	public const long TicksPerHour = 36000000000;
	private const double HoursPerTick = 2.7777777777777777E-11;
	public const long TicksPerDay = 864000000000;
	private const double DaysPerTick = 1.1574074074074074E-12;
	private const int MillisPerSecond = 1000;
	private const int MillisPerMinute = 60000;
	private const int MillisPerHour = 3600000;
	private const int MillisPerDay = 86400000;
	internal const long MaxSeconds = 922337203685;
	internal const long MinSeconds = -922337203685;
	internal const long MaxMilliSeconds = 922337203685477;
	internal const long MinMilliSeconds = -922337203685477;
	internal const long TicksPerTenthSecond = 1000000;
	public static readonly TimeSpan Zero; // 0x0
	public static readonly TimeSpan MaxValue; // 0x8
	public static readonly TimeSpan MinValue; // 0x10
	internal long _ticks; // 0x0
	private static bool _legacyConfigChecked; // 0x18
	private static bool _legacyMode; // 0x19

	// Properties
	public long Ticks { get; }
	public int Days { get; }
	public int Hours { get; }
	public int Minutes { get; }
	public int Seconds { get; }
	public double TotalDays { get; }
	public double TotalHours { get; }
	public double TotalMilliseconds { get; }
	public double TotalMinutes { get; }
	public double TotalSeconds { get; }
	private static bool LegacyMode { get; }

	// Methods

	// RVA: 0xF39A5C Offset: 0xF39A5C VA: 0xF39A5C
	public void .ctor(long ticks) { }

	// RVA: 0xF39A64 Offset: 0xF39A64 VA: 0xF39A64
	public void .ctor(int hours, int minutes, int seconds) { }

	// RVA: 0xF39A6C Offset: 0xF39A6C VA: 0xF39A6C
	public void .ctor(int days, int hours, int minutes, int seconds) { }

	// RVA: 0xF39A78 Offset: 0xF39A78 VA: 0xF39A78
	public void .ctor(int days, int hours, int minutes, int seconds, int milliseconds) { }

	// RVA: 0xF39A80 Offset: 0xF39A80 VA: 0xF39A80
	public long get_Ticks() { }

	// RVA: 0xF39A88 Offset: 0xF39A88 VA: 0xF39A88
	public int get_Days() { }

	// RVA: 0xF39AB4 Offset: 0xF39AB4 VA: 0xF39AB4
	public int get_Hours() { }

	// RVA: 0xF39AFC Offset: 0xF39AFC VA: 0xF39AFC
	public int get_Minutes() { }

	// RVA: 0xF39B44 Offset: 0xF39B44 VA: 0xF39B44
	public int get_Seconds() { }

	// RVA: 0xF39B90 Offset: 0xF39B90 VA: 0xF39B90
	public double get_TotalDays() { }

	// RVA: 0xF39BA8 Offset: 0xF39BA8 VA: 0xF39BA8
	public double get_TotalHours() { }

	// RVA: 0xF39BC0 Offset: 0xF39BC0 VA: 0xF39BC0
	public double get_TotalMilliseconds() { }

	// RVA: 0xF39BF4 Offset: 0xF39BF4 VA: 0xF39BF4
	public double get_TotalMinutes() { }

	// RVA: 0xF39C0C Offset: 0xF39C0C VA: 0xF39C0C
	public double get_TotalSeconds() { }

	// RVA: 0xF39C24 Offset: 0xF39C24 VA: 0xF39C24
	public TimeSpan Add(TimeSpan ts) { }

	// RVA: 0x19BEBE4 Offset: 0x19BEBE4 VA: 0x19BEBE4
	public static int Compare(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0xF39C2C Offset: 0xF39C2C VA: 0xF39C2C Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF39C34 Offset: 0xF39C34 VA: 0xF39C34 Slot: 5
	public int CompareTo(TimeSpan value) { }

	// RVA: 0x19BECF4 Offset: 0x19BECF4 VA: 0x19BECF4
	public static TimeSpan FromDays(double value) { }

	// RVA: 0xF39C48 Offset: 0xF39C48 VA: 0xF39C48 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF39C50 Offset: 0xF39C50 VA: 0xF39C50 Slot: 6
	public bool Equals(TimeSpan obj) { }

	// RVA: 0xF39C60 Offset: 0xF39C60 VA: 0xF39C60 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x19BEF60 Offset: 0x19BEF60 VA: 0x19BEF60
	public static TimeSpan FromHours(double value) { }

	// RVA: 0x19BED68 Offset: 0x19BED68 VA: 0x19BED68
	private static TimeSpan Interval(double value, int scale) { }

	// RVA: 0x19BEFD4 Offset: 0x19BEFD4 VA: 0x19BEFD4
	public static TimeSpan FromMilliseconds(double value) { }

	// RVA: 0x19BF044 Offset: 0x19BF044 VA: 0x19BF044
	public static TimeSpan FromMinutes(double value) { }

	// RVA: 0xF39C6C Offset: 0xF39C6C VA: 0xF39C6C
	public TimeSpan Negate() { }

	// RVA: 0x19BF18C Offset: 0x19BF18C VA: 0x19BF18C
	public static TimeSpan FromSeconds(double value) { }

	// RVA: 0xF39C74 Offset: 0xF39C74 VA: 0xF39C74
	public TimeSpan Subtract(TimeSpan ts) { }

	// RVA: 0x19BF2B0 Offset: 0x19BF2B0 VA: 0x19BF2B0
	public static TimeSpan FromTicks(long value) { }

	// RVA: 0x19BE8D0 Offset: 0x19BE8D0 VA: 0x19BE8D0
	internal static long TimeToTicks(int hour, int minute, int second) { }

	// RVA: 0x19BF2B4 Offset: 0x19BF2B4 VA: 0x19BF2B4
	public static TimeSpan Parse(string s) { }

	// RVA: 0x19BF320 Offset: 0x19BF320 VA: 0x19BF320
	public static TimeSpan Parse(string input, IFormatProvider formatProvider) { }

	// RVA: 0xF39C7C Offset: 0xF39C7C VA: 0xF39C7C Slot: 3
	public override string ToString() { }

	// RVA: 0xF39C84 Offset: 0xF39C84 VA: 0xF39C84
	public string ToString(string format) { }

	// RVA: 0xF39C8C Offset: 0xF39C8C VA: 0xF39C8C Slot: 7
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x19BF66C Offset: 0x19BF66C VA: 0x19BF66C
	public static TimeSpan op_Subtraction(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x19BF690 Offset: 0x19BF690 VA: 0x19BF690
	public static TimeSpan op_Addition(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x19BF6B4 Offset: 0x19BF6B4 VA: 0x19BF6B4
	public static bool op_Equality(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x19BF6C0 Offset: 0x19BF6C0 VA: 0x19BF6C0
	public static bool op_Inequality(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x19BF6CC Offset: 0x19BF6CC VA: 0x19BF6CC
	public static bool op_LessThan(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x19BF6D8 Offset: 0x19BF6D8 VA: 0x19BF6D8
	public static bool op_LessThanOrEqual(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x19BF6E4 Offset: 0x19BF6E4 VA: 0x19BF6E4
	public static bool op_GreaterThan(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x19BF6F0 Offset: 0x19BF6F0 VA: 0x19BF6F0
	public static bool op_GreaterThanOrEqual(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x19BF6FC Offset: 0x19BF6FC VA: 0x19BF6FC
	private static bool GetLegacyFormatMode() { }

	// RVA: 0x19BF560 Offset: 0x19BF560 VA: 0x19BF560
	private static bool get_LegacyMode() { }

	// RVA: 0x19BF74C Offset: 0x19BF74C VA: 0x19BF74C
	private static void .cctor() { }
}

// Namespace: System
[FlagsAttribute] // RVA: 0xD8E378 Offset: 0xD8E378 VA: 0xD8E378
