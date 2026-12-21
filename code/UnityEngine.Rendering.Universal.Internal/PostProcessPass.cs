// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 345108-345256

public class PostProcessPass : ScriptableRenderPass // TypeDefIndex: 5856
{
	// Fields
	private RenderTextureDescriptor m_Descriptor; // 0x64
	private RenderTargetHandle m_Source; // 0x98
	private RenderTargetHandle m_Destination; // 0x9C
	private RenderTargetHandle m_Depth; // 0xA0
	private RenderTargetHandle m_InternalLut; // 0xA4
	private const string k_RenderPostProcessingTag = "Render PostProcessing Effects";
	private const string k_RenderFinalPostProcessingTag = "Render Final PostProcessing Pass";
	private PostProcessPass.MaterialLibrary m_Materials; // 0xA8
	private PostProcessData m_Data; // 0xB0
	private DepthOfField m_DepthOfField; // 0xB8
	private MotionBlur m_MotionBlur; // 0xC0
	private PaniniProjection m_PaniniProjection; // 0xC8
	private Bloom m_Bloom; // 0xD0
	private LensDistortion m_LensDistortion; // 0xD8
	private ChromaticAberration m_ChromaticAberration; // 0xE0
	private Vignette m_Vignette; // 0xE8
	private ColorLookup m_ColorLookup; // 0xF0
	private ColorAdjustments m_ColorAdjustments; // 0xF8
	private Tonemapping m_Tonemapping; // 0x100
	private FilmGrain m_FilmGrain; // 0x108
	private const int k_MaxPyramidSize = 16;
	private readonly GraphicsFormat m_DefaultHDRFormat; // 0x110
	private bool m_UseRGBM; // 0x114
	private readonly GraphicsFormat m_SMAAEdgeFormat; // 0x118
	private readonly GraphicsFormat m_GaussianCoCFormat; // 0x11C
	private Matrix4x4 m_PrevViewProjM; // 0x120
	private bool m_ResetHistory; // 0x160
	private int m_DitheringTextureIndex; // 0x164
	private RenderTargetIdentifier[] m_MRT2; // 0x168
	private Vector4[] m_BokehKernel; // 0x170
	private int m_BokehHash; // 0x178
	private bool m_IsStereo; // 0x17C
	private bool m_IsFinalPass; // 0x17D
	private bool m_HasFinalPass; // 0x17E
	private bool m_EnableSRGBConversionIfNeeded; // 0x17F
	private Material m_BlitMaterial; // 0x180

	// Methods

	// RVA: 0x1BB67EC Offset: 0x1BB67EC VA: 0x1BB67EC
	public void .ctor(RenderPassEvent evt, PostProcessData data, Material blitMaterial) { }

	// RVA: 0x1BB6F1C Offset: 0x1BB6F1C VA: 0x1BB6F1C
	public void Cleanup() { }

	// RVA: 0x1BB8E78 Offset: 0x1BB8E78 VA: 0x1BB8E78
	public void Setup(in RenderTextureDescriptor baseDescriptor, in RenderTargetHandle source, in RenderTargetHandle destination, in RenderTargetHandle depth, in RenderTargetHandle internalLut, bool hasFinalPass, bool enableSRGBConversion) { }

	// RVA: 0x1BB8ECC Offset: 0x1BB8ECC VA: 0x1BB8ECC
	public void SetupFinalPass(in RenderTargetHandle source) { }

	// RVA: 0x1BBECC4 Offset: 0x1BBECC4 VA: 0x1BBECC4 Slot: 4
	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

	// RVA: 0x1BBEDF4 Offset: 0x1BBEDF4 VA: 0x1BBEDF4
	public void ResetHistory() { }

	// RVA: 0x1BBEE00 Offset: 0x1BBEE00 VA: 0x1BBEE00
	public bool CanRunOnTile() { }

	// RVA: 0x1BBEE08 Offset: 0x1BBEE08 VA: 0x1BBEE08 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BC0634 Offset: 0x1BC0634 VA: 0x1BC0634
	private RenderTextureDescriptor GetStereoCompatibleDescriptor() { }

	// RVA: 0x1BC06E0 Offset: 0x1BC06E0 VA: 0x1BC06E0
	private RenderTextureDescriptor GetStereoCompatibleDescriptor(int width, int height, GraphicsFormat format, int depthBufferBits = 0) { }

	// RVA: 0x1BC0778 Offset: 0x1BC0778 VA: 0x1BC0778
	private bool RequireSRGBConversionBlitToBackBuffer(CameraData cameraData) { }

	// RVA: 0x1BBF440 Offset: 0x1BBF440 VA: 0x1BBF440
	private void Render(CommandBuffer cmd, ref RenderingData renderingData) { }

	// RVA: 0x1BC09EC Offset: 0x1BC09EC VA: 0x1BC09EC
	private BuiltinRenderTextureType BlitDstDiscardContent(CommandBuffer cmd, RenderTargetIdentifier rt) { }

	// RVA: 0x1BC0B04 Offset: 0x1BC0B04 VA: 0x1BC0B04
	private void DoSubpixelMorphologicalAntialiasing(ref CameraData cameraData, CommandBuffer cmd, int source, int destination) { }

	// RVA: 0x1BC146C Offset: 0x1BC146C VA: 0x1BC146C
	private void DoDepthOfField(Camera camera, CommandBuffer cmd, int source, int destination, Rect pixelRect) { }

	// RVA: 0x1BC34AC Offset: 0x1BC34AC VA: 0x1BC34AC
	private void DoGaussianDepthOfField(Camera camera, CommandBuffer cmd, int source, int destination, Rect pixelRect) { }

	// RVA: 0x1BC4790 Offset: 0x1BC4790 VA: 0x1BC4790
	private void PrepareBokehKernel() { }

	// RVA: 0x1BC4A00 Offset: 0x1BC4A00 VA: 0x1BC4A00
	private static float GetMaxBokehRadiusInPixels(float viewportHeight) { }

	// RVA: 0x1BC4030 Offset: 0x1BC4030 VA: 0x1BC4030
	private void DoBokehDepthOfField(CommandBuffer cmd, int source, int destination, Rect pixelRect) { }

	// RVA: 0x1BC1580 Offset: 0x1BC1580 VA: 0x1BC1580
	private void DoMotionBlur(Camera camera, CommandBuffer cmd, int source, int destination) { }

	// RVA: 0x1BC1858 Offset: 0x1BC1858 VA: 0x1BC1858
	private void DoPaniniProjection(Camera camera, CommandBuffer cmd, int source, int destination) { }

	// RVA: 0x1BC4A7C Offset: 0x1BC4A7C VA: 0x1BC4A7C
	private Vector2 CalcViewExtents(Camera camera) { }

	// RVA: 0x1BC4B50 Offset: 0x1BC4B50 VA: 0x1BC4B50
	private Vector2 CalcCropExtents(Camera camera, float d) { }

	// RVA: 0x1BC1B1C Offset: 0x1BC1B1C VA: 0x1BC1B1C
	private void SetupBloom(CommandBuffer cmd, int source, Material uberMaterial) { }

	// RVA: 0x1BC28DC Offset: 0x1BC28DC VA: 0x1BC28DC
	private void SetupLensDistortion(Material material, bool isSceneView) { }

	// RVA: 0x1BC2C30 Offset: 0x1BC2C30 VA: 0x1BC2C30
	private void SetupChromaticAberration(Material material) { }

	// RVA: 0x1BC2D54 Offset: 0x1BC2D54 VA: 0x1BC2D54
	private void SetupVignette(Material material) { }

	// RVA: 0x1BC2F4C Offset: 0x1BC2F4C VA: 0x1BC2F4C
	private void SetupColorGrading(CommandBuffer cmd, ref RenderingData renderingData, Material material) { }

	// RVA: 0x1BC3324 Offset: 0x1BC3324 VA: 0x1BC3324
	private void SetupGrain(in CameraData cameraData, Material material) { }

	// RVA: 0x1BC33F0 Offset: 0x1BC33F0 VA: 0x1BC33F0
	private void SetupDithering(in CameraData cameraData, Material material) { }

	// RVA: 0x1BBF044 Offset: 0x1BBF044 VA: 0x1BBF044
	private void RenderFinalPass(CommandBuffer cmd, ref RenderingData renderingData) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01E30 Offset: 0xE01E30 VA: 0xE01E30
	// RVA: 0x1BC084C Offset: 0x1BC084C VA: 0x1BC084C
	private int <Render>g__GetSource|47_0(ref PostProcessPass.<>c__DisplayClass47_0 ) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01E40 Offset: 0xE01E40 VA: 0xE01E40
	// RVA: 0x1BC0854 Offset: 0x1BC0854 VA: 0x1BC0854
	private int <Render>g__GetDestination|47_1(ref PostProcessPass.<>c__DisplayClass47_0 ) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01E50 Offset: 0xE01E50 VA: 0xE01E50
	// RVA: 0x1BC0A8C Offset: 0x1BC0A8C VA: 0x1BC0A8C
	private void <Render>g__Swap|47_2(ref PostProcessPass.<>c__DisplayClass47_0 ) { }
}

// Namespace: 
