// namespace: UnityEngine
// kind: class
// source: dump.cs lines 291624-291685

internal class WWWTranscoder // TypeDefIndex: 4579
{
	// Fields
	private static byte[] ucHexChars; // 0x0
	private static byte[] lcHexChars; // 0x8
	private static byte urlEscapeChar; // 0x10
	private static byte[] urlSpace; // 0x18
	private static byte[] dataSpace; // 0x20
	private static byte[] urlForbidden; // 0x28
	private static byte qpEscapeChar; // 0x30
	private static byte[] qpSpace; // 0x38
	private static byte[] qpForbidden; // 0x40

	// Methods

	// RVA: 0x2B73B40 Offset: 0x2B73B40 VA: 0x2B73B40
	private static byte Hex2Byte(byte[] b, int offset) { }

	// RVA: 0x2B73C00 Offset: 0x2B73C00 VA: 0x2B73C00
	private static byte[] Byte2Hex(byte b, byte[] hexChars) { }

	// RVA: 0x2B73270 Offset: 0x2B73270 VA: 0x2B73270
	public static byte[] URLEncode(byte[] toEncode) { }

	// RVA: 0x2B71CCC Offset: 0x2B71CCC VA: 0x2B71CCC
	public static string DataEncode(string toEncode, Encoding e) { }

	// RVA: 0x2B73AC8 Offset: 0x2B73AC8 VA: 0x2B73AC8
	public static byte[] DataEncode(byte[] toEncode) { }

	// RVA: 0x2B739EC Offset: 0x2B739EC VA: 0x2B739EC
	public static string QPEncode(string toEncode, Encoding e) { }

	// RVA: 0x2B73CC4 Offset: 0x2B73CC4 VA: 0x2B73CC4
	public static byte[] Encode(byte[] input, byte escapeChar, byte[] space, byte[] forbidden, bool uppercase) { }

	// RVA: 0x2B74018 Offset: 0x2B74018 VA: 0x2B74018
	private static bool ByteArrayContains(byte[] array, byte b) { }

	// RVA: 0x2B74064 Offset: 0x2B74064 VA: 0x2B74064
	public static byte[] URLDecode(byte[] toEncode) { }

	// RVA: 0x2B74380 Offset: 0x2B74380 VA: 0x2B74380
	private static bool ByteSubArrayEquals(byte[] array, int index, byte[] comperand) { }

	// RVA: 0x2B740D8 Offset: 0x2B740D8 VA: 0x2B740D8
	public static byte[] Decode(byte[] input, byte escapeChar, byte[] space) { }

	// RVA: 0x2B73954 Offset: 0x2B73954 VA: 0x2B73954
	public static bool SevenBitClean(string s, Encoding e) { }

	// RVA: 0x2B74408 Offset: 0x2B74408 VA: 0x2B74408
	public static bool SevenBitClean(byte[] input) { }

	// RVA: 0x2B74470 Offset: 0x2B74470 VA: 0x2B74470
	private static void .cctor() { }
}

// Namespace: UnityEngine.Networking
[NativeHeaderAttribute] // RVA: 0xDD5F8C Offset: 0xDD5F8C VA: 0xDD5F8C
[UsedByNativeCodeAttribute] // RVA: 0xDD5F8C Offset: 0xDD5F8C VA: 0xDD5F8C
[NativeHeaderAttribute] // RVA: 0xDD5F8C Offset: 0xDD5F8C VA: 0xDD5F8C
