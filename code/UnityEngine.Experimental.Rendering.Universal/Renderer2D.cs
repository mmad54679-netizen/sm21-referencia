// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 346362-346418

internal class Renderer2D : ScriptableRenderer // TypeDefIndex: 5882
{
	// Fields
	private ColorGradingLutPass m_ColorGradingLutPass; // 0x80
	private Render2DLightingPass m_Render2DLightingPass; // 0x88
	private PostProcessPass m_PostProcessPass; // 0x90
	private FinalBlitPass m_FinalBlitPass; // 0x98
	private PostProcessPass m_FinalPostProcessPass; // 0xA0
	private bool m_UseDepthStencilBuffer; // 0xA8
	private bool m_CreateColorTexture; // 0xA9
	private bool m_CreateDepthTexture; // 0xAA
	private readonly RenderTargetHandle k_ColorTextureHandle; // 0xAC
	private readonly RenderTargetHandle k_DepthTextureHandle; // 0xB0
	private readonly RenderTargetHandle k_AfterPostProcessColorHandle; // 0xB4
	private readonly RenderTargetHandle k_ColorGradingLutHandle; // 0xB8
	private Material m_BlitMaterial; // 0xC0
	private Renderer2DData m_Renderer2DData; // 0xC8

	// Properties
	internal bool createColorTexture { get; }
	internal bool createDepthTexture { get; }

	// Methods

	// RVA: 0x1C2FFE4 Offset: 0x1C2FFE4 VA: 0x1C2FFE4
	internal bool get_createColorTexture() { }

	// RVA: 0x1C2FFEC Offset: 0x1C2FFEC VA: 0x1C2FFEC
	internal bool get_createDepthTexture() { }

	// RVA: 0x1C2FFF4 Offset: 0x1C2FFF4 VA: 0x1C2FFF4
	public void .ctor(Renderer2DData data) { }

	// RVA: 0x1C3022C Offset: 0x1C3022C VA: 0x1C3022C Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1C30298 Offset: 0x1C30298 VA: 0x1C30298
	public Renderer2DData GetRenderer2DData() { }

	// RVA: 0x1C302A0 Offset: 0x1C302A0 VA: 0x1C302A0
	private void CreateRenderTextures(ref CameraData cameraData, bool forceCreateColorTexture, FilterMode colorTextureFilterMode, CommandBuffer cmd, out RenderTargetHandle colorTargetHandle, out RenderTargetHandle depthTargetHandle) { }

	// RVA: 0x1C30578 Offset: 0x1C30578 VA: 0x1C30578 Slot: 6
	public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1C30B24 Offset: 0x1C30B24 VA: 0x1C30B24 Slot: 8
	public override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData) { }

	// RVA: 0x1C30B84 Offset: 0x1C30B84 VA: 0x1C30B84 Slot: 9
	public override void FinishRendering(CommandBuffer cmd) { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal
[ReloadGroupAttribute] // RVA: 0xDFF068 Offset: 0xDFF068 VA: 0xDFF068
[ExcludeFromPresetAttribute] // RVA: 0xDFF068 Offset: 0xDFF068 VA: 0xDFF068
[MovedFromAttribute] // RVA: 0xDFF068 Offset: 0xDFF068 VA: 0xDFF068
[Serializable]
