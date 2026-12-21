// namespace: System
// kind: class
// source: dump.cs lines 50118-50242

internal class Number // TypeDefIndex: 278
{
	// Methods

	// RVA: 0x1FDC080 Offset: 0x1FDC080 VA: 0x1FDC080
	public static bool NumberBufferToDecimal(byte* number, ref Decimal value) { }

	// RVA: 0x1FDC084 Offset: 0x1FDC084 VA: 0x1FDC084
	internal static bool NumberBufferToDouble(byte* number, ref double value) { }

	// RVA: 0x1FDC088 Offset: 0x1FDC088 VA: 0x1FDC088
	public static string FormatDecimal(Decimal value, string format, NumberFormatInfo info) { }

	// RVA: 0x1FDC1EC Offset: 0x1FDC1EC VA: 0x1FDC1EC
	public static string FormatDouble(double value, string format, NumberFormatInfo info) { }

	// RVA: 0x1FDC398 Offset: 0x1FDC398 VA: 0x1FDC398
	public static string FormatInt32(int value, string format, NumberFormatInfo info) { }

	// RVA: 0x1FDC4C8 Offset: 0x1FDC4C8 VA: 0x1FDC4C8
	public static string FormatUInt32(uint value, string format, NumberFormatInfo info) { }

	// RVA: 0x1FDC5F8 Offset: 0x1FDC5F8 VA: 0x1FDC5F8
	public static string FormatInt64(long value, string format, NumberFormatInfo info) { }

	// RVA: 0x1FDC724 Offset: 0x1FDC724 VA: 0x1FDC724
	public static string FormatUInt64(ulong value, string format, NumberFormatInfo info) { }

	// RVA: 0x1FDC850 Offset: 0x1FDC850 VA: 0x1FDC850
	public static string FormatSingle(float value, string format, NumberFormatInfo info) { }

	// RVA: 0x1FDC9FC Offset: 0x1FDC9FC VA: 0x1FDC9FC
	private static bool HexNumberToInt32(ref Number.NumberBuffer number, ref int value) { }

	// RVA: 0x1FDCAC8 Offset: 0x1FDCAC8 VA: 0x1FDCAC8
	private static bool HexNumberToInt64(ref Number.NumberBuffer number, ref long value) { }

	// RVA: 0x1FDCA30 Offset: 0x1FDCA30 VA: 0x1FDCA30
	private static bool HexNumberToUInt32(ref Number.NumberBuffer number, ref uint value) { }

	// RVA: 0x1FDCAFC Offset: 0x1FDCAFC VA: 0x1FDCAFC
	private static bool HexNumberToUInt64(ref Number.NumberBuffer number, ref ulong value) { }

	// RVA: 0x1FDCB98 Offset: 0x1FDCB98 VA: 0x1FDCB98
	private static bool IsWhite(char ch) { }

	// RVA: 0x1FDCBC0 Offset: 0x1FDCBC0 VA: 0x1FDCBC0
	private static bool NumberToInt32(ref Number.NumberBuffer number, ref int value) { }

	// RVA: 0x1FDCC4C Offset: 0x1FDCC4C VA: 0x1FDCC4C
	private static bool NumberToInt64(ref Number.NumberBuffer number, ref long value) { }

	// RVA: 0x1FDCCD0 Offset: 0x1FDCCD0 VA: 0x1FDCCD0
	private static bool NumberToUInt32(ref Number.NumberBuffer number, ref uint value) { }

	// RVA: 0x1FDCD54 Offset: 0x1FDCD54 VA: 0x1FDCD54
	private static bool NumberToUInt64(ref Number.NumberBuffer number, ref ulong value) { }

	// RVA: 0x1FDCDD8 Offset: 0x1FDCDD8 VA: 0x1FDCDD8
	private static char* MatchChars(char* p, string str) { }

	// RVA: 0x1FDCE4C Offset: 0x1FDCE4C VA: 0x1FDCE4C
	private static char* MatchChars(char* p, char* str) { }

	// RVA: 0x1FDCE98 Offset: 0x1FDCE98 VA: 0x1FDCE98
	internal static Decimal ParseDecimal(string value, NumberStyles options, NumberFormatInfo numfmt) { }

	// RVA: 0x1FDD180 Offset: 0x1FDD180 VA: 0x1FDD180
	internal static double ParseDouble(string value, NumberStyles options, NumberFormatInfo numfmt) { }

	// RVA: 0x1FDD3F0 Offset: 0x1FDD3F0 VA: 0x1FDD3F0
	internal static int ParseInt32(string s, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x1FDD558 Offset: 0x1FDD558 VA: 0x1FDD558
	internal static long ParseInt64(string value, NumberStyles options, NumberFormatInfo numfmt) { }

	// RVA: 0x1FDD6C0 Offset: 0x1FDD6C0 VA: 0x1FDD6C0
	private static bool ParseNumber(ref char* str, NumberStyles options, ref Number.NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal) { }

	// RVA: 0x1FDDBE8 Offset: 0x1FDDBE8 VA: 0x1FDDBE8
	internal static float ParseSingle(string value, NumberStyles options, NumberFormatInfo numfmt) { }

	// RVA: 0x1FDDE60 Offset: 0x1FDDE60 VA: 0x1FDDE60
	internal static uint ParseUInt32(string value, NumberStyles options, NumberFormatInfo numfmt) { }

	// RVA: 0x1FDDFA8 Offset: 0x1FDDFA8 VA: 0x1FDDFA8
	internal static ulong ParseUInt64(string value, NumberStyles options, NumberFormatInfo numfmt) { }

	// RVA: 0x1FDD004 Offset: 0x1FDD004 VA: 0x1FDD004
	private static void StringToNumber(string str, NumberStyles options, ref Number.NumberBuffer number, NumberFormatInfo info, bool parseDecimal) { }

	// RVA: 0x1FDE0F0 Offset: 0x1FDE0F0 VA: 0x1FDE0F0
	private static bool TrailingZeros(string s, int index) { }

	// RVA: 0x1FDE158 Offset: 0x1FDE158 VA: 0x1FDE158
	internal static bool TryParseDecimal(string value, NumberStyles options, NumberFormatInfo numfmt, out Decimal result) { }

	// RVA: 0x1FDE278 Offset: 0x1FDE278 VA: 0x1FDE278
	internal static bool TryParseDouble(string value, NumberStyles options, NumberFormatInfo numfmt, out double result) { }

	// RVA: 0x1FDE398 Offset: 0x1FDE398 VA: 0x1FDE398
	internal static bool TryParseInt32(string s, NumberStyles style, NumberFormatInfo info, out int result) { }

	// RVA: 0x1FDE4D0 Offset: 0x1FDE4D0 VA: 0x1FDE4D0
	internal static bool TryParseInt64(string s, NumberStyles style, NumberFormatInfo info, out long result) { }

	// RVA: 0x1FDE600 Offset: 0x1FDE600 VA: 0x1FDE600
	internal static bool TryParseSingle(string value, NumberStyles options, NumberFormatInfo numfmt, out float result) { }

	// RVA: 0x1FDE758 Offset: 0x1FDE758 VA: 0x1FDE758
	internal static bool TryParseUInt32(string s, NumberStyles style, NumberFormatInfo info, out uint result) { }

	// RVA: 0x1FDE874 Offset: 0x1FDE874 VA: 0x1FDE874
	internal static bool TryParseUInt64(string s, NumberStyles style, NumberFormatInfo info, out ulong result) { }

	// RVA: 0x1FDD3DC Offset: 0x1FDD3DC VA: 0x1FDD3DC
	internal static bool TryStringToNumber(string str, NumberStyles options, ref Number.NumberBuffer number, NumberFormatInfo numfmt, bool parseDecimal) { }

	[FriendAccessAllowedAttribute] // RVA: 0xD982F4 Offset: 0xD982F4 VA: 0xD982F4
	// RVA: 0x1FDE990 Offset: 0x1FDE990 VA: 0x1FDE990
	internal static bool TryStringToNumber(string str, NumberStyles options, ref Number.NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal) { }
}

// Namespace: 
[FriendAccessAllowedAttribute] // RVA: 0xD8DFC4 Offset: 0xD8DFC4 VA: 0xD8DFC4
