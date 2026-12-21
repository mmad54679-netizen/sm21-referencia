// namespace: System
// kind: class
// source: dump.cs lines 44453-44538

public static class BitConverter // TypeDefIndex: 178
{
	// Fields
	public static readonly bool IsLittleEndian; // 0x0

	// Methods

	// RVA: 0x1FFB404 Offset: 0x1FFB404 VA: 0x1FFB404
	private static bool AmILittleEndian() { }

	// RVA: 0x1FFB40C Offset: 0x1FFB40C VA: 0x1FFB40C
	public static byte[] GetBytes(bool value) { }

	// RVA: 0x1FFB484 Offset: 0x1FFB484 VA: 0x1FFB484
	public static byte[] GetBytes(char value) { }

	// RVA: 0x1FFB4E8 Offset: 0x1FFB4E8 VA: 0x1FFB4E8
	public static byte[] GetBytes(short value) { }

	// RVA: 0x1FFB55C Offset: 0x1FFB55C VA: 0x1FFB55C
	public static byte[] GetBytes(int value) { }

	// RVA: 0x1FFB5D0 Offset: 0x1FFB5D0 VA: 0x1FFB5D0
	public static byte[] GetBytes(long value) { }

	[CLSCompliantAttribute] // RVA: 0xD972B0 Offset: 0xD972B0 VA: 0xD972B0
	// RVA: 0x1FFB644 Offset: 0x1FFB644 VA: 0x1FFB644
	public static byte[] GetBytes(ushort value) { }

	[CLSCompliantAttribute] // RVA: 0xD972C4 Offset: 0xD972C4 VA: 0xD972C4
	// RVA: 0x1FFB6A8 Offset: 0x1FFB6A8 VA: 0x1FFB6A8
	public static byte[] GetBytes(uint value) { }

	[CLSCompliantAttribute] // RVA: 0xD972D8 Offset: 0xD972D8 VA: 0xD972D8
	// RVA: 0x1FFB70C Offset: 0x1FFB70C VA: 0x1FFB70C
	public static byte[] GetBytes(ulong value) { }

	// RVA: 0x1FFB770 Offset: 0x1FFB770 VA: 0x1FFB770
	public static byte[] GetBytes(float value) { }

	// RVA: 0x1FFB7D4 Offset: 0x1FFB7D4 VA: 0x1FFB7D4
	public static byte[] GetBytes(double value) { }

	// RVA: 0x1FFB838 Offset: 0x1FFB838 VA: 0x1FFB838
	public static short ToInt16(byte[] value, int startIndex) { }

	// RVA: 0x1FFB948 Offset: 0x1FFB948 VA: 0x1FFB948
	public static int ToInt32(byte[] value, int startIndex) { }

	// RVA: 0x1FFBA74 Offset: 0x1FFBA74 VA: 0x1FFBA74
	public static long ToInt64(byte[] value, int startIndex) { }

	[CLSCompliantAttribute] // RVA: 0xD972EC Offset: 0xD972EC VA: 0xD972EC
	// RVA: 0x1FFBBCC Offset: 0x1FFBBCC VA: 0x1FFBBCC
	public static ushort ToUInt16(byte[] value, int startIndex) { }

	[CLSCompliantAttribute] // RVA: 0xD97300 Offset: 0xD97300 VA: 0xD97300
	// RVA: 0x1FFBC90 Offset: 0x1FFBC90 VA: 0x1FFBC90
	public static uint ToUInt32(byte[] value, int startIndex) { }

	[CLSCompliantAttribute] // RVA: 0xD97314 Offset: 0xD97314 VA: 0xD97314
	// RVA: 0x1FFBD54 Offset: 0x1FFBD54 VA: 0x1FFBD54
	public static ulong ToUInt64(byte[] value, int startIndex) { }

	// RVA: 0x1FFBE18 Offset: 0x1FFBE18 VA: 0x1FFBE18
	private static char GetHexValue(int i) { }

	// RVA: 0x1FFBE30 Offset: 0x1FFBE30 VA: 0x1FFBE30
	public static string ToString(byte[] value, int startIndex, int length) { }

	// RVA: 0x1FFC19C Offset: 0x1FFC19C VA: 0x1FFC19C
	public static string ToString(byte[] value) { }

	// RVA: 0x1FFC244 Offset: 0x1FFC244 VA: 0x1FFC244
	public static long DoubleToInt64Bits(double value) { }

	// RVA: 0x1FFC24C Offset: 0x1FFC24C VA: 0x1FFC24C
	public static double Int64BitsToDouble(long value) { }

	// RVA: 0x1FFC254 Offset: 0x1FFC254 VA: 0x1FFC254
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D928 Offset: 0xD8D928 VA: 0xD8D928
[Serializable]
