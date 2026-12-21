// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 344948-344999

public class DepthOnlyPass : ScriptableRenderPass // TypeDefIndex: 5851
{
	// Fields
	private int kDepthBufferBits; // 0x64
	[CompilerGeneratedAttribute] // RVA: 0xE00A6C Offset: 0xE00A6C VA: 0xE00A6C
	private RenderTargetHandle <depthAttachmentHandle>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE00A7C Offset: 0xE00A7C VA: 0xE00A7C
	private RenderTextureDescriptor <descriptor>k__BackingField; // 0x6C
	private FilteringSettings m_FilteringSettings; // 0xA0
	private const string m_ProfilerTag = "Depth Prepass";
	private ProfilingSampler m_ProfilingSampler; // 0xB8
	private ShaderTagId m_ShaderTagId; // 0xC0

	// Properties
	private RenderTargetHandle depthAttachmentHandle { get; set; }
	internal RenderTextureDescriptor descriptor { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE01DF0 Offset: 0xE01DF0 VA: 0xE01DF0
	// RVA: 0x1BBC318 Offset: 0x1BBC318 VA: 0x1BBC318
	private RenderTargetHandle get_depthAttachmentHandle() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01E00 Offset: 0xE01E00 VA: 0xE01E00
	// RVA: 0x1BBC320 Offset: 0x1BBC320 VA: 0x1BBC320
	private void set_depthAttachmentHandle(RenderTargetHandle value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01E10 Offset: 0xE01E10 VA: 0xE01E10
	// RVA: 0x1BBC328 Offset: 0x1BBC328 VA: 0x1BBC328
	internal RenderTextureDescriptor get_descriptor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01E20 Offset: 0xE01E20 VA: 0xE01E20
	// RVA: 0x1BBC348 Offset: 0x1BBC348 VA: 0x1BBC348
	private void set_descriptor(RenderTextureDescriptor value) { }

	// RVA: 0x1BB6298 Offset: 0x1BB6298 VA: 0x1BB6298
	public void .ctor(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask) { }

	// RVA: 0x1BB8DD4 Offset: 0x1BB8DD4 VA: 0x1BB8DD4
	public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle depthAttachmentHandle) { }

	// RVA: 0x1BBC368 Offset: 0x1BBC368 VA: 0x1BBC368 Slot: 4
	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

	// RVA: 0x1BBC43C Offset: 0x1BBC43C VA: 0x1BBC43C Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BBC614 Offset: 0x1BBC614 VA: 0x1BBC614 Slot: 5
	public override void FrameCleanup(CommandBuffer cmd) { }
}

// Namespace: UnityEngine.Rendering.Universal.Internal
