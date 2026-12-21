// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280028-280074

public struct FilteringSettings : IEquatable<FilteringSettings> // TypeDefIndex: 4276
{
	// Fields
	private RenderQueueRange m_RenderQueueRange; // 0x0
	private int m_LayerMask; // 0x8
	private uint m_RenderingLayerMask; // 0xC
	private int m_ExcludeMotionVectorObjects; // 0x10
	private SortingLayerRange m_SortingLayerRange; // 0x14

	// Properties
	public RenderQueueRange renderQueueRange { set; }
	public int layerMask { set; }
	public uint renderingLayerMask { set; }
	public bool excludeMotionVectorObjects { set; }
	public SortingLayerRange sortingLayerRange { set; }

	// Methods

	// RVA: 0xF544E8 Offset: 0xF544E8 VA: 0xF544E8
	public void .ctor(Nullable<RenderQueueRange> renderQueueRange, int layerMask = -1, uint renderingLayerMask = 4294967295, int excludeMotionVectorObjects = 0) { }

	// RVA: 0xF544F4 Offset: 0xF544F4 VA: 0xF544F4
	public void set_renderQueueRange(RenderQueueRange value) { }

	// RVA: 0xF544FC Offset: 0xF544FC VA: 0xF544FC
	public void set_layerMask(int value) { }

	// RVA: 0xF54504 Offset: 0xF54504 VA: 0xF54504
	public void set_renderingLayerMask(uint value) { }

	// RVA: 0xF5450C Offset: 0xF5450C VA: 0xF5450C
	public void set_excludeMotionVectorObjects(bool value) { }

	// RVA: 0xF54518 Offset: 0xF54518 VA: 0xF54518
	public void set_sortingLayerRange(SortingLayerRange value) { }

	// RVA: 0xF54520 Offset: 0xF54520 VA: 0xF54520 Slot: 4
	public bool Equals(FilteringSettings other) { }

	// RVA: 0xF5457C Offset: 0xF5457C VA: 0xF5457C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF54584 Offset: 0xF54584 VA: 0xF54584 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
