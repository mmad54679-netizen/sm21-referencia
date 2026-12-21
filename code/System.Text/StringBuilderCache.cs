// namespace: System.Text
// kind: class
// source: dump.cs lines 60496-60516

internal static class StringBuilderCache // TypeDefIndex: 464
{
	// Fields
	[ThreadStaticAttribute] // RVA: 0xD95F34 Offset: 0xD95F34 VA: 0xD95F34
	private static StringBuilder CachedInstance; // 0x80000000

	// Methods

	// RVA: 0x2387680 Offset: 0x2387680 VA: 0x2387680
	public static StringBuilder Acquire(int capacity = 16) { }

	// RVA: 0x2387744 Offset: 0x2387744 VA: 0x2387744
	public static void Release(StringBuilder sb) { }

	// RVA: 0x23877BC Offset: 0x23877BC VA: 0x23877BC
	public static string GetStringAndRelease(StringBuilder sb) { }
}

// Namespace: System.Text
[ComVisibleAttribute] // RVA: 0xD8EA94 Offset: 0xD8EA94 VA: 0xD8EA94
[Serializable]
