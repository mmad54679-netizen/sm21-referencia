// namespace: System
// kind: class
// source: dump.cs lines 44636-44681

public static class Buffer // TypeDefIndex: 180
{
	// Methods

	// RVA: 0x1FFD168 Offset: 0x1FFD168 VA: 0x1FFD168
	internal static bool InternalBlockCopy(Array src, int srcOffsetBytes, Array dst, int dstOffsetBytes, int byteCount) { }

	// RVA: 0x1FFD16C Offset: 0x1FFD16C VA: 0x1FFD16C
	internal static int IndexOfByte(byte* src, byte value, int index, int count) { }

	// RVA: 0x1FFD288 Offset: 0x1FFD288 VA: 0x1FFD288
	private static int _ByteLength(Array array) { }

	// RVA: 0x1FFD28C Offset: 0x1FFD28C VA: 0x1FFD28C
	internal static void ZeroMemory(byte* src, long len) { }

	[ReliabilityContractAttribute] // RVA: 0xD97328 Offset: 0xD97328 VA: 0xD97328
	// RVA: 0x1FFD2B0 Offset: 0x1FFD2B0 VA: 0x1FFD2B0
	internal static void Memcpy(byte[] dest, int destIndex, byte* src, int srcIndex, int len) { }

	[ReliabilityContractAttribute] // RVA: 0xD97340 Offset: 0xD97340 VA: 0xD97340
	// RVA: 0x1FFD33C Offset: 0x1FFD33C VA: 0x1FFD33C
	internal static void Memcpy(byte* pDest, int destIndex, byte[] src, int srcIndex, int len) { }

	// RVA: 0x1FFD36C Offset: 0x1FFD36C VA: 0x1FFD36C
	public static int ByteLength(Array array) { }

	// RVA: 0x1FFD440 Offset: 0x1FFD440 VA: 0x1FFD440
	public static void BlockCopy(Array src, int srcOffset, Array dst, int dstOffset, int count) { }

	// RVA: 0x1FFD650 Offset: 0x1FFD650 VA: 0x1FFD650
	internal static void memcpy4(byte* dest, byte* src, int size) { }

	// RVA: 0x1FFD6DC Offset: 0x1FFD6DC VA: 0x1FFD6DC
	internal static void memcpy2(byte* dest, byte* src, int size) { }

	// RVA: 0x1FFD758 Offset: 0x1FFD758 VA: 0x1FFD758
	private static void memcpy1(byte* dest, byte* src, int size) { }

	// RVA: 0x1FFD2E0 Offset: 0x1FFD2E0 VA: 0x1FFD2E0
	internal static void Memcpy(byte* dest, byte* src, int size) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D950 Offset: 0xD8D950 VA: 0xD8D950
[Serializable]
