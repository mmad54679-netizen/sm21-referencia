// namespace: Newtonsoft.Json.Utilities
// kind: struct
// source: dump.cs lines 379043-379106

internal struct DateTimeParser // TypeDefIndex: 6795
{
	// Fields
	public int Year; // 0x0
	public int Month; // 0x4
	public int Day; // 0x8
	public int Hour; // 0xC
	public int Minute; // 0x10
	public int Second; // 0x14
	public int Fraction; // 0x18
	public int ZoneHour; // 0x1C
	public int ZoneMinute; // 0x20
	public ParserTimeZone Zone; // 0x24
	private char[] _text; // 0x28
	private int _end; // 0x30
	private static readonly int[] Power10; // 0x0
	private static readonly int Lzyyyy; // 0x8
	private static readonly int Lzyyyy_; // 0xC
	private static readonly int Lzyyyy_MM; // 0x10
	private static readonly int Lzyyyy_MM_; // 0x14
	private static readonly int Lzyyyy_MM_dd; // 0x18
	private static readonly int Lzyyyy_MM_ddT; // 0x1C
	private static readonly int LzHH; // 0x20
	private static readonly int LzHH_; // 0x24
	private static readonly int LzHH_mm; // 0x28
	private static readonly int LzHH_mm_; // 0x2C
	private static readonly int LzHH_mm_ss; // 0x30
	private static readonly int Lz_; // 0x34
	private static readonly int Lz_zz; // 0x38

	// Methods

	// RVA: 0x200F434 Offset: 0x200F434 VA: 0x200F434
	private static void .cctor() { }

	// RVA: 0xF4B438 Offset: 0xF4B438 VA: 0xF4B438
	public bool Parse(char[] text, int startIndex, int length) { }

	// RVA: 0xF4B440 Offset: 0xF4B440 VA: 0xF4B440
	private bool ParseDate(int start) { }

	// RVA: 0xF4B448 Offset: 0xF4B448 VA: 0xF4B448
	private bool ParseTimeAndZoneAndWhitespace(int start) { }

	// RVA: 0xF4B450 Offset: 0xF4B450 VA: 0xF4B450
	private bool ParseTime(ref int start) { }

	// RVA: 0xF4B458 Offset: 0xF4B458 VA: 0xF4B458
	private bool ParseZone(int start) { }

	// RVA: 0xF4B460 Offset: 0xF4B460 VA: 0xF4B460
	private bool Parse4Digit(int start, out int num) { }

	// RVA: 0xF4B468 Offset: 0xF4B468 VA: 0xF4B468
	private bool Parse2Digit(int start, out int num) { }

	// RVA: 0xF4B470 Offset: 0xF4B470 VA: 0xF4B470
	private bool ParseChar(int start, char ch) { }
}

// Namespace: Newtonsoft.Json.Utilities
[ExtensionAttribute] // RVA: 0xE133F0 Offset: 0xE133F0 VA: 0xE133F0
[NullableAttribute] // RVA: 0xE133F0 Offset: 0xE133F0 VA: 0xE133F0
[NullableContextAttribute] // RVA: 0xE133F0 Offset: 0xE133F0 VA: 0xE133F0
