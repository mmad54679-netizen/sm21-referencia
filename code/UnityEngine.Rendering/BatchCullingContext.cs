// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 281266-281282

public struct BatchCullingContext // TypeDefIndex: 4306
{
	// Fields
	public readonly NativeArray<Plane> cullingPlanes; // 0x0
	public NativeArray<BatchVisibility> batchVisibility; // 0x10
	public NativeArray<int> visibleIndices; // 0x20
	public readonly LODParameters lodParameters; // 0x30

	// Methods

	// RVA: 0xF53EDC Offset: 0xF53EDC VA: 0xF53EDC
	public void .ctor(NativeArray<Plane> inCullingPlanes, NativeArray<BatchVisibility> inOutBatchVisibility, NativeArray<int> outVisibleIndices, LODParameters inLodParameters) { }
}

// Namespace: UnityEngine.Rendering
[NativeHeaderAttribute] // RVA: 0xDB16BC Offset: 0xDB16BC VA: 0xDB16BC
[UsedByNativeCodeAttribute] // RVA: 0xDB16BC Offset: 0xDB16BC VA: 0xDB16BC
