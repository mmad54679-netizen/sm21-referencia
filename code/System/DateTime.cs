// namespace: System
// kind: struct
// source: dump.cs lines 46159-46544

public struct DateTime : IComparable, IFormattable, IConvertible, ISerializable, IComparable<DateTime>, IEquatable<DateTime> // TypeDefIndex: 197
{
	// Fields
	private const long TicksPerMillisecond = 10000;
	private const long TicksPerSecond = 10000000;
	private const long TicksPerMinute = 600000000;
	private const long TicksPerHour = 36000000000;
	private const long TicksPerDay = 864000000000;
	private const int MillisPerSecond = 1000;
	private const int MillisPerMinute = 60000;
	private const int MillisPerHour = 3600000;
	private const int MillisPerDay = 86400000;
	private const int DaysPerYear = 365;
	private const int DaysPer4Years = 1461;
	private const int DaysPer100Years = 36524;
	private const int DaysPer400Years = 146097;
	private const int DaysTo1601 = 584388;
	private const int DaysTo1899 = 693593;
	internal const int DaysTo1970 = 719162;
	private const int DaysTo10000 = 3652059;
	internal const long MinTicks = 0;
	internal const long MaxTicks = 3155378975999999999;
	private const long MaxMillis = 315537897600000;
	private const long FileTimeOffset = 504911232000000000;
	private const long DoubleDateOffset = 599264352000000000;
	private const long OADateMinAsTicks = 31241376000000000;
	private const double OADateMinAsDouble = -657435;
	private const double OADateMaxAsDouble = 2958466;
	private const int DatePartYear = 0;
	private const int DatePartDayOfYear = 1;
	private const int DatePartMonth = 2;
	private const int DatePartDay = 3;
	private static readonly int[] DaysToMonth365; // 0x0
	private static readonly int[] DaysToMonth366; // 0x8
	public static readonly DateTime MinValue; // 0x10
	public static readonly DateTime MaxValue; // 0x18
	private const ulong TicksMask = 4611686018427387903;
	private const ulong FlagsMask = 13835058055282163712;
	private const ulong LocalMask = 9223372036854775808;
	private const long TicksCeiling = 4611686018427387904;
	private const ulong KindUnspecified = 0;
	private const ulong KindUtc = 4611686018427387904;
	private const ulong KindLocal = 9223372036854775808;
	private const ulong KindLocalAmbiguousDst = 13835058055282163712;
	private const int KindShift = 62;
	private const string TicksField = "ticks";
	private const string DateDataField = "dateData";
	private ulong dateData; // 0x0

	// Properties
	internal long InternalTicks { get; }
	private ulong InternalKind { get; }
	public DateTime Date { get; }
	public int Day { get; }
	public DayOfWeek DayOfWeek { get; }
	public int DayOfYear { get; }
	public int Hour { get; }
	public DateTimeKind Kind { get; }
	public int Millisecond { get; }
	public int Minute { get; }
	public int Month { get; }
	public static DateTime Now { get; }
	public static DateTime UtcNow { get; }
	public int Second { get; }
	public long Ticks { get; }
	public TimeSpan TimeOfDay { get; }
	public int Year { get; }

	// Methods

	// RVA: 0xF51D1C Offset: 0xF51D1C VA: 0xF51D1C
	public void .ctor(long ticks) { }

	// RVA: 0xF51D24 Offset: 0xF51D24 VA: 0xF51D24
	private void .ctor(ulong dateData) { }

	// RVA: 0xF51D2C Offset: 0xF51D2C VA: 0xF51D2C
	public void .ctor(long ticks, DateTimeKind kind) { }

	// RVA: 0xF51D34 Offset: 0xF51D34 VA: 0xF51D34
	internal void .ctor(long ticks, DateTimeKind kind, bool isAmbiguousDst) { }

	// RVA: 0xF51D40 Offset: 0xF51D40 VA: 0xF51D40
	public void .ctor(int year, int month, int day) { }

	// RVA: 0xF51D48 Offset: 0xF51D48 VA: 0xF51D48
	public void .ctor(int year, int month, int day, int hour, int minute, int second) { }

	// RVA: 0xF51D50 Offset: 0xF51D50 VA: 0xF51D50
	public void .ctor(int year, int month, int day, int hour, int minute, int second, DateTimeKind kind) { }

	// RVA: 0xF51D58 Offset: 0xF51D58 VA: 0xF51D58
	public void .ctor(int year, int month, int day, int hour, int minute, int second, int millisecond) { }

	// RVA: 0xF51D60 Offset: 0xF51D60 VA: 0xF51D60
	public void .ctor(int year, int month, int day, int hour, int minute, int second, int millisecond, DateTimeKind kind) { }

	// RVA: 0xF51D70 Offset: 0xF51D70 VA: 0xF51D70
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0xF51D78 Offset: 0xF51D78 VA: 0xF51D78
	internal long get_InternalTicks() { }

	// RVA: 0xF51D84 Offset: 0xF51D84 VA: 0xF51D84
	private ulong get_InternalKind() { }

	// RVA: 0xF51D90 Offset: 0xF51D90 VA: 0xF51D90
	public DateTime Add(TimeSpan value) { }

	// RVA: 0xF51D98 Offset: 0xF51D98 VA: 0xF51D98
	private DateTime Add(double value, int scale) { }

	// RVA: 0xF51DA0 Offset: 0xF51DA0 VA: 0xF51DA0
	public DateTime AddDays(double value) { }

	// RVA: 0xF51DB0 Offset: 0xF51DB0 VA: 0xF51DB0
	public DateTime AddHours(double value) { }

	// RVA: 0xF51DC0 Offset: 0xF51DC0 VA: 0xF51DC0
	public DateTime AddMilliseconds(double value) { }

	// RVA: 0xF51DCC Offset: 0xF51DCC VA: 0xF51DCC
	public DateTime AddMinutes(double value) { }

	// RVA: 0xF51DD8 Offset: 0xF51DD8 VA: 0xF51DD8
	public DateTime AddMonths(int months) { }

	// RVA: 0xF51DE0 Offset: 0xF51DE0 VA: 0xF51DE0
	public DateTime AddSeconds(double value) { }

	// RVA: 0xF51DEC Offset: 0xF51DEC VA: 0xF51DEC
	public DateTime AddTicks(long value) { }

	// RVA: 0xF51DF4 Offset: 0xF51DF4 VA: 0xF51DF4
	public DateTime AddYears(int value) { }

	// RVA: 0x21EFAD0 Offset: 0x21EFAD0 VA: 0x21EFAD0
	public static int Compare(DateTime t1, DateTime t2) { }

	// RVA: 0xF51DFC Offset: 0xF51DFC VA: 0xF51DFC Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF51E04 Offset: 0xF51E04 VA: 0xF51E04 Slot: 24
	public int CompareTo(DateTime value) { }

	// RVA: 0x21EE584 Offset: 0x21EE584 VA: 0x21EE584
	private static long DateToTicks(int year, int month, int day) { }

	// RVA: 0x21EE828 Offset: 0x21EE828 VA: 0x21EE828
	private static long TimeToTicks(int hour, int minute, int second) { }

	// RVA: 0x21EF89C Offset: 0x21EF89C VA: 0x21EF89C
	public static int DaysInMonth(int year, int month) { }

	// RVA: 0xF51E20 Offset: 0xF51E20 VA: 0xF51E20 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF51E28 Offset: 0xF51E28 VA: 0xF51E28 Slot: 25
	public bool Equals(DateTime value) { }

	// RVA: 0x21EFD90 Offset: 0x21EFD90 VA: 0x21EFD90
	public static DateTime FromBinary(long dateData) { }

	// RVA: 0x21EFF98 Offset: 0x21EFF98 VA: 0x21EFF98
	internal static DateTime FromBinaryRaw(long dateData) { }

	// RVA: 0x21F0054 Offset: 0x21F0054 VA: 0x21F0054
	public static DateTime FromFileTime(long fileTime) { }

	// RVA: 0x21F00D8 Offset: 0x21F00D8 VA: 0x21F00D8
	public static DateTime FromFileTimeUtc(long fileTime) { }

	// RVA: 0xF51E3C Offset: 0xF51E3C VA: 0xF51E3C Slot: 23
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x21F0284 Offset: 0x21F0284 VA: 0x21F0284
	public static DateTime SpecifyKind(DateTime value, DateTimeKind kind) { }

	// RVA: 0xF51E44 Offset: 0xF51E44 VA: 0xF51E44
	internal long ToBinaryRaw() { }

	// RVA: 0xF51E4C Offset: 0xF51E4C VA: 0xF51E4C
	public DateTime get_Date() { }

	// RVA: 0xF51E88 Offset: 0xF51E88 VA: 0xF51E88
	private int GetDatePart(int part) { }

	// RVA: 0xF51E90 Offset: 0xF51E90 VA: 0xF51E90
	public int get_Day() { }

	// RVA: 0xF51E9C Offset: 0xF51E9C VA: 0xF51E9C
	public DayOfWeek get_DayOfWeek() { }

	// RVA: 0xF51EE8 Offset: 0xF51EE8 VA: 0xF51EE8
	public int get_DayOfYear() { }

	// RVA: 0xF51EF4 Offset: 0xF51EF4 VA: 0xF51EF4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF51F04 Offset: 0xF51F04 VA: 0xF51F04
	public int get_Hour() { }

	// RVA: 0xF51F40 Offset: 0xF51F40 VA: 0xF51F40
	public DateTimeKind get_Kind() { }

	// RVA: 0xF51F64 Offset: 0xF51F64 VA: 0xF51F64
	public int get_Millisecond() { }

	// RVA: 0xF51FAC Offset: 0xF51FAC VA: 0xF51FAC
	public int get_Minute() { }

	// RVA: 0xF51FE8 Offset: 0xF51FE8 VA: 0xF51FE8
	public int get_Month() { }

	// RVA: 0x21F0454 Offset: 0x21F0454 VA: 0x21F0454
	public static DateTime get_Now() { }

	// RVA: 0x21F057C Offset: 0x21F057C VA: 0x21F057C
	public static DateTime get_UtcNow() { }

	// RVA: 0x21F05FC Offset: 0x21F05FC VA: 0x21F05FC
	internal static long GetSystemTimeAsFileTime() { }

	// RVA: 0xF51FF4 Offset: 0xF51FF4 VA: 0xF51FF4
	public int get_Second() { }

	// RVA: 0xF52030 Offset: 0xF52030 VA: 0xF52030
	public long get_Ticks() { }

	// RVA: 0xF5203C Offset: 0xF5203C VA: 0xF5203C
	public TimeSpan get_TimeOfDay() { }

	// RVA: 0xF52070 Offset: 0xF52070 VA: 0xF52070
	public int get_Year() { }

	// RVA: 0x21EFBF8 Offset: 0x21EFBF8 VA: 0x21EFBF8
	public static bool IsLeapYear(int year) { }

	// RVA: 0x21F0678 Offset: 0x21F0678 VA: 0x21F0678
	public static DateTime Parse(string s) { }

	// RVA: 0x21F0804 Offset: 0x21F0804 VA: 0x21F0804
	public static DateTime Parse(string s, IFormatProvider provider) { }

	// RVA: 0x21F08B0 Offset: 0x21F08B0 VA: 0x21F08B0
	public static DateTime ParseExact(string s, string format, IFormatProvider provider) { }

	// RVA: 0x21F0A64 Offset: 0x21F0A64 VA: 0x21F0A64
	public static DateTime ParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style) { }

	// RVA: 0x21F0B3C Offset: 0x21F0B3C VA: 0x21F0B3C
	public static DateTime ParseExact(string s, string[] formats, IFormatProvider provider, DateTimeStyles style) { }

	// RVA: 0xF5207C Offset: 0xF5207C VA: 0xF5207C
	public TimeSpan Subtract(DateTime value) { }

	// RVA: 0xF52090 Offset: 0xF52090 VA: 0xF52090
	public DateTime Subtract(TimeSpan value) { }

	// RVA: 0xF52098 Offset: 0xF52098 VA: 0xF52098
	public long ToFileTimeUtc() { }

	// RVA: 0xF520A0 Offset: 0xF520A0 VA: 0xF520A0
	public DateTime ToLocalTime() { }

	// RVA: 0xF520AC Offset: 0xF520AC VA: 0xF520AC
	internal DateTime ToLocalTime(bool throwOnOverflow) { }

	// RVA: 0xF520B8 Offset: 0xF520B8 VA: 0xF520B8
	public string ToLongDateString() { }

	// RVA: 0xF520C0 Offset: 0xF520C0 VA: 0xF520C0
	public string ToLongTimeString() { }

	// RVA: 0xF520C8 Offset: 0xF520C8 VA: 0xF520C8
	public string ToShortDateString() { }

	// RVA: 0xF520D0 Offset: 0xF520D0 VA: 0xF520D0
	public string ToShortTimeString() { }

	// RVA: 0xF520D8 Offset: 0xF520D8 VA: 0xF520D8 Slot: 3
	public override string ToString() { }

	// RVA: 0xF520E0 Offset: 0xF520E0 VA: 0xF520E0
	public string ToString(string format) { }

	// RVA: 0xF520E8 Offset: 0xF520E8 VA: 0xF520E8 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF520F0 Offset: 0xF520F0 VA: 0xF520F0 Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0xF520F8 Offset: 0xF520F8 VA: 0xF520F8
	public DateTime ToUniversalTime() { }

	// RVA: 0x21F165C Offset: 0x21F165C VA: 0x21F165C
	public static bool TryParse(string s, IFormatProvider provider, DateTimeStyles styles, out DateTime result) { }

	// RVA: 0x21F1850 Offset: 0x21F1850 VA: 0x21F1850
	public static bool TryParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style, out DateTime result) { }

	// RVA: 0x21F1A54 Offset: 0x21F1A54 VA: 0x21F1A54
	public static DateTime op_Addition(DateTime d, TimeSpan t) { }

	// RVA: 0x21F1B34 Offset: 0x21F1B34 VA: 0x21F1B34
	public static DateTime op_Subtraction(DateTime d, TimeSpan t) { }

	// RVA: 0x21F1C0C Offset: 0x21F1C0C VA: 0x21F1C0C
	public static TimeSpan op_Subtraction(DateTime d1, DateTime d2) { }

	// RVA: 0x21F1C1C Offset: 0x21F1C1C VA: 0x21F1C1C
	public static bool op_Equality(DateTime d1, DateTime d2) { }

	// RVA: 0x21F1C2C Offset: 0x21F1C2C VA: 0x21F1C2C
	public static bool op_Inequality(DateTime d1, DateTime d2) { }

	// RVA: 0x21F1C3C Offset: 0x21F1C3C VA: 0x21F1C3C
	public static bool op_LessThan(DateTime t1, DateTime t2) { }

	// RVA: 0x21F1C50 Offset: 0x21F1C50 VA: 0x21F1C50
	public static bool op_LessThanOrEqual(DateTime t1, DateTime t2) { }

	// RVA: 0x21F1C64 Offset: 0x21F1C64 VA: 0x21F1C64
	public static bool op_GreaterThan(DateTime t1, DateTime t2) { }

	// RVA: 0x21F1C78 Offset: 0x21F1C78 VA: 0x21F1C78
	public static bool op_GreaterThanOrEqual(DateTime t1, DateTime t2) { }

	// RVA: 0xF52108 Offset: 0xF52108 VA: 0xF52108 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF52110 Offset: 0xF52110 VA: 0xF52110 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF5211C Offset: 0xF5211C VA: 0xF5211C Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF52128 Offset: 0xF52128 VA: 0xF52128 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF52134 Offset: 0xF52134 VA: 0xF52134 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF52140 Offset: 0xF52140 VA: 0xF52140 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF5214C Offset: 0xF5214C VA: 0xF5214C Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF52158 Offset: 0xF52158 VA: 0xF52158 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF52164 Offset: 0xF52164 VA: 0xF52164 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF52170 Offset: 0xF52170 VA: 0xF52170 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF5217C Offset: 0xF5217C VA: 0xF5217C Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF52188 Offset: 0xF52188 VA: 0xF52188 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF52194 Offset: 0xF52194 VA: 0xF52194 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF521A0 Offset: 0xF521A0 VA: 0xF521A0 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF521AC Offset: 0xF521AC VA: 0xF521AC Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF521B4 Offset: 0xF521B4 VA: 0xF521B4 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x21F297C Offset: 0x21F297C VA: 0x21F297C
	internal static bool TryCreate(int year, int month, int day, int hour, int minute, int second, int millisecond, out DateTime result) { }

	// RVA: 0x21F2BB4 Offset: 0x21F2BB4 VA: 0x21F2BB4
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DA6C Offset: 0xD8DA6C VA: 0xD8DA6C
[Serializable]
