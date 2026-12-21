// namespace: (global)
// kind: class
// source: dump.cs lines 309392-309452

internal abstract class RenderGraph.RenderPass // TypeDefIndex: 5023
{
	// Fields
	internal string name; // 0x10
	internal int index; // 0x18
	internal ProfilingSampler customSampler; // 0x20
	internal List<RenderGraphResource> resourceReadList; // 0x28
	internal List<RenderGraphMutableResource> resourceWriteList; // 0x30
	internal List<RenderGraphResource> usedRendererListList; // 0x38
	internal bool enableAsyncCompute; // 0x40
	protected RenderGraphMutableResource[] m_ColorBuffers; // 0x48
	protected RenderGraphMutableResource m_DepthBuffer; // 0x50
	protected int m_MaxColorBufferIndex; // 0x5C

	// Properties
	internal RenderGraphMutableResource depthBuffer { get; }
	internal RenderGraphMutableResource[] colorBuffers { get; }
	internal int colorBufferMaxIndex { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal RenderFunc<PassData> GetExecuteDelegate<PassData>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D258 Offset: 0x1F5D258 VA: 0x1F5D258
	|-RenderGraph.RenderPass.GetExecuteDelegate<object>
	*/

	// RVA: -1 Offset: -1 Slot: 4
	internal abstract void Execute(RenderGraphContext renderGraphContext);

	// RVA: -1 Offset: -1 Slot: 5
	internal abstract void Release(RenderGraphContext renderGraphContext);

	// RVA: -1 Offset: -1 Slot: 6
	internal abstract bool HasRenderFunc();

	// RVA: 0x1BDFEAC Offset: 0x1BDFEAC VA: 0x1BDFEAC
	internal RenderGraphMutableResource get_depthBuffer() { }

	// RVA: 0x1BDFEBC Offset: 0x1BDFEBC VA: 0x1BDFEBC
	internal RenderGraphMutableResource[] get_colorBuffers() { }

	// RVA: 0x1BDFEC4 Offset: 0x1BDFEC4 VA: 0x1BDFEC4
	internal int get_colorBufferMaxIndex() { }

	// RVA: 0x1BDFECC Offset: 0x1BDFECC VA: 0x1BDFECC
	internal void Clear() { }

	// RVA: 0x1BDFFF4 Offset: 0x1BDFFF4 VA: 0x1BDFFF4
	internal void SetColorBuffer(in RenderGraphMutableResource resource, int index) { }

	// RVA: 0x1BE00D8 Offset: 0x1BE00D8 VA: 0x1BE00D8
	internal void SetDepthBuffer(in RenderGraphMutableResource resource, DepthAccess flags) { }

	// RVA: 0x1BE0170 Offset: 0x1BE0170 VA: 0x1BE0170
	protected void .ctor() { }
}

// Namespace: 
