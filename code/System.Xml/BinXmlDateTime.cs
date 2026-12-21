// namespace: System.Xml
// kind: class
// source: dump.cs lines 176495-176616

internal abstract class BinXmlDateTime // TypeDefIndex: 1793
{
	// Fields
	internal static int[] KatmaiTimeScaleMultiplicator; // 0x0
	private static readonly double SQLTicksPerMillisecond; // 0x8
	public static readonly int SQLTicksPerSecond; // 0x10
	public static readonly int SQLTicksPerMinute; // 0x14
	public static readonly int SQLTicksPerHour; // 0x18
	private static readonly int SQLTicksPerDay; // 0x1C

	// Methods

	// RVA: 0x1EF300C Offset: 0x1EF300C VA: 0x1EF300C
	private static void Write2Dig(StringBuilder sb, int val) { }

	// RVA: 0x1EF3074 Offset: 0x1EF3074 VA: 0x1EF3074
	private static void Write4DigNeg(StringBuilder sb, int val) { }

	// RVA: 0x1EF3130 Offset: 0x1EF3130 VA: 0x1EF3130
	private static void Write3Dec(StringBuilder sb, int val) { }

	// RVA: 0x1EF31E0 Offset: 0x1EF31E0 VA: 0x1EF31E0
	private static void WriteDate(StringBuilder sb, int yr, int mnth, int day) { }

	// RVA: 0x1EF32A4 Offset: 0x1EF32A4 VA: 0x1EF32A4
	private static void WriteTime(StringBuilder sb, int hr, int min, int sec, int ms) { }

	// RVA: 0x1EF33A8 Offset: 0x1EF33A8 VA: 0x1EF33A8
	private static void WriteTimeFullPrecision(StringBuilder sb, int hr, int min, int sec, int fraction) { }

	// RVA: 0x1EF35A8 Offset: 0x1EF35A8 VA: 0x1EF35A8
	private static void WriteTimeZone(StringBuilder sb, TimeSpan zone) { }

	// RVA: 0x1EF3678 Offset: 0x1EF3678 VA: 0x1EF3678
	private static void WriteTimeZone(StringBuilder sb, bool negTimeZone, int hr, int min) { }

	// RVA: 0x1EF3768 Offset: 0x1EF3768 VA: 0x1EF3768
	private static void BreakDownXsdDateTime(long val, out int yr, out int mnth, out int day, out int hr, out int min, out int sec, out int ms) { }

	// RVA: 0x1EF399C Offset: 0x1EF399C VA: 0x1EF399C
	private static void BreakDownXsdDate(long val, out int yr, out int mnth, out int day, out bool negTimeZone, out int hr, out int min) { }

	// RVA: 0x1EF3B58 Offset: 0x1EF3B58 VA: 0x1EF3B58
	private static void BreakDownXsdTime(long val, out int hr, out int min, out int sec, out int ms) { }

	// RVA: 0x1EF3CA8 Offset: 0x1EF3CA8 VA: 0x1EF3CA8
	public static string XsdDateTimeToString(long val) { }

	// RVA: 0x1EF3DC0 Offset: 0x1EF3DC0 VA: 0x1EF3DC0
	public static string XsdDateToString(long val) { }

	// RVA: 0x1EF3EB0 Offset: 0x1EF3EB0 VA: 0x1EF3EB0
	public static string XsdTimeToString(long val) { }

	// RVA: 0x1EF3F94 Offset: 0x1EF3F94 VA: 0x1EF3F94
	public static string SqlDateTimeToString(int dateticks, uint timeticks) { }

	// RVA: 0x1EF407C Offset: 0x1EF407C VA: 0x1EF407C
	public static DateTime SqlDateTimeToDateTime(int dateticks, uint timeticks) { }

	// RVA: 0x1EF414C Offset: 0x1EF414C VA: 0x1EF414C
	public static string SqlSmallDateTimeToString(short dateticks, ushort timeticks) { }

	// RVA: 0x1EF4214 Offset: 0x1EF4214 VA: 0x1EF4214
	public static DateTime SqlSmallDateTimeToDateTime(short dateticks, ushort timeticks) { }

	// RVA: 0x1EF4298 Offset: 0x1EF4298 VA: 0x1EF4298
	public static DateTime XsdKatmaiDateToDateTime(byte[] data, int offset) { }

	// RVA: 0x1EF43A8 Offset: 0x1EF43A8 VA: 0x1EF43A8
	public static DateTime XsdKatmaiDateTimeToDateTime(byte[] data, int offset) { }

	// RVA: 0x1EF467C Offset: 0x1EF467C VA: 0x1EF467C
	public static DateTime XsdKatmaiTimeToDateTime(byte[] data, int offset) { }

	// RVA: 0x1EF46F0 Offset: 0x1EF46F0 VA: 0x1EF46F0
	public static DateTimeOffset XsdKatmaiDateOffsetToDateTimeOffset(byte[] data, int offset) { }

	// RVA: 0x1EF4764 Offset: 0x1EF4764 VA: 0x1EF4764
	public static DateTimeOffset XsdKatmaiDateTimeOffsetToDateTimeOffset(byte[] data, int offset) { }

	// RVA: 0x1EF4884 Offset: 0x1EF4884 VA: 0x1EF4884
	public static DateTimeOffset XsdKatmaiTimeOffsetToDateTimeOffset(byte[] data, int offset) { }

	// RVA: 0x1EF48F8 Offset: 0x1EF48F8 VA: 0x1EF48F8
	public static string XsdKatmaiDateToString(byte[] data, int offset) { }

	// RVA: 0x1EF49F4 Offset: 0x1EF49F4 VA: 0x1EF49F4
	public static string XsdKatmaiDateTimeToString(byte[] data, int offset) { }

	// RVA: 0x1EF4C3C Offset: 0x1EF4C3C VA: 0x1EF4C3C
	public static string XsdKatmaiTimeToString(byte[] data, int offset) { }

	// RVA: 0x1EF4D54 Offset: 0x1EF4D54 VA: 0x1EF4D54
	public static string XsdKatmaiDateOffsetToString(byte[] data, int offset) { }

	// RVA: 0x1EF4E70 Offset: 0x1EF4E70 VA: 0x1EF4E70
	public static string XsdKatmaiDateTimeOffsetToString(byte[] data, int offset) { }

	// RVA: 0x1EF50D0 Offset: 0x1EF50D0 VA: 0x1EF50D0
	public static string XsdKatmaiTimeOffsetToString(byte[] data, int offset) { }

	// RVA: 0x1EF4328 Offset: 0x1EF4328 VA: 0x1EF4328
	private static long GetKatmaiDateTicks(byte[] data, ref int pos) { }

	// RVA: 0x1EF4448 Offset: 0x1EF4448 VA: 0x1EF4448
	private static long GetKatmaiTimeTicks(byte[] data, ref int pos) { }

	// RVA: 0x1EF4824 Offset: 0x1EF4824 VA: 0x1EF4824
	private static long GetKatmaiTimeZoneTicks(byte[] data, int pos) { }

	// RVA: 0x1EF4B5C Offset: 0x1EF4B5C VA: 0x1EF4B5C
	private static int GetFractions(DateTime dt) { }

	// RVA: 0x1EF4FF0 Offset: 0x1EF4FF0 VA: 0x1EF4FF0
	private static int GetFractions(DateTimeOffset dt) { }

	// RVA: 0x1EF5200 Offset: 0x1EF5200 VA: 0x1EF5200
	private static void .cctor() { }
}

// Namespace: System.Xml
