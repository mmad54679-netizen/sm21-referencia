// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 344267-344402

public sealed class UniversalRenderPipeline : RenderPipeline // TypeDefIndex: 5831
{
	// Fields
	public const string k_ShaderTagName = "UniversalPipeline";
	private const string k_RenderCameraTag = "Render Camera";
	private static ProfilingSampler _CameraProfilingSampler; // 0x0
	private const int k_MaxVisibleAdditionalLightsMobile = 32;
	private const int k_MaxVisibleAdditionalLightsNonMobile = 256;
	private static List<XRDisplaySubsystem> xrDisplayList; // 0x8
	private static bool xrSkipRender; // 0x10
	private static List<XRDisplaySubsystem> displaySubsystemList; // 0x18
	private static List<Vector4> m_ShadowBiasData; // 0x20
	private Comparison<Camera> cameraComparison; // 0x18
	private static Lightmapping.RequestLightsDelegate lightsDelegate; // 0x28

	// Properties
	public static float maxShadowBias { get; }
	public static float minRenderScale { get; }
	public static float maxRenderScale { get; }
	public static int maxPerObjectLights { get; }
	public static int maxVisibleAdditionalLights { get; }
	internal static int maxScriptableRenderers { get; }
	public static UniversalRenderPipelineAsset asset { get; }

	// Methods

	// RVA: 0x229D77C Offset: 0x229D77C VA: 0x229D77C
	public static float get_maxShadowBias() { }

	// RVA: 0x229D784 Offset: 0x229D784 VA: 0x229D784
	public static float get_minRenderScale() { }

	// RVA: 0x229D790 Offset: 0x229D790 VA: 0x229D790
	public static float get_maxRenderScale() { }

	// RVA: 0x229D798 Offset: 0x229D798 VA: 0x229D798
	public static int get_maxPerObjectLights() { }

	// RVA: 0x229D7C0 Offset: 0x229D7C0 VA: 0x229D7C0
	public static int get_maxVisibleAdditionalLights() { }

	// RVA: 0x229D818 Offset: 0x229D818 VA: 0x229D818
	internal static int get_maxScriptableRenderers() { }

	// RVA: 0x229D820 Offset: 0x229D820 VA: 0x229D820
	public void .ctor(UniversalRenderPipelineAsset asset) { }

	// RVA: 0x229DB74 Offset: 0x229DB74 VA: 0x229DB74 Slot: 5
	protected override void Dispose(bool disposing) { }

	// RVA: 0x229DCE4 Offset: 0x229DCE4 VA: 0x229DCE4
	internal void SetupXRStates() { }

	// RVA: 0x229DF68 Offset: 0x229DF68 VA: 0x229DF68 Slot: 4
	protected override void Render(ScriptableRenderContext renderContext, Camera[] cameras) { }

	// RVA: 0x229ECD0 Offset: 0x229ECD0 VA: 0x229ECD0
	public static void RenderSingleCamera(ScriptableRenderContext context, Camera camera) { }

	// RVA: 0x229EF20 Offset: 0x229EF20 VA: 0x229EF20
	private static void RenderSingleCamera(ScriptableRenderContext context, CameraData cameraData, bool anyPostProcessingEnabled) { }

	// RVA: 0x229E454 Offset: 0x229E454 VA: 0x229E454
	private static void RenderCameraStack(ScriptableRenderContext context, Camera baseCamera) { }

	// RVA: 0x229EA9C Offset: 0x229EA9C VA: 0x229EA9C
	private static void UpdateVolumeFramework(Camera camera, UniversalAdditionalCameraData additionalCameraData) { }

	// RVA: 0x229FD2C Offset: 0x229FD2C VA: 0x229FD2C
	private static bool CheckPostProcessForDepth(in CameraData cameraData) { }

	// RVA: 0x229DB70 Offset: 0x229DB70 VA: 0x229DB70
	private static void SetSupportedRenderingFeatures() { }

	// RVA: 0x229EE74 Offset: 0x229EE74 VA: 0x229EE74
	private static void InitializeCameraData(Camera camera, UniversalAdditionalCameraData additionalCameraData, bool resolveFinalTarget, out CameraData cameraData) { }

	// RVA: 0x22A03A4 Offset: 0x22A03A4 VA: 0x22A03A4
	private static bool CanXRSDKUseSinglePass(Camera camera) { }

	// RVA: 0x229FE0C Offset: 0x229FE0C VA: 0x229FE0C
	private static void InitializeStackedCameraData(Camera baseCamera, UniversalAdditionalCameraData baseAdditionalCameraData, ref CameraData cameraData) { }

	// RVA: 0x229F908 Offset: 0x229F908 VA: 0x229F908
	private static void InitializeAdditionalCameraData(Camera camera, UniversalAdditionalCameraData additionalCameraData, bool resolveFinalTarget, ref CameraData cameraData) { }

	// RVA: 0x229F480 Offset: 0x229F480 VA: 0x229F480
	private static void InitializeRenderingData(UniversalRenderPipelineAsset settings, ref CameraData cameraData, ref CullingResults cullResults, bool anyPostProcessingEnabled, out RenderingData renderingData) { }

	// RVA: 0x22A0EC8 Offset: 0x22A0EC8 VA: 0x22A0EC8
	private static void InitializeShadowData(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights, bool mainLightCastShadows, bool additionalLightsCastShadows, out ShadowData shadowData) { }

	// RVA: 0x22A12AC Offset: 0x22A12AC VA: 0x22A12AC
	private static void InitializePostProcessingData(UniversalRenderPipelineAsset settings, out PostProcessingData postProcessingData) { }

	// RVA: 0x22A0D90 Offset: 0x22A0D90 VA: 0x22A0D90
	private static void InitializeLightData(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights, int mainLightIndex, out LightData lightData) { }

	// RVA: 0x22A12D8 Offset: 0x22A12D8 VA: 0x22A12D8
	private static PerObjectData GetPerObjectLightFlags(int additionalLightsCount) { }

	// RVA: 0x22A0BEC Offset: 0x22A0BEC VA: 0x22A0BEC
	private static int GetMainLightIndex(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights) { }

	// RVA: 0x229E144 Offset: 0x229E144 VA: 0x229E144
	private static void SetupPerFrameShaderConstants() { }

	// RVA: 0x229E374 Offset: 0x229E374 VA: 0x229E374
	public static bool IsGameCamera(Camera camera) { }

	// RVA: 0x229F2F0 Offset: 0x229F2F0 VA: 0x229F2F0
	public static bool IsStereoEnabled(Camera camera) { }

	// RVA: 0x229D158 Offset: 0x229D158 VA: 0x229D158
	public static UniversalRenderPipelineAsset get_asset() { }

	// RVA: 0x229F7F0 Offset: 0x229F7F0 VA: 0x229F7F0
	private static bool IsMultiPassStereoEnabled(Camera camera) { }

	// RVA: 0x22A134C Offset: 0x22A134C VA: 0x22A134C
	private static XRDisplaySubsystem GetXRDisplaySubsystem() { }

	// RVA: 0x22A1450 Offset: 0x22A1450 VA: 0x22A1450
	internal static bool IsRunningHololens(Camera camera) { }

	// RVA: 0x229E2F0 Offset: 0x229E2F0 VA: 0x229E2F0
	private void SortCameras(Camera[] cameras) { }

	// RVA: 0x22A05B8 Offset: 0x22A05B8 VA: 0x22A05B8
	private static RenderTextureDescriptor CreateRenderTextureDescriptor(Camera camera, float renderScale, bool isStereoEnabled, bool isHdrEnabled, int msaaSamples, bool needsAlpha) { }

	// RVA: 0x22A1458 Offset: 0x22A1458 VA: 0x22A1458
	private static void .cctor() { }
}

// Namespace: 
