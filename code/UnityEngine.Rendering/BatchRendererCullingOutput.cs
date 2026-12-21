// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 281283-281298

internal struct BatchRendererCullingOutput // TypeDefIndex: 4307
{
	// Fields
	public JobHandle cullingJobsFence; // 0x0
	public Plane* cullingPlanes; // 0x10
	public BatchVisibility* batchVisibility; // 0x18
	public int* visibleIndices; // 0x20
	public int cullingPlanesCount; // 0x28
	public int batchVisibilityCount; // 0x2C
	public int visibleIndicesCount; // 0x30
}

// Namespace: UnityEngine.Rendering
[RequiredByNativeCodeAttribute] // RVA: 0xDB1708 Offset: 0xDB1708 VA: 0xDB1708
[NativeHeaderAttribute] // RVA: 0xDB1708 Offset: 0xDB1708 VA: 0xDB1708
[NativeHeaderAttribute] // RVA: 0xDB1708 Offset: 0xDB1708 VA: 0xDB1708
