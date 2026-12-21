// namespace: System
// kind: struct
// source: dump.cs lines 46556-46718

public struct DateTimeOffset : IComparable, IFormattable, ISerializable, IDeserializationCallback, IComparable<DateTimeOffset>, IEquatable<DateTimeOffset> // TypeDefIndex: 199
{
	// Fields
	public static readonly DateTimeOffset MinValue; // 0x0
	public static readonly DateTimeOffset MaxValue; // 0x10
	private DateTime m_dateTime; // 0x0
	private short m_offsetMinutes; // 0x8

	// Properties
	public static DateTimeOffset Now { get; }
	public static DateTimeOffset UtcNow { get; }
	public DateTime DateTime { get; }
	public DateTime UtcDateTime { get; }
	public DateTime LocalDateTime { get; }
	private DateTime ClockDateTime { get; }
	public int Day { get; }
	public int Hour { get; }
	public int Minute { get; }
	public int Month { get; }
	public TimeSpan Offset { get; }
	public int Second { get; }
	public long Ticks { get; }
	public long UtcTicks { get; }
	public int Year { get; }

	// Methods

	// RVA: 0xF521BC Offset: 0xF521BC VA: 0xF521BC
	public void .ctor(long ticks, TimeSpan offset) { }

	// RVA: 0xF521C4 Offset: 0xF521C4 VA: 0xF521C4
	public void .ctor(DateTime dateTime) { }

	// RVA: 0xF521CC Offset: 0xF521CC VA: 0xF521CC
	public void .ctor(DateTime dateTime, TimeSpan offset) { }

	// RVA: 0x21F5678 Offset: 0x21F5678 VA: 0x21F5678
	public static DateTimeOffset get_Now() { }

	// RVA: 0x21F56F4 Offset: 0x21F56F4 VA: 0x21F56F4
	public static DateTimeOffset get_UtcNow() { }

	// RVA: 0xF521D4 Offset: 0xF521D4 VA: 0xF521D4
	public DateTime get_DateTime() { }

	// RVA: 0xF521DC Offset: 0xF521DC VA: 0xF521DC
	public DateTime get_UtcDateTime() { }

	// RVA: 0xF521E4 Offset: 0xF521E4 VA: 0xF521E4
	public DateTime get_LocalDateTime() { }

	// RVA: 0xF52214 Offset: 0xF52214 VA: 0xF52214
	private DateTime get_ClockDateTime() { }

	// RVA: 0xF5221C Offset: 0xF5221C VA: 0xF5221C
	public int get_Day() { }

	// RVA: 0xF5224C Offset: 0xF5224C VA: 0xF5224C
	public int get_Hour() { }

	// RVA: 0xF52298 Offset: 0xF52298 VA: 0xF52298
	public int get_Minute() { }

	// RVA: 0xF522E4 Offset: 0xF522E4 VA: 0xF522E4
	public int get_Month() { }

	// RVA: 0xF52314 Offset: 0xF52314 VA: 0xF52314
	public TimeSpan get_Offset() { }

	// RVA: 0xF5234C Offset: 0xF5234C VA: 0xF5234C
	public int get_Second() { }

	// RVA: 0xF52398 Offset: 0xF52398 VA: 0xF52398
	public long get_Ticks() { }

	// RVA: 0xF523B4 Offset: 0xF523B4 VA: 0xF523B4
	public long get_UtcTicks() { }

	// RVA: 0xF523D0 Offset: 0xF523D0 VA: 0xF523D0
	public int get_Year() { }

	// RVA: 0xF52400 Offset: 0xF52400 VA: 0xF52400
	public DateTimeOffset AddDays(double days) { }

	// RVA: 0x21F5B1C Offset: 0x21F5B1C VA: 0x21F5B1C
	public static int Compare(DateTimeOffset first, DateTimeOffset second) { }

	// RVA: 0xF52408 Offset: 0xF52408 VA: 0xF52408 Slot: 4
	private int System.IComparable.CompareTo(object obj) { }

	// RVA: 0xF52410 Offset: 0xF52410 VA: 0xF52410 Slot: 8
	public int CompareTo(DateTimeOffset other) { }

	// RVA: 0xF52418 Offset: 0xF52418 VA: 0xF52418 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF52420 Offset: 0xF52420 VA: 0xF52420 Slot: 9
	public bool Equals(DateTimeOffset other) { }

	// RVA: 0xF52428 Offset: 0xF52428 VA: 0xF52428 Slot: 7
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0xF52430 Offset: 0xF52430 VA: 0xF52430 Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0xF52438 Offset: 0xF52438 VA: 0xF52438
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0xF52440 Offset: 0xF52440 VA: 0xF52440 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x21F62C4 Offset: 0x21F62C4 VA: 0x21F62C4
	public static DateTimeOffset Parse(string input, IFormatProvider formatProvider) { }

	// RVA: 0x21F633C Offset: 0x21F633C VA: 0x21F633C
	public static DateTimeOffset Parse(string input, IFormatProvider formatProvider, DateTimeStyles styles) { }

	// RVA: 0xF52460 Offset: 0xF52460 VA: 0xF52460
	public long ToUnixTimeMilliseconds() { }

	// RVA: 0xF524A0 Offset: 0xF524A0 VA: 0xF524A0 Slot: 3
	public override string ToString() { }

	// RVA: 0xF524A8 Offset: 0xF524A8 VA: 0xF524A8
	public string ToString(IFormatProvider formatProvider) { }

	// RVA: 0xF524B0 Offset: 0xF524B0 VA: 0xF524B0 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x21F6918 Offset: 0x21F6918 VA: 0x21F6918
	public static bool TryParse(string input, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result) { }

	// RVA: 0x21F6BB4 Offset: 0x21F6BB4 VA: 0x21F6BB4
	public static bool TryParseExact(string input, string format, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result) { }

	// RVA: 0x21F6E60 Offset: 0x21F6E60 VA: 0x21F6E60
	public static bool TryParseExact(string input, string[] formats, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result) { }

	// RVA: 0x21F523C Offset: 0x21F523C VA: 0x21F523C
	private static short ValidateOffset(TimeSpan offset) { }

	// RVA: 0x21F535C Offset: 0x21F535C VA: 0x21F535C
	private static DateTime ValidateDate(DateTime dateTime, TimeSpan offset) { }

	// RVA: 0x21F6454 Offset: 0x21F6454 VA: 0x21F6454
	private static DateTimeStyles ValidateStyles(DateTimeStyles style, string parameterName) { }

	// RVA: 0x21F710C Offset: 0x21F710C VA: 0x21F710C
	public static DateTimeOffset op_Implicit(DateTime dateTime) { }

	// RVA: 0x21F7138 Offset: 0x21F7138 VA: 0x21F7138
	public static bool op_Equality(DateTimeOffset left, DateTimeOffset right) { }

	// RVA: 0x21F71CC Offset: 0x21F71CC VA: 0x21F71CC
	public static bool op_Inequality(DateTimeOffset left, DateTimeOffset right) { }

	// RVA: 0x21F7260 Offset: 0x21F7260 VA: 0x21F7260
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DA80 Offset: 0xD8DA80 VA: 0xD8DA80
[Serializable]
