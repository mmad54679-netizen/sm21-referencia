// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280442-280489

public struct RenderStateBlock : IEquatable<RenderStateBlock> // TypeDefIndex: 4286
{
	// Fields
	private BlendState m_BlendState; // 0x0
	private RasterState m_RasterState; // 0x44
	private DepthState m_DepthState; // 0x54
	private StencilState m_StencilState; // 0x56
	private int m_StencilReference; // 0x64
	private RenderStateMask m_Mask; // 0x68

	// Properties
	public DepthState depthState { set; }
	public StencilState stencilState { set; }
	public int stencilReference { set; }
	public RenderStateMask mask { get; set; }

	// Methods

	// RVA: 0xF5466C Offset: 0xF5466C VA: 0xF5466C
	public void .ctor(RenderStateMask mask) { }

	// RVA: 0xF54674 Offset: 0xF54674 VA: 0xF54674
	public void set_depthState(DepthState value) { }

	// RVA: 0xF5467C Offset: 0xF5467C VA: 0xF5467C
	public void set_stencilState(StencilState value) { }

	// RVA: 0xF54688 Offset: 0xF54688 VA: 0xF54688
	public void set_stencilReference(int value) { }

	// RVA: 0xF54690 Offset: 0xF54690 VA: 0xF54690
	public RenderStateMask get_mask() { }

	// RVA: 0xF54698 Offset: 0xF54698 VA: 0xF54698
	public void set_mask(RenderStateMask value) { }

	// RVA: 0xF546A0 Offset: 0xF546A0 VA: 0xF546A0 Slot: 4
	public bool Equals(RenderStateBlock other) { }

	// RVA: 0xF546E0 Offset: 0xF546E0 VA: 0xF546E0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF546E8 Offset: 0xF546E8 VA: 0xF546E8 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[FlagsAttribute] // RVA: 0xDB14B8 Offset: 0xDB14B8 VA: 0xDB14B8
