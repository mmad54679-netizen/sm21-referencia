// namespace: Cinemachine.Utility
// kind: class
// source: dump.cs lines 360913-360938

public class CinemachineDebug // TypeDefIndex: 6285
{
	// Fields
	private static HashSet<Object> mClients; // 0x0
	public static CinemachineDebug.OnGUIDelegate OnGUIHandlers; // 0x8
	private static List<StringBuilder> mAvailableStringBuilders; // 0x10

	// Methods

	// RVA: 0x27F3E48 Offset: 0x27F3E48 VA: 0x27F3E48
	public static void ReleaseScreenPos(Object client) { }

	// RVA: 0x27F3EE8 Offset: 0x27F3EE8 VA: 0x27F3EE8
	public static Rect GetScreenPos(Object client, string text, GUIStyle style) { }

	// RVA: 0x27F4144 Offset: 0x27F4144 VA: 0x27F4144
	public static StringBuilder SBFromPool() { }

	// RVA: 0x27F41FC Offset: 0x27F41FC VA: 0x27F41FC
	public static void ReturnToPool(StringBuilder sb) { }

	// RVA: 0x27F42AC Offset: 0x27F42AC VA: 0x27F42AC
	public void .ctor() { }
}

// Namespace: 
