// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280764-280811

public struct ShadowSplitData : IEquatable<ShadowSplitData> // TypeDefIndex: 4292
{
	// Fields
	public static readonly int maximumCullingPlaneCount; // 0x0
	private int m_CullingPlaneCount; // 0x0
	[FixedBufferAttribute] // RVA: 0xDB41D4 Offset: 0xDB41D4 VA: 0xDB41D4
	internal ShadowSplitData.<m_CullingPlanes>e__FixedBuffer m_CullingPlanes; // 0x4
	private Vector4 m_CullingSphere; // 0xA4
	private float m_ShadowCascadeBlendCullingFactor; // 0xB4

	// Properties
	public int cullingPlaneCount { get; }
	public Vector4 cullingSphere { get; set; }
	public float shadowCascadeBlendCullingFactor { set; }

	// Methods

	// RVA: 0xF55280 Offset: 0xF55280 VA: 0xF55280
	public int get_cullingPlaneCount() { }

	// RVA: 0xF55288 Offset: 0xF55288 VA: 0xF55288
	public Vector4 get_cullingSphere() { }

	// RVA: 0xF55294 Offset: 0xF55294 VA: 0xF55294
	public void set_cullingSphere(Vector4 value) { }

	// RVA: 0xF552A0 Offset: 0xF552A0 VA: 0xF552A0
	public void set_shadowCascadeBlendCullingFactor(float value) { }

	// RVA: 0xF552A8 Offset: 0xF552A8 VA: 0xF552A8
	public Plane GetCullingPlane(int index) { }

	// RVA: 0xF552B0 Offset: 0xF552B0 VA: 0xF552B0 Slot: 4
	public bool Equals(ShadowSplitData other) { }

	// RVA: 0xF552F0 Offset: 0xF552F0 VA: 0xF552F0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF552F8 Offset: 0xF552F8 VA: 0xF552F8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x22FF628 Offset: 0x22FF628 VA: 0x22FF628
	private static void .cctor() { }
}

// Namespace: 
[UnsafeValueTypeAttribute] // RVA: 0xDB15D8 Offset: 0xDB15D8 VA: 0xDB15D8
[CompilerGeneratedAttribute] // RVA: 0xDB15D8 Offset: 0xDB15D8 VA: 0xDB15D8
