// namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
// kind: class
// source: dump.cs lines 309302-309391

public class RenderGraph // TypeDefIndex: 5022
{
	// Fields
	public static readonly int kMaxMRTCount; // 0x0
	private RenderGraphResourceRegistry m_Resources; // 0x10
	private RenderGraphObjectPool m_RenderGraphPool; // 0x18
	private List<RenderGraph.RenderPass> m_RenderPasses; // 0x20
	private List<RenderGraphResource> m_RendererLists; // 0x28
	private RenderGraphDebugParams m_DebugParameters; // 0x30
	private RenderGraphLogger m_Logger; // 0x38

	// Properties
	public bool enabled { get; }
	public RTHandleProperties rtHandleProperties { get; }

	// Methods

	// RVA: 0x1BDD150 Offset: 0x1BDD150 VA: 0x1BDD150
	public bool get_enabled() { }

	// RVA: 0x1BDD16C Offset: 0x1BDD16C VA: 0x1BDD16C
	public RTHandleProperties get_rtHandleProperties() { }

	// RVA: 0x1BDD1C8 Offset: 0x1BDD1C8 VA: 0x1BDD1C8
	public void .ctor(bool supportMSAA, MSAASamples initialSampleCount) { }

	// RVA: 0x1BDD588 Offset: 0x1BDD588 VA: 0x1BDD588
	public void Cleanup() { }

	// RVA: 0x1BDD7E8 Offset: 0x1BDD7E8 VA: 0x1BDD7E8
	public void RegisterDebug() { }

	// RVA: 0x1BDD7EC Offset: 0x1BDD7EC VA: 0x1BDD7EC
	public void UnRegisterDebug() { }

	// RVA: 0x1BDD7F0 Offset: 0x1BDD7F0 VA: 0x1BDD7F0
	public RenderGraphMutableResource ImportTexture(RTHandle rt, int shaderProperty = 0) { }

	// RVA: 0x1BDD8F4 Offset: 0x1BDD8F4 VA: 0x1BDD8F4
	public RenderGraphMutableResource CreateTexture(TextureDesc desc, int shaderProperty = 0) { }

	// RVA: 0x1BDDA6C Offset: 0x1BDDA6C VA: 0x1BDDA6C
	public RenderGraphMutableResource CreateTexture(in RenderGraphResource texture, int shaderProperty = 0) { }

	// RVA: 0x1BDDBAC Offset: 0x1BDDBAC VA: 0x1BDDBAC
	public TextureDesc GetTextureDesc(in RenderGraphResource texture) { }

	// RVA: 0x1BDDC58 Offset: 0x1BDDC58 VA: 0x1BDDC58
	public RenderGraphResource CreateRendererList(in RendererListDesc desc) { }

	// RVA: -1 Offset: -1
	public RenderGraphBuilder AddRenderPass<PassData>(string passName, out PassData passData, ProfilingSampler sampler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D2F4 Offset: 0x1F5D2F4 VA: 0x1F5D2F4
	|-RenderGraph.AddRenderPass<object>
	*/

	// RVA: 0x1BDDD24 Offset: 0x1BDDD24 VA: 0x1BDDD24
	public void Execute(ScriptableRenderContext renderContext, CommandBuffer cmd, in RenderGraphExecuteParams parameters) { }

	// RVA: 0x1BDEB78 Offset: 0x1BDEB78 VA: 0x1BDEB78
	private void .ctor() { }

	// RVA: 0x1BDEC68 Offset: 0x1BDEC68 VA: 0x1BDEC68
	private void PreRenderPassSetRenderTargets(in RenderGraph.RenderPass pass, RenderGraphContext rgContext) { }

	// RVA: 0x1BDE8F0 Offset: 0x1BDE8F0 VA: 0x1BDE8F0
	private void PreRenderPassExecute(int passIndex, in RenderGraph.RenderPass pass, RenderGraphContext rgContext) { }

	// RVA: 0x1BDE9A0 Offset: 0x1BDE9A0 VA: 0x1BDE9A0
	private void PostRenderPassExecute(int passIndex, in RenderGraph.RenderPass pass, RenderGraphContext rgContext) { }

	// RVA: 0x1BDEA88 Offset: 0x1BDEA88 VA: 0x1BDEA88
	private void ClearRenderPasses() { }

	// RVA: 0x1BDE35C Offset: 0x1BDE35C VA: 0x1BDE35C
	private void LogFrameInformation(int renderingWidth, int renderingHeight) { }

	// RVA: 0x1BDE690 Offset: 0x1BDE690 VA: 0x1BDE690
	private void LogRendererListsCreation() { }

	// RVA: 0x1BDE78C Offset: 0x1BDE78C VA: 0x1BDE78C
	private void LogRenderPassBegin(in RenderGraph.RenderPass pass) { }

	// RVA: 0x1BDFE58 Offset: 0x1BDFE58 VA: 0x1BDFE58
	private static void .cctor() { }
}

// Namespace: 
