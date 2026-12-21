// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 314258-314288

public static class CameraCaptureBridge // TypeDefIndex: 5143
{
	// Fields
	private static Dictionary<Camera, HashSet<Action<RenderTargetIdentifier, CommandBuffer>>> actionDict; // 0x0
	private static bool _enabled; // 0x8

	// Properties
	public static bool enabled { get; set; }

	// Methods

	// RVA: 0x1BE63F8 Offset: 0x1BE63F8 VA: 0x1BE63F8
	private static void .cctor() { }

	// RVA: 0x1BE646C Offset: 0x1BE646C VA: 0x1BE646C
	public static bool get_enabled() { }

	// RVA: 0x1BE64D4 Offset: 0x1BE64D4 VA: 0x1BE64D4
	public static void set_enabled(bool value) { }

	// RVA: 0x1BE6544 Offset: 0x1BE6544 VA: 0x1BE6544
	public static IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> GetCaptureActions(Camera camera) { }

	// RVA: 0x1BE6628 Offset: 0x1BE6628 VA: 0x1BE6628
	public static void AddCaptureAction(Camera camera, Action<RenderTargetIdentifier, CommandBuffer> action) { }

	// RVA: 0x1BE6758 Offset: 0x1BE6758 VA: 0x1BE6758
	public static void RemoveCaptureAction(Camera camera, Action<RenderTargetIdentifier, CommandBuffer> action) { }
}

// Namespace: UnityEngine.Rendering
