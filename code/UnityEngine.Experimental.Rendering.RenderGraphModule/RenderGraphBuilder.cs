// namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
// kind: struct
// source: dump.cs lines 309495-309540

public struct RenderGraphBuilder : IDisposable // TypeDefIndex: 5025
{
	// Fields
	private RenderGraph.RenderPass m_RenderPass; // 0x0
	private RenderGraphResourceRegistry m_Resources; // 0x8
	private bool m_Disposed; // 0x10

	// Methods

	// RVA: 0xF419D8 Offset: 0xF419D8 VA: 0xF419D8
	public RenderGraphMutableResource UseColorBuffer(in RenderGraphMutableResource input, int index) { }

	// RVA: 0xF419F4 Offset: 0xF419F4 VA: 0xF419F4
	public RenderGraphMutableResource UseDepthBuffer(in RenderGraphMutableResource input, DepthAccess flags) { }

	// RVA: 0xF41A10 Offset: 0xF41A10 VA: 0xF41A10
	public RenderGraphResource ReadTexture(in RenderGraphResource input) { }

	// RVA: 0xF41A18 Offset: 0xF41A18 VA: 0xF41A18
	public RenderGraphMutableResource WriteTexture(in RenderGraphMutableResource input) { }

	// RVA: 0xF41A34 Offset: 0xF41A34 VA: 0xF41A34
	public RenderGraphResource UseRendererList(in RenderGraphResource input) { }

	// RVA: -1 Offset: -1
	public void SetRenderFunc<PassData>(RenderFunc<PassData> renderFunc) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF377A8 Offset: 0xF377A8 VA: 0xF377A8
	|-RenderGraphBuilder.SetRenderFunc<object>
	*/

	// RVA: 0xF41A3C Offset: 0xF41A3C VA: 0xF41A3C
	public void EnableAsyncCompute(bool value) { }

	// RVA: 0xF41A5C Offset: 0xF41A5C VA: 0xF41A5C Slot: 4
	public void Dispose() { }

	// RVA: 0xF41A74 Offset: 0xF41A74 VA: 0xF41A74
	internal void .ctor(RenderGraph.RenderPass renderPass, RenderGraphResourceRegistry resources) { }

	// RVA: 0xF41A80 Offset: 0xF41A80 VA: 0xF41A80
	private void Dispose(bool disposing) { }
}

// Namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
