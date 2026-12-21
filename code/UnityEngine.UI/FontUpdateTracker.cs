// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 297796-297820

public static class FontUpdateTracker // TypeDefIndex: 4727
{
	// Fields
	private static Dictionary<Font, HashSet<Text>> m_Tracked; // 0x0

	// Methods

	// RVA: 0x208C30C Offset: 0x208C30C VA: 0x208C30C
	public static void TrackText(Text t) { }

	// RVA: 0x208C518 Offset: 0x208C518 VA: 0x208C518
	private static void RebuildForFont(Font f) { }

	// RVA: 0x208C65C Offset: 0x208C65C VA: 0x208C65C
	public static void UntrackText(Text t) { }

	// RVA: 0x208C82C Offset: 0x208C82C VA: 0x208C82C
	private static void .cctor() { }
}

// Namespace: UnityEngine.UI
[DisallowMultipleComponent] // RVA: 0xDE8E30 Offset: 0xDE8E30 VA: 0xDE8E30
[RequireComponent] // RVA: 0xDE8E30 Offset: 0xDE8E30 VA: 0xDE8E30
[RequireComponent] // RVA: 0xDE8E30 Offset: 0xDE8E30 VA: 0xDE8E30
[ExecuteAlways] // RVA: 0xDE8E30 Offset: 0xDE8E30 VA: 0xDE8E30
