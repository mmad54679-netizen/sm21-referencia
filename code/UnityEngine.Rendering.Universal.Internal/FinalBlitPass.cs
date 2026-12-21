// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 345024-345044

public class FinalBlitPass : ScriptableRenderPass // TypeDefIndex: 5853
{
	// Fields
	private const string m_ProfilerTag = "Final Blit Pass";
	private RenderTargetHandle m_Source; // 0x64
	private Material m_BlitMaterial; // 0x68
	private TextureDimension m_TargetDimension; // 0x70

	// Methods

	// RVA: 0x1BB6B1C Offset: 0x1BB6B1C VA: 0x1BB6B1C
	public void .ctor(RenderPassEvent evt, Material blitMaterial) { }

	// RVA: 0x1BB8F60 Offset: 0x1BB8F60 VA: 0x1BB8F60
	public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle colorHandle) { }

	// RVA: 0x1BBC9C8 Offset: 0x1BBC9C8 VA: 0x1BBC9C8 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }
}

// Namespace: UnityEngine.Rendering.Universal.Internal
