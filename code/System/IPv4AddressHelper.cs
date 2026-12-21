// namespace: System
// kind: class
// source: dump.cs lines 211262-211288

internal static class IPv4AddressHelper // TypeDefIndex: 2576
{
	// Methods

	// RVA: 0x23A4A98 Offset: 0x23A4A98 VA: 0x23A4A98
	internal static string ParseCanonicalName(string str, int start, int end, ref bool isLoopback) { }

	// RVA: 0x23A4D98 Offset: 0x23A4D98 VA: 0x23A4D98
	internal static int ParseHostNumber(string str, int start, int end) { }

	// RVA: 0x23A4E88 Offset: 0x23A4E88 VA: 0x23A4E88
	internal static bool IsValid(char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile, bool unknownScheme) { }

	// RVA: 0x23A4EBC Offset: 0x23A4EBC VA: 0x23A4EBC
	internal static bool IsValidCanonical(char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile) { }

	// RVA: 0x23A4FFC Offset: 0x23A4FFC VA: 0x23A4FFC
	internal static long ParseNonCanonical(char* name, int start, ref int end, bool notImplicitFile) { }

	// RVA: 0x23A4D08 Offset: 0x23A4D08 VA: 0x23A4D08
	private static bool Parse(string name, byte* numbers, int start, int end) { }

	// RVA: 0x23A4DCC Offset: 0x23A4DCC VA: 0x23A4DCC
	private static bool ParseCanonical(string name, byte* numbers, int start, int end) { }
}

// Namespace: System
