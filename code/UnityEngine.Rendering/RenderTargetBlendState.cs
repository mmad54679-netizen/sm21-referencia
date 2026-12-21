// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280503-280542

public struct RenderTargetBlendState : IEquatable<RenderTargetBlendState> // TypeDefIndex: 4288
{
	// Fields
	private byte m_WriteMask; // 0x0
	private byte m_SourceColorBlendMode; // 0x1
	private byte m_DestinationColorBlendMode; // 0x2
	private byte m_SourceAlphaBlendMode; // 0x3
	private byte m_DestinationAlphaBlendMode; // 0x4
	private byte m_ColorBlendOperation; // 0x5
	private byte m_AlphaBlendOperation; // 0x6
	private byte m_Padding; // 0x7

	// Properties
	public static RenderTargetBlendState defaultValue { get; }

	// Methods

	// RVA: 0x22F4F74 Offset: 0x22F4F74 VA: 0x22F4F74
	public static RenderTargetBlendState get_defaultValue() { }

	// RVA: 0xF546F0 Offset: 0xF546F0 VA: 0xF546F0
	public void .ctor(ColorWriteMask writeMask = 15, BlendMode sourceColorBlendMode = 1, BlendMode destinationColorBlendMode = 0, BlendMode sourceAlphaBlendMode = 1, BlendMode destinationAlphaBlendMode = 0, BlendOp colorBlendOperation = 0, BlendOp alphaBlendOperation = 0) { }

	// RVA: 0xF54714 Offset: 0xF54714 VA: 0xF54714 Slot: 4
	public bool Equals(RenderTargetBlendState other) { }

	// RVA: 0xF5471C Offset: 0xF5471C VA: 0xF5471C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF54724 Offset: 0xF54724 VA: 0xF54724 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[NativeHeaderAttribute] // RVA: 0xDB14C8 Offset: 0xDB14C8 VA: 0xDB14C8
[NativeHeaderAttribute] // RVA: 0xDB14C8 Offset: 0xDB14C8 VA: 0xDB14C8
[NativeHeaderAttribute] // RVA: 0xDB14C8 Offset: 0xDB14C8 VA: 0xDB14C8
[NativeHeaderAttribute] // RVA: 0xDB14C8 Offset: 0xDB14C8 VA: 0xDB14C8
[NativeTypeAttribute] // RVA: 0xDB14C8 Offset: 0xDB14C8 VA: 0xDB14C8
[NativeHeaderAttribute] // RVA: 0xDB14C8 Offset: 0xDB14C8 VA: 0xDB14C8
