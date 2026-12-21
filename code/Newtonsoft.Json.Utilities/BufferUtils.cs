// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 380775-380792

internal static class BufferUtils // TypeDefIndex: 6832
{
	// Methods

	[NullableContextAttribute] // RVA: 0xE1AFD8 Offset: 0xE1AFD8 VA: 0xE1AFD8
	// RVA: 0x200A54C Offset: 0x200A54C VA: 0x200A54C
	public static char[] RentBuffer(IArrayPool<char> bufferPool, int minSize) { }

	// RVA: 0x200A624 Offset: 0x200A624 VA: 0x200A624
	public static void ReturnBuffer(IArrayPool<char> bufferPool, char[] buffer) { }

	// RVA: 0x200A6F0 Offset: 0x200A6F0 VA: 0x200A6F0
	public static char[] EnsureBufferSize(IArrayPool<char> bufferPool, int size, char[] buffer) { }
}

// Namespace: Newtonsoft.Json.Utilities
[NullableContextAttribute] // RVA: 0xE13950 Offset: 0xE13950 VA: 0xE13950
[NullableAttribute] // RVA: 0xE13950 Offset: 0xE13950 VA: 0xE13950
