// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 341868-342223

public class UniversalRenderPipelineAsset : RenderPipelineAsset, ISerializationCallbackReceiver // TypeDefIndex: 5761
{
	// Fields
	private Shader m_DefaultShader; // 0x18
	private ScriptableRenderer[] m_Renderers; // 0x20
	[SerializeField] // RVA: 0xDFF2D4 Offset: 0xDFF2D4 VA: 0xDFF2D4
	private int k_AssetVersion; // 0x28
	[SerializeField] // RVA: 0xDFF2E4 Offset: 0xDFF2E4 VA: 0xDFF2E4
	private int k_AssetPreviousVersion; // 0x2C
	[SerializeField] // RVA: 0xDFF2F4 Offset: 0xDFF2F4 VA: 0xDFF2F4
	private RendererType m_RendererType; // 0x30
	[EditorBrowsableAttribute] // RVA: 0xDFF304 Offset: 0xDFF304 VA: 0xDFF304
	[SerializeField] // RVA: 0xDFF304 Offset: 0xDFF304 VA: 0xDFF304
	internal ScriptableRendererData m_RendererData; // 0x38
	[SerializeField] // RVA: 0xDFF340 Offset: 0xDFF340 VA: 0xDFF340
	internal ScriptableRendererData[] m_RendererDataList; // 0x40
	[SerializeField] // RVA: 0xDFF350 Offset: 0xDFF350 VA: 0xDFF350
	internal int m_DefaultRendererIndex; // 0x48
	[SerializeField] // RVA: 0xDFF360 Offset: 0xDFF360 VA: 0xDFF360
	private bool m_RequireDepthTexture; // 0x4C
	[SerializeField] // RVA: 0xDFF370 Offset: 0xDFF370 VA: 0xDFF370
	private bool m_RequireOpaqueTexture; // 0x4D
	[SerializeField] // RVA: 0xDFF380 Offset: 0xDFF380 VA: 0xDFF380
	private Downsampling m_OpaqueDownsampling; // 0x50
	[SerializeField] // RVA: 0xDFF390 Offset: 0xDFF390 VA: 0xDFF390
	private bool m_SupportsTerrainHoles; // 0x54
	[SerializeField] // RVA: 0xDFF3A0 Offset: 0xDFF3A0 VA: 0xDFF3A0
	private bool m_SupportsHDR; // 0x55
	[SerializeField] // RVA: 0xDFF3B0 Offset: 0xDFF3B0 VA: 0xDFF3B0
	private MsaaQuality m_MSAA; // 0x58
	[SerializeField] // RVA: 0xDFF3C0 Offset: 0xDFF3C0 VA: 0xDFF3C0
	private float m_RenderScale; // 0x5C
	[SerializeField] // RVA: 0xDFF3D0 Offset: 0xDFF3D0 VA: 0xDFF3D0
	private LightRenderingMode m_MainLightRenderingMode; // 0x60
	[SerializeField] // RVA: 0xDFF3E0 Offset: 0xDFF3E0 VA: 0xDFF3E0
	private bool m_MainLightShadowsSupported; // 0x64
	[SerializeField] // RVA: 0xDFF3F0 Offset: 0xDFF3F0 VA: 0xDFF3F0
	private ShadowResolution m_MainLightShadowmapResolution; // 0x68
	[SerializeField] // RVA: 0xDFF400 Offset: 0xDFF400 VA: 0xDFF400
	private LightRenderingMode m_AdditionalLightsRenderingMode; // 0x6C
	[SerializeField] // RVA: 0xDFF410 Offset: 0xDFF410 VA: 0xDFF410
	private int m_AdditionalLightsPerObjectLimit; // 0x70
	[SerializeField] // RVA: 0xDFF420 Offset: 0xDFF420 VA: 0xDFF420
	private bool m_AdditionalLightShadowsSupported; // 0x74
	[SerializeField] // RVA: 0xDFF430 Offset: 0xDFF430 VA: 0xDFF430
	private ShadowResolution m_AdditionalLightsShadowmapResolution; // 0x78
	[SerializeField] // RVA: 0xDFF440 Offset: 0xDFF440 VA: 0xDFF440
	private float m_ShadowDistance; // 0x7C
	[SerializeField] // RVA: 0xDFF450 Offset: 0xDFF450 VA: 0xDFF450
	private ShadowCascadesOption m_ShadowCascades; // 0x80
	[SerializeField] // RVA: 0xDFF460 Offset: 0xDFF460 VA: 0xDFF460
	private float m_Cascade2Split; // 0x84
	[SerializeField] // RVA: 0xDFF470 Offset: 0xDFF470 VA: 0xDFF470
	private Vector3 m_Cascade4Split; // 0x88
	[SerializeField] // RVA: 0xDFF480 Offset: 0xDFF480 VA: 0xDFF480
	private float m_ShadowDepthBias; // 0x94
	[SerializeField] // RVA: 0xDFF490 Offset: 0xDFF490 VA: 0xDFF490
	private float m_ShadowNormalBias; // 0x98
	[SerializeField] // RVA: 0xDFF4A0 Offset: 0xDFF4A0 VA: 0xDFF4A0
	private bool m_SoftShadowsSupported; // 0x9C
	[SerializeField] // RVA: 0xDFF4B0 Offset: 0xDFF4B0 VA: 0xDFF4B0
	private bool m_UseSRPBatcher; // 0x9D
	[SerializeField] // RVA: 0xDFF4C0 Offset: 0xDFF4C0 VA: 0xDFF4C0
	private bool m_SupportsDynamicBatching; // 0x9E
	[SerializeField] // RVA: 0xDFF4D0 Offset: 0xDFF4D0 VA: 0xDFF4D0
	private bool m_MixedLightingSupported; // 0x9F
	[SerializeField] // RVA: 0xDFF4E0 Offset: 0xDFF4E0 VA: 0xDFF4E0
	private PipelineDebugLevel m_DebugLevel; // 0xA0
	[SerializeField] // RVA: 0xDFF4F0 Offset: 0xDFF4F0 VA: 0xDFF4F0
	private PostProcessingFeatureSet m_PostProcessingFeatureSet; // 0xA4
	[SerializeField] // RVA: 0xDFF500 Offset: 0xDFF500 VA: 0xDFF500
	private ColorGradingMode m_ColorGradingMode; // 0xA8
	[SerializeField] // RVA: 0xDFF510 Offset: 0xDFF510 VA: 0xDFF510
	private int m_ColorGradingLutSize; // 0xAC
	[SerializeField] // RVA: 0xDFF520 Offset: 0xDFF520 VA: 0xDFF520
	private ShadowQuality m_ShadowType; // 0xB0
	[SerializeField] // RVA: 0xDFF530 Offset: 0xDFF530 VA: 0xDFF530
	private bool m_LocalShadowsSupported; // 0xB4
	[SerializeField] // RVA: 0xDFF540 Offset: 0xDFF540 VA: 0xDFF540
	private ShadowResolution m_LocalShadowsAtlasResolution; // 0xB8
	[SerializeField] // RVA: 0xDFF550 Offset: 0xDFF550 VA: 0xDFF550
	private int m_MaxPixelLights; // 0xBC
	[SerializeField] // RVA: 0xDFF560 Offset: 0xDFF560 VA: 0xDFF560
	private ShadowResolution m_ShadowAtlasResolution; // 0xC0
	[SerializeField] // RVA: 0xDFF570 Offset: 0xDFF570 VA: 0xDFF570
	private ShaderVariantLogLevel m_ShaderVariantLogLevel; // 0xC4
	public const int k_MinLutSize = 16;
	public const int k_MaxLutSize = 65;

	// Properties
	public ScriptableRenderer scriptableRenderer { get; }
	internal ScriptableRendererData scriptableRendererData { get; }
	internal int[] rendererIndexList { get; }
	public bool supportsCameraDepthTexture { get; set; }
	public bool supportsCameraOpaqueTexture { get; set; }
	public Downsampling opaqueDownsampling { get; }
	public bool supportsTerrainHoles { get; }
	public bool supportsHDR { get; set; }
	public int msaaSampleCount { get; set; }
	public float renderScale { get; set; }
	public LightRenderingMode mainLightRenderingMode { get; }
	public bool supportsMainLightShadows { get; }
	public int mainLightShadowmapResolution { get; }
	public LightRenderingMode additionalLightsRenderingMode { get; }
	public int maxAdditionalLightsCount { get; set; }
	public bool supportsAdditionalLightShadows { get; }
	public int additionalLightsShadowmapResolution { get; }
	public float shadowDistance { get; set; }
	public ShadowCascadesOption shadowCascadeOption { get; set; }
	public float cascade2Split { get; }
	public Vector3 cascade4Split { get; }
	public float shadowDepthBias { get; set; }
	public float shadowNormalBias { get; set; }
	public bool supportsSoftShadows { get; }
	public bool supportsDynamicBatching { get; set; }
	public bool supportsMixedLighting { get; }
	public ShaderVariantLogLevel shaderVariantLogLevel { get; set; }
	public PipelineDebugLevel debugLevel { get; }
	public bool useSRPBatcher { get; set; }
	public PostProcessingFeatureSet postProcessingFeatureSet { get; set; }
	public ColorGradingMode colorGradingMode { get; set; }
	public int colorGradingLutSize { get; set; }
	public override Material defaultMaterial { get; }
	public override Material defaultParticleMaterial { get; }
	public override Material defaultLineMaterial { get; }
	public override Material defaultTerrainMaterial { get; }
	public override Material defaultUIMaterial { get; }
	public override Material defaultUIOverdrawMaterial { get; }
	public override Material defaultUIETC1SupportedMaterial { get; }
	public override Material default2DMaterial { get; }
	public override Shader defaultShader { get; }

	// Methods

	// RVA: 0x22A1798 Offset: 0x22A1798 VA: 0x22A1798
	public ScriptableRendererData LoadBuiltinRendererData(RendererType type = 1) { }

	// RVA: 0x22A17E0 Offset: 0x22A17E0 VA: 0x22A17E0 Slot: 22
	protected override RenderPipeline CreatePipeline() { }

	// RVA: 0x22A1AAC Offset: 0x22A1AAC VA: 0x22A1AAC
	private void DestroyRenderers() { }

	// RVA: 0x22A1B34 Offset: 0x22A1B34 VA: 0x22A1B34 Slot: 23
	protected override void OnValidate() { }

	// RVA: 0x22A1B5C Offset: 0x22A1B5C VA: 0x22A1B5C Slot: 24
	protected override void OnDisable() { }

	// RVA: 0x22A1958 Offset: 0x22A1958 VA: 0x22A1958
	private void CreateRenderers() { }

	// RVA: 0x22A1B84 Offset: 0x22A1B84 VA: 0x22A1B84
	private Material GetMaterial(DefaultMaterialType materialType) { }

	// RVA: 0x22A09FC Offset: 0x22A09FC VA: 0x22A09FC
	public ScriptableRenderer get_scriptableRenderer() { }

	// RVA: 0x229D2A4 Offset: 0x229D2A4 VA: 0x229D2A4
	public ScriptableRenderer GetRenderer(int index) { }

	// RVA: 0x22A1B8C Offset: 0x22A1B8C VA: 0x22A1B8C
	internal ScriptableRendererData get_scriptableRendererData() { }

	// RVA: 0x22A1C64 Offset: 0x22A1C64 VA: 0x22A1C64
	internal int[] get_rendererIndexList() { }

	// RVA: 0x22A1D10 Offset: 0x22A1D10 VA: 0x22A1D10
	public bool get_supportsCameraDepthTexture() { }

	// RVA: 0x22A1D18 Offset: 0x22A1D18 VA: 0x22A1D18
	public void set_supportsCameraDepthTexture(bool value) { }

	// RVA: 0x22A1D24 Offset: 0x22A1D24 VA: 0x22A1D24
	public bool get_supportsCameraOpaqueTexture() { }

	// RVA: 0x22A1D2C Offset: 0x22A1D2C VA: 0x22A1D2C
	public void set_supportsCameraOpaqueTexture(bool value) { }

	// RVA: 0x22A1D38 Offset: 0x22A1D38 VA: 0x22A1D38
	public Downsampling get_opaqueDownsampling() { }

	// RVA: 0x22A1D40 Offset: 0x22A1D40 VA: 0x22A1D40
	public bool get_supportsTerrainHoles() { }

	// RVA: 0x22A1D48 Offset: 0x22A1D48 VA: 0x22A1D48
	public bool get_supportsHDR() { }

	// RVA: 0x22A1D50 Offset: 0x22A1D50 VA: 0x22A1D50
	public void set_supportsHDR(bool value) { }

	// RVA: 0x22A1D5C Offset: 0x22A1D5C VA: 0x22A1D5C
	public int get_msaaSampleCount() { }

	// RVA: 0x22A1D64 Offset: 0x22A1D64 VA: 0x22A1D64
	public void set_msaaSampleCount(int value) { }

	// RVA: 0x22A1D6C Offset: 0x22A1D6C VA: 0x22A1D6C
	public float get_renderScale() { }

	// RVA: 0x22A1D74 Offset: 0x22A1D74 VA: 0x22A1D74
	public void set_renderScale(float value) { }

	// RVA: 0x22A1E48 Offset: 0x22A1E48 VA: 0x22A1E48
	public LightRenderingMode get_mainLightRenderingMode() { }

	// RVA: 0x22A1E50 Offset: 0x22A1E50 VA: 0x22A1E50
	public bool get_supportsMainLightShadows() { }

	// RVA: 0x22A1E58 Offset: 0x22A1E58 VA: 0x22A1E58
	public int get_mainLightShadowmapResolution() { }

	// RVA: 0x22A1E60 Offset: 0x22A1E60 VA: 0x22A1E60
	public LightRenderingMode get_additionalLightsRenderingMode() { }

	// RVA: 0x22A1E68 Offset: 0x22A1E68 VA: 0x22A1E68
	public int get_maxAdditionalLightsCount() { }

	// RVA: 0x22A1E70 Offset: 0x22A1E70 VA: 0x22A1E70
	public void set_maxAdditionalLightsCount(int value) { }

	// RVA: 0x22A1F4C Offset: 0x22A1F4C VA: 0x22A1F4C
	public bool get_supportsAdditionalLightShadows() { }

	// RVA: 0x22A1F54 Offset: 0x22A1F54 VA: 0x22A1F54
	public int get_additionalLightsShadowmapResolution() { }

	// RVA: 0x22A1F5C Offset: 0x22A1F5C VA: 0x22A1F5C
	public float get_shadowDistance() { }

	// RVA: 0x22A1F64 Offset: 0x22A1F64 VA: 0x22A1F64
	public void set_shadowDistance(float value) { }

	// RVA: 0x22A1FE4 Offset: 0x22A1FE4 VA: 0x22A1FE4
	public ShadowCascadesOption get_shadowCascadeOption() { }

	// RVA: 0x22A1FEC Offset: 0x22A1FEC VA: 0x22A1FEC
	public void set_shadowCascadeOption(ShadowCascadesOption value) { }

	// RVA: 0x22A1FF4 Offset: 0x22A1FF4 VA: 0x22A1FF4
	public float get_cascade2Split() { }

	// RVA: 0x22A1FFC Offset: 0x22A1FFC VA: 0x22A1FFC
	public Vector3 get_cascade4Split() { }

	// RVA: 0x22A2008 Offset: 0x22A2008 VA: 0x22A2008
	public float get_shadowDepthBias() { }

	// RVA: 0x22A2010 Offset: 0x22A2010 VA: 0x22A2010
	public void set_shadowDepthBias(float value) { }

	// RVA: 0x22A20D8 Offset: 0x22A20D8 VA: 0x22A20D8
	public float get_shadowNormalBias() { }

	// RVA: 0x22A20E0 Offset: 0x22A20E0 VA: 0x22A20E0
	public void set_shadowNormalBias(float value) { }

	// RVA: 0x22A2104 Offset: 0x22A2104 VA: 0x22A2104
	public bool get_supportsSoftShadows() { }

	// RVA: 0x22A210C Offset: 0x22A210C VA: 0x22A210C
	public bool get_supportsDynamicBatching() { }

	// RVA: 0x22A2114 Offset: 0x22A2114 VA: 0x22A2114
	public void set_supportsDynamicBatching(bool value) { }

	// RVA: 0x22A2120 Offset: 0x22A2120 VA: 0x22A2120
	public bool get_supportsMixedLighting() { }

	// RVA: 0x22A2128 Offset: 0x22A2128 VA: 0x22A2128
	public ShaderVariantLogLevel get_shaderVariantLogLevel() { }

	// RVA: 0x22A2130 Offset: 0x22A2130 VA: 0x22A2130
	public void set_shaderVariantLogLevel(ShaderVariantLogLevel value) { }

	// RVA: 0x22A2138 Offset: 0x22A2138 VA: 0x22A2138
	public PipelineDebugLevel get_debugLevel() { }

	// RVA: 0x22A2140 Offset: 0x22A2140 VA: 0x22A2140
	public bool get_useSRPBatcher() { }

	// RVA: 0x22A2148 Offset: 0x22A2148 VA: 0x22A2148
	public void set_useSRPBatcher(bool value) { }

	// RVA: 0x22A2154 Offset: 0x22A2154 VA: 0x22A2154
	public PostProcessingFeatureSet get_postProcessingFeatureSet() { }

	// RVA: 0x22A215C Offset: 0x22A215C VA: 0x22A215C
	public void set_postProcessingFeatureSet(PostProcessingFeatureSet value) { }

	// RVA: 0x22A2164 Offset: 0x22A2164 VA: 0x22A2164
	public ColorGradingMode get_colorGradingMode() { }

	// RVA: 0x22A216C Offset: 0x22A216C VA: 0x22A216C
	public void set_colorGradingMode(ColorGradingMode value) { }

	// RVA: 0x22A2174 Offset: 0x22A2174 VA: 0x22A2174
	public int get_colorGradingLutSize() { }

	// RVA: 0x22A217C Offset: 0x22A217C VA: 0x22A217C
	public void set_colorGradingLutSize(int value) { }

	// RVA: 0x22A2200 Offset: 0x22A2200 VA: 0x22A2200 Slot: 5
	public override Material get_defaultMaterial() { }

	// RVA: 0x22A2208 Offset: 0x22A2208 VA: 0x22A2208 Slot: 12
	public override Material get_defaultParticleMaterial() { }

	// RVA: 0x22A2210 Offset: 0x22A2210 VA: 0x22A2210 Slot: 13
	public override Material get_defaultLineMaterial() { }

	// RVA: 0x22A2218 Offset: 0x22A2218 VA: 0x22A2218 Slot: 14
	public override Material get_defaultTerrainMaterial() { }

	// RVA: 0x22A2220 Offset: 0x22A2220 VA: 0x22A2220 Slot: 15
	public override Material get_defaultUIMaterial() { }

	// RVA: 0x22A2228 Offset: 0x22A2228 VA: 0x22A2228 Slot: 16
	public override Material get_defaultUIOverdrawMaterial() { }

	// RVA: 0x22A2230 Offset: 0x22A2230 VA: 0x22A2230 Slot: 17
	public override Material get_defaultUIETC1SupportedMaterial() { }

	// RVA: 0x22A2238 Offset: 0x22A2238 VA: 0x22A2238 Slot: 18
	public override Material get_default2DMaterial() { }

	// RVA: 0x22A2240 Offset: 0x22A2240 VA: 0x22A2240 Slot: 19
	public override Shader get_defaultShader() { }

	// RVA: 0x22A22F4 Offset: 0x22A22F4 VA: 0x22A22F4 Slot: 25
	public void OnBeforeSerialize() { }

	// RVA: 0x22A22F8 Offset: 0x22A22F8 VA: 0x22A22F8 Slot: 26
	public void OnAfterDeserialize() { }

	// RVA: 0x22A2034 Offset: 0x22A2034 VA: 0x22A2034
	private float ValidateShadowBias(float value) { }

	// RVA: 0x22A1E94 Offset: 0x22A1E94 VA: 0x22A1E94
	private int ValidatePerObjectLights(int value) { }

	// RVA: 0x22A1D98 Offset: 0x22A1D98 VA: 0x22A1D98
	private float ValidateRenderScale(float value) { }

	// RVA: 0x22A23E8 Offset: 0x22A23E8 VA: 0x22A23E8
	internal bool ValidateRendererDataList(bool partial = False) { }

	// RVA: 0x22A246C Offset: 0x22A246C VA: 0x22A246C
	internal bool ValidateRendererData(int index) { }

	// RVA: 0x22A2534 Offset: 0x22A2534 VA: 0x22A2534
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[MovedFromAttribute] // RVA: 0xDFE40C Offset: 0xDFE40C VA: 0xDFE40C
