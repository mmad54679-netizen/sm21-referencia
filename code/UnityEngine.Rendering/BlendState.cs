// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 279544-279581

public struct BlendState : IEquatable<BlendState> // TypeDefIndex: 4260
{
	// Fields
	private RenderTargetBlendState m_BlendState0; // 0x0
	private RenderTargetBlendState m_BlendState1; // 0x8
	private RenderTargetBlendState m_BlendState2; // 0x10
	private RenderTargetBlendState m_BlendState3; // 0x18
	private RenderTargetBlendState m_BlendState4; // 0x20
	private RenderTargetBlendState m_BlendState5; // 0x28
	private RenderTargetBlendState m_BlendState6; // 0x30
	private RenderTargetBlendState m_BlendState7; // 0x38
	private byte m_SeparateMRTBlendStates; // 0x40
	private byte m_AlphaToMask; // 0x41
	private short m_Padding; // 0x42

	// Properties
	public static BlendState defaultValue { get; }

	// Methods

	// RVA: 0x22F4E58 Offset: 0x22F4E58 VA: 0x22F4E58
	public static BlendState get_defaultValue() { }

	// RVA: 0xF54028 Offset: 0xF54028 VA: 0xF54028
	public void .ctor(bool separateMRTBlend = False, bool alphaToMask = False) { }

	// RVA: 0xF54038 Offset: 0xF54038 VA: 0xF54038 Slot: 4
	public bool Equals(BlendState other) { }

	// RVA: 0xF54078 Offset: 0xF54078 VA: 0xF54078 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF54080 Offset: 0xF54080 VA: 0xF54080 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[UsedByNativeCodeAttribute] // RVA: 0xDB1284 Offset: 0xDB1284 VA: 0xDB1284
