// namespace: System
// kind: class
// source: dump.cs lines 211289-211318

internal static class IPv6AddressHelper // TypeDefIndex: 2577
{
	// Methods

	// RVA: 0x23A5348 Offset: 0x23A5348 VA: 0x23A5348
	internal static string ParseCanonicalName(string str, int start, ref bool isLoopback, ref string scopeId) { }

	// RVA: 0x23A58F8 Offset: 0x23A58F8 VA: 0x23A58F8
	internal static string CreateCanonicalName(ushort* numbers) { }

	// RVA: 0x23A5F04 Offset: 0x23A5F04 VA: 0x23A5F04
	private static KeyValuePair<int, int> FindCompressionRange(ushort* numbers) { }

	// RVA: 0x23A5FDC Offset: 0x23A5FDC VA: 0x23A5FDC
	private static bool ShouldHaveIpv4Embedded(ushort* numbers) { }

	// RVA: 0x23A606C Offset: 0x23A606C VA: 0x23A606C
	private static bool InternalIsValid(char* name, int start, ref int end, bool validateStrictAddress) { }

	// RVA: 0x23A6340 Offset: 0x23A6340 VA: 0x23A6340
	internal static bool IsValid(char* name, int start, ref int end) { }

	// RVA: 0x23A6348 Offset: 0x23A6348 VA: 0x23A6348
	internal static bool IsValidStrict(char* name, int start, ref int end) { }

	// RVA: 0x23A540C Offset: 0x23A540C VA: 0x23A540C
	internal static bool Parse(string address, ushort* numbers, int start, ref string scopeId) { }
}

// Namespace: System
