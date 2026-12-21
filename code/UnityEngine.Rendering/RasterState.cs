// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280126-280156

public struct RasterState : IEquatable<RasterState> // TypeDefIndex: 4280
{
	// Fields
	public static readonly RasterState defaultValue; // 0x0
	private CullMode m_CullingMode; // 0x0
	private int m_OffsetUnits; // 0x4
	private float m_OffsetFactor; // 0x8
	private byte m_DepthClip; // 0xC
	private byte m_Padding1; // 0xD
	private byte m_Padding2; // 0xE
	private byte m_Padding3; // 0xF

	// Methods

	// RVA: 0xF54604 Offset: 0xF54604 VA: 0xF54604
	public void .ctor(CullMode cullingMode = 2, int offsetUnits = 0, float offsetFactor = 0, bool depthClip = True) { }

	// RVA: 0xF54610 Offset: 0xF54610 VA: 0xF54610 Slot: 4
	public bool Equals(RasterState other) { }

	// RVA: 0xF54618 Offset: 0xF54618 VA: 0xF54618 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF54620 Offset: 0xF54620 VA: 0xF54620 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x22FABD8 Offset: 0x22FABD8 VA: 0x22FABD8
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering
