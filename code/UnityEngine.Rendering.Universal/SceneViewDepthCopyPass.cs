// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 343124-343157

internal class SceneViewDepthCopyPass : ScriptableRenderPass // TypeDefIndex: 5801
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE005BC Offset: 0xE005BC VA: 0xE005BC
	private RenderTargetHandle <source>k__BackingField; // 0x64
	private Material m_CopyDepthMaterial; // 0x68
	private const string m_ProfilerTag = "Copy Depth for Scene View";
	private int m_ScaleBiasId; // 0x70

	// Properties
	private RenderTargetHandle source { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE01A78 Offset: 0xE01A78 VA: 0xE01A78
	// RVA: 0x229547C Offset: 0x229547C VA: 0x229547C
	private RenderTargetHandle get_source() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01A88 Offset: 0xE01A88 VA: 0xE01A88
	// RVA: 0x2295484 Offset: 0x2295484 VA: 0x2295484
	private void set_source(RenderTargetHandle value) { }

	// RVA: 0x229548C Offset: 0x229548C VA: 0x229548C
	public void .ctor(RenderPassEvent evt, Material copyDepthMaterial) { }

	// RVA: 0x2295504 Offset: 0x2295504 VA: 0x2295504
	public void Setup(RenderTargetHandle source) { }

	// RVA: 0x229550C Offset: 0x229550C VA: 0x229550C Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }
}

// Namespace: UnityEngine.Rendering.Universal
[MovedFromAttribute] // RVA: 0xDFE890 Offset: 0xDFE890 VA: 0xDFE890
