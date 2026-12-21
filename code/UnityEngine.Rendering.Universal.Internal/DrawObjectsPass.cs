// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 345000-345023

public class DrawObjectsPass : ScriptableRenderPass // TypeDefIndex: 5852
{
	// Fields
	private FilteringSettings m_FilteringSettings; // 0x64
	private RenderStateBlock m_RenderStateBlock; // 0x7C
	private List<ShaderTagId> m_ShaderTagIdList; // 0xE8
	private string m_ProfilerTag; // 0xF0
	private ProfilingSampler m_ProfilingSampler; // 0xF8
	private bool m_IsOpaque; // 0x100
	private static readonly int s_DrawObjectPassDataPropID; // 0x0

	// Methods

	// RVA: 0x1BB6488 Offset: 0x1BB6488 VA: 0x1BB6488
	public void .ctor(string profilerTag, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference) { }

	// RVA: 0x1BBC718 Offset: 0x1BBC718 VA: 0x1BBC718 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BBC964 Offset: 0x1BBC964 VA: 0x1BBC964
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering.Universal.Internal
