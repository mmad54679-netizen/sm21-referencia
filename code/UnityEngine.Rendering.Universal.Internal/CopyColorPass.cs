// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 344847-344897

public class CopyColorPass : ScriptableRenderPass // TypeDefIndex: 5849
{
	// Fields
	private int m_SampleOffsetShaderHandle; // 0x64
	private Material m_SamplingMaterial; // 0x68
	private Downsampling m_DownsamplingMethod; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE00A2C Offset: 0xE00A2C VA: 0xE00A2C
	private RenderTargetIdentifier <source>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE00A3C Offset: 0xE00A3C VA: 0xE00A3C
	private RenderTargetHandle <destination>k__BackingField; // 0xA0
	private const string m_ProfilerTag = "Copy Color";

	// Properties
	private RenderTargetIdentifier source { get; set; }
	private RenderTargetHandle destination { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE01D70 Offset: 0xE01D70 VA: 0xE01D70
	// RVA: 0x1BBB670 Offset: 0x1BBB670 VA: 0x1BBB670
	private RenderTargetIdentifier get_source() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01D80 Offset: 0xE01D80 VA: 0xE01D80
	// RVA: 0x1BBB688 Offset: 0x1BBB688 VA: 0x1BBB688
	private void set_source(RenderTargetIdentifier value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01D90 Offset: 0xE01D90 VA: 0xE01D90
	// RVA: 0x1BBB6A0 Offset: 0x1BBB6A0 VA: 0x1BBB6A0
	private RenderTargetHandle get_destination() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01DA0 Offset: 0xE01DA0 VA: 0xE01DA0
	// RVA: 0x1BBB6A8 Offset: 0x1BBB6A8 VA: 0x1BBB6A8
	private void set_destination(RenderTargetHandle value) { }

	// RVA: 0x1BB676C Offset: 0x1BB676C VA: 0x1BB676C
	public void .ctor(RenderPassEvent evt, Material samplingMaterial) { }

	// RVA: 0x1BB8E58 Offset: 0x1BB8E58 VA: 0x1BB8E58
	public void Setup(RenderTargetIdentifier source, RenderTargetHandle destination, Downsampling downsampling) { }

	// RVA: 0x1BBB6B0 Offset: 0x1BBB6B0 VA: 0x1BBB6B0 Slot: 4
	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescripor) { }

	// RVA: 0x1BBB818 Offset: 0x1BBB818 VA: 0x1BBB818 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BBBB44 Offset: 0x1BBBB44 VA: 0x1BBBB44 Slot: 5
	public override void FrameCleanup(CommandBuffer cmd) { }
}

// Namespace: UnityEngine.Rendering.Universal.Internal
