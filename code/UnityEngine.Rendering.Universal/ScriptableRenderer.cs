// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 343499-343646

public abstract class ScriptableRenderer : IDisposable // TypeDefIndex: 5810
{
	// Fields
	internal static ScriptableRenderer current; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE0061C Offset: 0xE0061C VA: 0xE0061C
	private ScriptableRenderer.RenderingFeatures <supportedRenderingFeatures>k__BackingField; // 0x10
	private const int k_RenderPassBlockCount = 4;
	private List<ScriptableRenderPass> m_ActiveRenderPassQueue; // 0x18
	private List<ScriptableRendererFeature> m_RendererFeatures; // 0x20
	private RenderTargetIdentifier m_CameraColorTarget; // 0x28
	private RenderTargetIdentifier m_CameraDepthTarget; // 0x50
	private bool m_FirstTimeCameraColorTargetIsBound; // 0x78
	private bool m_FirstTimeCameraDepthTargetIsBound; // 0x79
	private bool m_XRRenderTargetNeedsClear; // 0x7A
	private const string k_SetCameraRenderStateTag = "Set Camera Data";
	private const string k_SetRenderTarget = "Set RenderTarget";
	private const string k_ReleaseResourcesTag = "Release Resources";
	private static RenderTargetIdentifier[] m_ActiveColorAttachments; // 0x8
	private static RenderTargetIdentifier m_ActiveDepthAttachment; // 0x10
	private static bool m_InsideStereoRenderBlock; // 0x38
	private static RenderTargetIdentifier[][] m_TrimmedColorAttachmentCopies; // 0x40

	// Properties
	public RenderTargetIdentifier cameraColorTarget { get; }
	public RenderTargetIdentifier cameraDepth { get; }
	protected List<ScriptableRendererFeature> rendererFeatures { get; }
	protected List<ScriptableRenderPass> activeRenderPassQueue { get; }
	public ScriptableRenderer.RenderingFeatures supportedRenderingFeatures { get; set; }

	// Methods

	// RVA: 0x2296644 Offset: 0x2296644 VA: 0x2296644
	public static void SetCameraMatrices(CommandBuffer cmd, ref CameraData cameraData, bool setInverseMatrices) { }

	// RVA: 0x229687C Offset: 0x229687C VA: 0x229687C
	private void SetPerCameraShaderVariables(CommandBuffer cmd, ref CameraData cameraData) { }

	// RVA: 0x2296C10 Offset: 0x2296C10 VA: 0x2296C10
	private void SetShaderTimeValues(CommandBuffer cmd, float time, float deltaTime, float smoothDeltaTime) { }

	// RVA: 0x2296EC0 Offset: 0x2296EC0 VA: 0x2296EC0
	public RenderTargetIdentifier get_cameraColorTarget() { }

	// RVA: 0x2296ED8 Offset: 0x2296ED8 VA: 0x2296ED8
	public RenderTargetIdentifier get_cameraDepth() { }

	// RVA: 0x2296EEC Offset: 0x2296EEC VA: 0x2296EEC
	protected List<ScriptableRendererFeature> get_rendererFeatures() { }

	// RVA: 0x2296EF4 Offset: 0x2296EF4 VA: 0x2296EF4
	protected List<ScriptableRenderPass> get_activeRenderPassQueue() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01C40 Offset: 0xE01C40 VA: 0xE01C40
	// RVA: 0x2296EFC Offset: 0x2296EFC VA: 0x2296EFC
	public ScriptableRenderer.RenderingFeatures get_supportedRenderingFeatures() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01C50 Offset: 0xE01C50 VA: 0xE01C50
	// RVA: 0x2296F04 Offset: 0x2296F04 VA: 0x2296F04
	public void set_supportedRenderingFeatures(ScriptableRenderer.RenderingFeatures value) { }

	// RVA: 0x2296F0C Offset: 0x2296F0C VA: 0x2296F0C
	internal static void ConfigureActiveTarget(RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment) { }

	// RVA: 0x22970C8 Offset: 0x22970C8 VA: 0x22970C8
	public void .ctor(ScriptableRendererData data) { }

	// RVA: 0x229752C Offset: 0x229752C VA: 0x229752C Slot: 4
	public void Dispose() { }

	// RVA: 0x22975A8 Offset: 0x22975A8 VA: 0x22975A8 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x22975AC Offset: 0x22975AC VA: 0x22975AC
	public void ConfigureCameraTarget(RenderTargetIdentifier colorTarget, RenderTargetIdentifier depthTarget) { }

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void Setup(ScriptableRenderContext context, ref RenderingData renderingData);

	// RVA: 0x22975D4 Offset: 0x22975D4 VA: 0x22975D4 Slot: 7
	public virtual void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x22975D8 Offset: 0x22975D8 VA: 0x22975D8 Slot: 8
	public virtual void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData) { }

	// RVA: 0x22975DC Offset: 0x22975DC VA: 0x22975DC Slot: 9
	public virtual void FinishRendering(CommandBuffer cmd) { }

	// RVA: 0x22975E0 Offset: 0x22975E0 VA: 0x22975E0
	public void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x2298160 Offset: 0x2298160 VA: 0x2298160
	public void EnqueuePass(ScriptableRenderPass pass) { }

	[ObsoleteAttribute] // RVA: 0xE01C60 Offset: 0xE01C60 VA: 0xE01C60
	// RVA: 0x22981C8 Offset: 0x22981C8 VA: 0x22981C8
	protected static ClearFlag GetCameraClearFlag(CameraClearFlags cameraClearFlags) { }

	// RVA: 0x229827C Offset: 0x229827C VA: 0x229827C
	protected static ClearFlag GetCameraClearFlag(ref CameraData cameraData) { }

	// RVA: 0x2297A08 Offset: 0x2297A08 VA: 0x2297A08
	private void ClearRenderingState(CommandBuffer cmd) { }

	// RVA: 0x22972E4 Offset: 0x22972E4 VA: 0x22972E4
	internal void Clear(CameraRenderType cameraType) { }

	// RVA: 0x2297D78 Offset: 0x2297D78 VA: 0x2297D78
	private void ExecuteBlock(int blockIndex, NativeArray<int> blockRanges, ScriptableRenderContext context, ref RenderingData renderingData, int eyeIndex = 0, bool submit = False) { }

	// RVA: 0x2298368 Offset: 0x2298368 VA: 0x2298368
	private void ExecuteRenderPass(ScriptableRenderContext context, ScriptableRenderPass renderPass, ref RenderingData renderingData, int eyeIndex) { }

	// RVA: 0x2297E64 Offset: 0x2297E64 VA: 0x2297E64
	private void BeginXRRendering(ScriptableRenderContext context, Camera camera, int eyeIndex) { }

	// RVA: 0x2297F08 Offset: 0x2297F08 VA: 0x2297F08
	private void EndXRRendering(ScriptableRenderContext context, in RenderingData renderingData, int eyeIndex) { }

	// RVA: 0x2295F28 Offset: 0x2295F28 VA: 0x2295F28
	internal static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor) { }

	// RVA: 0x22996EC Offset: 0x22996EC VA: 0x22996EC
	private static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, ClearFlag clearFlags, Color clearColor, TextureDimension dimension) { }

	// RVA: 0x2299448 Offset: 0x2299448 VA: 0x2299448
	private static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthAttachment, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlags, Color clearColor, TextureDimension dimension) { }

	// RVA: 0x2299314 Offset: 0x2299314 VA: 0x2299314
	private static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorAttachments, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor) { }

	[ConditionalAttribute] // RVA: 0xE01C98 Offset: 0xE01C98 VA: 0xE01C98
	// RVA: 0x2299868 Offset: 0x2299868 VA: 0x2299868
	private void DrawGizmos(ScriptableRenderContext context, Camera camera, GizmoSubset gizmoSubset) { }

	// RVA: 0x2297C58 Offset: 0x2297C58 VA: 0x2297C58
	private void FillBlockRanges(NativeArray<RenderPassEvent> blockEventLimits, NativeArray<int> blockRanges) { }

	// RVA: 0x2297FCC Offset: 0x2297FCC VA: 0x2297FCC
	private void InternalFinishRendering(ScriptableRenderContext context, bool resolveFinalTarget) { }

	// RVA: 0x2297B2C Offset: 0x2297B2C VA: 0x2297B2C
	internal static void SortStable(List<ScriptableRenderPass> list) { }

	// RVA: 0x229986C Offset: 0x229986C VA: 0x229986C
	private static void .cctor() { }
}

// Namespace: 
