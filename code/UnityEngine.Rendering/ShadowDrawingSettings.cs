// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280730-280763

public struct ShadowDrawingSettings : IEquatable<ShadowDrawingSettings> // TypeDefIndex: 4291
{
	// Fields
	private CullingResults m_CullingResults; // 0x0
	private int m_LightIndex; // 0x10
	private int m_UseRenderingLayerMaskTest; // 0x14
	private ShadowSplitData m_SplitData; // 0x18

	// Properties
	public ShadowSplitData splitData { get; set; }

	// Methods

	// RVA: 0xF551A0 Offset: 0xF551A0 VA: 0xF551A0
	public ShadowSplitData get_splitData() { }

	// RVA: 0xF551B0 Offset: 0xF551B0 VA: 0xF551B0
	public void set_splitData(ShadowSplitData value) { }

	// RVA: 0xF551CC Offset: 0xF551CC VA: 0xF551CC
	public void .ctor(CullingResults cullingResults, int lightIndex) { }

	// RVA: 0xF55230 Offset: 0xF55230 VA: 0xF55230 Slot: 4
	public bool Equals(ShadowDrawingSettings other) { }

	// RVA: 0xF55270 Offset: 0xF55270 VA: 0xF55270 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF55278 Offset: 0xF55278 VA: 0xF55278 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[UsedByNativeCodeAttribute] // RVA: 0xDB15C8 Offset: 0xDB15C8 VA: 0xDB15C8
