// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 344898-344947

public class CopyDepthPass : ScriptableRenderPass // TypeDefIndex: 5850
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE00A4C Offset: 0xE00A4C VA: 0xE00A4C
	private RenderTargetHandle <source>k__BackingField; // 0x64
	[CompilerGeneratedAttribute] // RVA: 0xE00A5C Offset: 0xE00A5C VA: 0xE00A5C
	private RenderTargetHandle <destination>k__BackingField; // 0x68
	private Material m_CopyDepthMaterial; // 0x70
	private const string m_ProfilerTag = "Copy Depth";
	private int m_ScaleBiasId; // 0x78

	// Properties
	private RenderTargetHandle source { get; set; }
	private RenderTargetHandle destination { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE01DB0 Offset: 0xE01DB0 VA: 0xE01DB0
	// RVA: 0x1BBBC48 Offset: 0x1BBBC48 VA: 0x1BBBC48
	private RenderTargetHandle get_source() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01DC0 Offset: 0xE01DC0 VA: 0xE01DC0
	// RVA: 0x1BBBC50 Offset: 0x1BBBC50 VA: 0x1BBBC50
	private void set_source(RenderTargetHandle value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01DD0 Offset: 0xE01DD0 VA: 0xE01DD0
	// RVA: 0x1BBBC58 Offset: 0x1BBBC58 VA: 0x1BBBC58
	private RenderTargetHandle get_destination() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01DE0 Offset: 0xE01DE0 VA: 0xE01DE0
	// RVA: 0x1BBBC60 Offset: 0x1BBBC60 VA: 0x1BBBC60
	private void set_destination(RenderTargetHandle value) { }

	// RVA: 0x1BB66F0 Offset: 0x1BB66F0 VA: 0x1BB66F0
	public void .ctor(RenderPassEvent evt, Material copyDepthMaterial) { }

	// RVA: 0x1BB8E50 Offset: 0x1BB8E50 VA: 0x1BB8E50
	public void Setup(RenderTargetHandle source, RenderTargetHandle destination) { }

	// RVA: 0x1BBBC68 Offset: 0x1BBBC68 VA: 0x1BBBC68 Slot: 4
	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

	// RVA: 0x1BBBD68 Offset: 0x1BBBD68 VA: 0x1BBBD68 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BBC24C Offset: 0x1BBC24C VA: 0x1BBC24C Slot: 5
	public override void FrameCleanup(CommandBuffer cmd) { }
}

// Namespace: UnityEngine.Rendering.Universal.Internal
