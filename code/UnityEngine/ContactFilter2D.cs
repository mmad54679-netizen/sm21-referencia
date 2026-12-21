// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 290368-290413

public struct ContactFilter2D // TypeDefIndex: 4537
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDD0FD4 Offset: 0xDD0FD4 VA: 0xDD0FD4
	public bool useTriggers; // 0x0
	[NativeNameAttribute] // RVA: 0xDD100C Offset: 0xDD100C VA: 0xDD100C
	public bool useLayerMask; // 0x1
	[NativeNameAttribute] // RVA: 0xDD1044 Offset: 0xDD1044 VA: 0xDD1044
	public bool useDepth; // 0x2
	[NativeNameAttribute] // RVA: 0xDD107C Offset: 0xDD107C VA: 0xDD107C
	public bool useOutsideDepth; // 0x3
	[NativeNameAttribute] // RVA: 0xDD10B4 Offset: 0xDD10B4 VA: 0xDD10B4
	public bool useNormalAngle; // 0x4
	[NativeNameAttribute] // RVA: 0xDD10EC Offset: 0xDD10EC VA: 0xDD10EC
	public bool useOutsideNormalAngle; // 0x5
	[NativeNameAttribute] // RVA: 0xDD1124 Offset: 0xDD1124 VA: 0xDD1124
	public LayerMask layerMask; // 0x8
	[NativeNameAttribute] // RVA: 0xDD115C Offset: 0xDD115C VA: 0xDD115C
	public float minDepth; // 0xC
	[NativeNameAttribute] // RVA: 0xDD1194 Offset: 0xDD1194 VA: 0xDD1194
	public float maxDepth; // 0x10
	[NativeNameAttribute] // RVA: 0xDD11CC Offset: 0xDD11CC VA: 0xDD11CC
	public float minNormalAngle; // 0x14
	[NativeNameAttribute] // RVA: 0xDD1204 Offset: 0xDD1204 VA: 0xDD1204
	public float maxNormalAngle; // 0x18

	// Methods

	// RVA: 0xF6B4A0 Offset: 0xF6B4A0 VA: 0xF6B4A0
	private void CheckConsistency() { }

	// RVA: 0xF6B4E0 Offset: 0xF6B4E0 VA: 0xF6B4E0
	public void SetLayerMask(LayerMask layerMask) { }

	// RVA: 0xF6B4F0 Offset: 0xF6B4F0 VA: 0xF6B4F0
	public void SetDepth(float minDepth, float maxDepth) { }

	// RVA: 0x2BACC90 Offset: 0x2BACC90 VA: 0x2BACC90
	internal static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth) { }

	// RVA: 0x2BACBF4 Offset: 0x2BACBF4 VA: 0x2BACBF4
	private static void CheckConsistency_Injected(ref ContactFilter2D _unity_self) { }
}

// Namespace: UnityEngine
[RequiredByNativeCodeAttribute] // RVA: 0xDD0BD0 Offset: 0xDD0BD0 VA: 0xDD0BD0
