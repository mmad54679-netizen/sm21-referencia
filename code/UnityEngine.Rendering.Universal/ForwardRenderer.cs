// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342285-342355

public sealed class ForwardRenderer : ScriptableRenderer // TypeDefIndex: 5765
{
	// Fields
	private const int k_DepthStencilBufferBits = 32;
	private const string k_CreateCameraTextures = "Create Camera Texture";
	private ColorGradingLutPass m_ColorGradingLutPass; // 0x80
	private DepthOnlyPass m_DepthPrepass; // 0x88
	private MainLightShadowCasterPass m_MainLightShadowCasterPass; // 0x90
	private AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass; // 0x98
	private DrawObjectsPass m_RenderOpaqueForwardPass; // 0xA0
	private DrawSkyboxPass m_DrawSkyboxPass; // 0xA8
	private CopyDepthPass m_CopyDepthPass; // 0xB0
	private CopyColorPass m_CopyColorPass; // 0xB8
	private TransparentSettingsPass m_TransparentSettingsPass; // 0xC0
	private DrawObjectsPass m_RenderTransparentForwardPass; // 0xC8
	private InvokeOnRenderObjectCallbackPass m_OnRenderObjectCallbackPass; // 0xD0
	private PostProcessPass m_PostProcessPass; // 0xD8
	private PostProcessPass m_FinalPostProcessPass; // 0xE0
	private FinalBlitPass m_FinalBlitPass; // 0xE8
	private CapturePass m_CapturePass; // 0xF0
	private RenderTargetHandle m_ActiveCameraColorAttachment; // 0xF8
	private RenderTargetHandle m_ActiveCameraDepthAttachment; // 0xFC
	private RenderTargetHandle m_CameraColorAttachment; // 0x100
	private RenderTargetHandle m_CameraDepthAttachment; // 0x104
	private RenderTargetHandle m_DepthTexture; // 0x108
	private RenderTargetHandle m_OpaqueColor; // 0x10C
	private RenderTargetHandle m_AfterPostProcessColor; // 0x110
	private RenderTargetHandle m_ColorGradingLut; // 0x114
	private ForwardLights m_ForwardLights; // 0x118
	private StencilState m_DefaultStencilState; // 0x120
	private Material m_BlitMaterial; // 0x130
	private Material m_CopyDepthMaterial; // 0x138
	private Material m_SamplingMaterial; // 0x140
	private Material m_ScreenspaceShadowsMaterial; // 0x148

	// Methods

	// RVA: 0x1BB57C0 Offset: 0x1BB57C0 VA: 0x1BB57C0
	public void .ctor(ForwardRendererData data) { }

	// RVA: 0x1BB6E74 Offset: 0x1BB6E74 VA: 0x1BB6E74 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1BB6F34 Offset: 0x1BB6F34 VA: 0x1BB6F34 Slot: 6
	public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BB8F70 Offset: 0x1BB8F70 VA: 0x1BB8F70 Slot: 7
	public override void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BB91B4 Offset: 0x1BB91B4 VA: 0x1BB91B4 Slot: 8
	public override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData) { }

	// RVA: 0x1BB930C Offset: 0x1BB930C VA: 0x1BB930C Slot: 9
	public override void FinishRendering(CommandBuffer cmd) { }

	// RVA: 0x1BB8A0C Offset: 0x1BB8A0C VA: 0x1BB8A0C
	private void CreateCameraRenderTarget(ScriptableRenderContext context, ref CameraData cameraData) { }

	// RVA: 0x1BB8D28 Offset: 0x1BB8D28 VA: 0x1BB8D28
	private void SetupBackbufferFormat(int msaaSamples, bool stereo) { }

	// RVA: 0x1BB8800 Offset: 0x1BB8800 VA: 0x1BB8800
	private bool RequiresIntermediateColorTexture(ref CameraData cameraData) { }

	// RVA: 0x1BB8768 Offset: 0x1BB8768 VA: 0x1BB8768
	private bool CanCopyDepth(ref CameraData cameraData) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFF264 Offset: 0xDFF264 VA: 0xDFF264
[Serializable]
