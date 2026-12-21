// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 345344-345371

public class ScreenSpaceShadowResolvePass : ScriptableRenderPass // TypeDefIndex: 5860
{
	// Fields
	private Material m_ScreenSpaceShadowsMaterial; // 0x68
	private RenderTargetHandle m_ScreenSpaceShadowmap; // 0x70
	private RenderTextureDescriptor m_RenderTextureDescriptor; // 0x74
	private const string m_ProfilerTag = "Resolve Shadows";

	// Methods

	// RVA: 0x1BC52E4 Offset: 0x1BC52E4 VA: 0x1BC52E4
	public void .ctor(RenderPassEvent evt, Material screenspaceShadowsMaterial) { }

	// RVA: 0x1BC5360 Offset: 0x1BC5360 VA: 0x1BC5360
	public void Setup(RenderTextureDescriptor baseDescriptor) { }

	// RVA: 0x1BC542C Offset: 0x1BC542C VA: 0x1BC542C Slot: 4
	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

	// RVA: 0x1BC54F8 Offset: 0x1BC54F8 VA: 0x1BC54F8 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BC5880 Offset: 0x1BC5880 VA: 0x1BC5880 Slot: 5
	public override void FrameCleanup(CommandBuffer cmd) { }
}

// Namespace: UnityEngine.Experimental.Rendering.LWRP
[ObsoleteAttribute] // RVA: 0xDFEE58 Offset: 0xDFEE58 VA: 0xDFEE58
