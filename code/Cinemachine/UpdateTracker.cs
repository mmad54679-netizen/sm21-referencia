// namespace: Cinemachine
// kind: class
// source: dump.cs lines 360219-360248

internal class UpdateTracker // TypeDefIndex: 6259
{
	// Fields
	private static Dictionary<Transform, UpdateTracker.UpdateStatus> mUpdateStatus; // 0x0
	private static List<Transform> sToDelete; // 0x8
	private static float mLastUpdateTime; // 0x10

	// Methods

	[RuntimeInitializeOnLoadMethodAttribute] // RVA: 0xE0D0B8 Offset: 0xE0D0B8 VA: 0xE0D0B8
	// RVA: 0x27F360C Offset: 0x27F360C VA: 0x27F360C
	private static void InitializeModule() { }

	// RVA: 0x27F3688 Offset: 0x27F3688 VA: 0x27F3688
	private static void UpdateTargets(UpdateTracker.UpdateClock currentClock) { }

	// RVA: 0x27F3AA8 Offset: 0x27F3AA8 VA: 0x27F3AA8
	public static UpdateTracker.UpdateClock GetPreferredUpdate(Transform target) { }

	// RVA: 0x27F3CCC Offset: 0x27F3CCC VA: 0x27F3CCC
	public static void OnUpdate(UpdateTracker.UpdateClock currentClock) { }

	// RVA: 0x27F3D8C Offset: 0x27F3D8C VA: 0x27F3D8C
	public void .ctor() { }

	// RVA: 0x27F3D94 Offset: 0x27F3D94 VA: 0x27F3D94
	private static void .cctor() { }
}

// Namespace: 
