// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 343101-343123

internal class PostProcessPassCompat : ScriptableRenderPass // TypeDefIndex: 5800
{
	// Fields
	private RenderTargetHandle m_Source; // 0x64
	private RenderTargetHandle m_Destination; // 0x68
	private RenderTextureDescriptor m_Descriptor; // 0x6C
	private RenderTargetHandle m_TemporaryColorTexture; // 0xA0
	private bool m_IsOpaquePostProcessing; // 0xA4
	private const string k_RenderPostProcessingTag = "Render PostProcessing Effects (Compat)";

	// Methods

	// RVA: 0x2293624 Offset: 0x2293624 VA: 0x2293624
	public void .ctor(RenderPassEvent evt, bool renderOpaques = False) { }

	// RVA: 0x22936CC Offset: 0x22936CC VA: 0x22936CC
	public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle sourceHandle, RenderTargetHandle destinationHandle) { }

	// RVA: 0x22936F0 Offset: 0x22936F0 VA: 0x22936F0 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }
}

// Namespace: UnityEngine.Rendering.Universal
