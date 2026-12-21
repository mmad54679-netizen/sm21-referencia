// namespace: Mono.Security
// kind: class
// source: dump.cs lines 1358-1390

internal sealed class BitConverterLE // TypeDefIndex: 46
{
	// Methods

	// RVA: 0x21D4CC8 Offset: 0x21D4CC8 VA: 0x21D4CC8
	private static byte[] GetUIntBytes(byte* bytes) { }

	// RVA: 0x21D4DE4 Offset: 0x21D4DE4 VA: 0x21D4DE4
	private static byte[] GetULongBytes(byte* bytes) { }

	// RVA: 0x21D42EC Offset: 0x21D42EC VA: 0x21D42EC
	internal static byte[] GetBytes(int value) { }

	// RVA: 0x21D4F80 Offset: 0x21D4F80 VA: 0x21D4F80
	internal static byte[] GetBytes(float value) { }

	// RVA: 0x21D4FA4 Offset: 0x21D4FA4 VA: 0x21D4FA4
	internal static byte[] GetBytes(double value) { }

	// RVA: 0x21D4FC8 Offset: 0x21D4FC8 VA: 0x21D4FC8
	private static void UIntFromBytes(byte* dst, byte[] src, int startIndex) { }

	// RVA: 0x21D512C Offset: 0x21D512C VA: 0x21D512C
	private static void ULongFromBytes(byte* dst, byte[] src, int startIndex) { }

	// RVA: 0x21D5238 Offset: 0x21D5238 VA: 0x21D5238
	internal static float ToSingle(byte[] value, int startIndex) { }

	// RVA: 0x21D5268 Offset: 0x21D5268 VA: 0x21D5268
	internal static double ToDouble(byte[] value, int startIndex) { }
}

// Namespace: Mono.Security
