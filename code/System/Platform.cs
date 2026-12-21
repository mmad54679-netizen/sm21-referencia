// namespace: System
// kind: class
// source: dump.cs lines 211481-211503

internal static class Platform // TypeDefIndex: 2586
{
	// Fields
	private static bool checkedOS; // 0x0
	private static bool isMacOS; // 0x1
	private static bool isFreeBSD; // 0x2

	// Properties
	public static bool IsMacOS { get; }

	// Methods

	// RVA: 0x1AA1C74 Offset: 0x1AA1C74 VA: 0x1AA1C74
	private static extern int uname(IntPtr buf) { }

	// RVA: 0x1AA1CF4 Offset: 0x1AA1CF4 VA: 0x1AA1CF4
	private static void CheckOS() { }

	// RVA: 0x1AA1EC0 Offset: 0x1AA1EC0 VA: 0x1AA1EC0
	public static bool get_IsMacOS() { }
}

// Namespace: System
