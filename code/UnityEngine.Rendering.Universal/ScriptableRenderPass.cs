// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 343180-343309

public abstract class ScriptableRenderPass // TypeDefIndex: 5803
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE005CC Offset: 0xE005CC VA: 0xE005CC
	private RenderPassEvent <renderPassEvent>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE005DC Offset: 0xE005DC VA: 0xE005DC
	private int <eyeIndex>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xE005EC Offset: 0xE005EC VA: 0xE005EC
	private bool <overrideCameraTarget>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE005FC Offset: 0xE005FC VA: 0xE005FC
	private bool <isBlitRenderPass>k__BackingField; // 0x19
	private RenderTargetIdentifier[] m_ColorAttachments; // 0x20
	private RenderTargetIdentifier m_DepthAttachment; // 0x28
	private ClearFlag m_ClearFlag; // 0x50
	private Color m_ClearColor; // 0x54

	// Properties
	public RenderPassEvent renderPassEvent { get; set; }
	public RenderTargetIdentifier[] colorAttachments { get; }
	public RenderTargetIdentifier colorAttachment { get; }
	public RenderTargetIdentifier depthAttachment { get; }
	public ClearFlag clearFlag { get; }
	public Color clearColor { get; }
	internal int eyeIndex { get; set; }
	internal bool overrideCameraTarget { get; set; }
	internal bool isBlitRenderPass { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE01A98 Offset: 0xE01A98 VA: 0xE01A98
	// RVA: 0x229590C Offset: 0x229590C VA: 0x229590C
	public RenderPassEvent get_renderPassEvent() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01AA8 Offset: 0xE01AA8 VA: 0xE01AA8
	// RVA: 0x2295914 Offset: 0x2295914 VA: 0x2295914
	public void set_renderPassEvent(RenderPassEvent value) { }

	// RVA: 0x229591C Offset: 0x229591C VA: 0x229591C
	public RenderTargetIdentifier[] get_colorAttachments() { }

	// RVA: 0x2295924 Offset: 0x2295924 VA: 0x2295924
	public RenderTargetIdentifier get_colorAttachment() { }

	// RVA: 0x2295964 Offset: 0x2295964 VA: 0x2295964
	public RenderTargetIdentifier get_depthAttachment() { }

	// RVA: 0x229597C Offset: 0x229597C VA: 0x229597C
	public ClearFlag get_clearFlag() { }

	// RVA: 0x2295984 Offset: 0x2295984 VA: 0x2295984
	public Color get_clearColor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01AB8 Offset: 0xE01AB8 VA: 0xE01AB8
	// RVA: 0x2295990 Offset: 0x2295990 VA: 0x2295990
	internal int get_eyeIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01AC8 Offset: 0xE01AC8 VA: 0xE01AC8
	// RVA: 0x2295998 Offset: 0x2295998 VA: 0x2295998
	internal void set_eyeIndex(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01AD8 Offset: 0xE01AD8 VA: 0xE01AD8
	// RVA: 0x22959A0 Offset: 0x22959A0 VA: 0x22959A0
	internal bool get_overrideCameraTarget() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01AE8 Offset: 0xE01AE8 VA: 0xE01AE8
	// RVA: 0x22959A8 Offset: 0x22959A8 VA: 0x22959A8
	internal void set_overrideCameraTarget(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01AF8 Offset: 0xE01AF8 VA: 0xE01AF8
	// RVA: 0x22959B4 Offset: 0x22959B4 VA: 0x22959B4
	internal bool get_isBlitRenderPass() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01B08 Offset: 0xE01B08 VA: 0xE01B08
	// RVA: 0x22959BC Offset: 0x22959BC VA: 0x22959BC
	internal void set_isBlitRenderPass(bool value) { }

	// RVA: 0x2292AB8 Offset: 0x2292AB8 VA: 0x2292AB8
	public void .ctor() { }

	// RVA: 0x22959C8 Offset: 0x22959C8 VA: 0x22959C8
	public void ConfigureTarget(RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment) { }

	// RVA: 0x2295AFC Offset: 0x2295AFC VA: 0x2295AFC
	public void ConfigureTarget(RenderTargetIdentifier[] colorAttachments, RenderTargetIdentifier depthAttachment) { }

	// RVA: 0x2295A0C Offset: 0x2295A0C VA: 0x2295A0C
	public void ConfigureTarget(RenderTargetIdentifier colorAttachment) { }

	// RVA: 0x2295D2C Offset: 0x2295D2C VA: 0x2295D2C
	public void ConfigureTarget(RenderTargetIdentifier[] colorAttachments) { }

	// RVA: 0x2295D88 Offset: 0x2295D88 VA: 0x2295D88
	public void ConfigureClear(ClearFlag clearFlag, Color clearColor) { }

	// RVA: 0x2295D98 Offset: 0x2295D98 VA: 0x2295D98 Slot: 4
	public virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor) { }

	// RVA: 0x2295D9C Offset: 0x2295D9C VA: 0x2295D9C Slot: 5
	public virtual void FrameCleanup(CommandBuffer cmd) { }

	// RVA: 0x2295DA0 Offset: 0x2295DA0 VA: 0x2295DA0 Slot: 6
	internal virtual void OnFinishCameraStackRendering(CommandBuffer cmd) { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void Execute(ScriptableRenderContext context, ref RenderingData renderingData);

	// RVA: 0x2295DA4 Offset: 0x2295DA4 VA: 0x2295DA4
	public void Blit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int passIndex = 0) { }

	[ObsoleteAttribute] // RVA: 0xE01B18 Offset: 0xE01B18 VA: 0xE01B18
	// RVA: 0x22961FC Offset: 0x22961FC VA: 0x22961FC
	public void RenderPostProcessing(CommandBuffer cmd, ref CameraData cameraData, RenderTextureDescriptor sourceDescriptor, RenderTargetIdentifier source, RenderTargetIdentifier destination, bool opaqueOnly, bool flip) { }

	// RVA: 0x2296200 Offset: 0x2296200 VA: 0x2296200
	public DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria) { }

	// RVA: 0x2296310 Offset: 0x2296310 VA: 0x2296310
	public DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, ref RenderingData renderingData, SortingCriteria sortingCriteria) { }

	// RVA: 0x2296470 Offset: 0x2296470 VA: 0x2296470
	public static bool op_LessThan(ScriptableRenderPass lhs, ScriptableRenderPass rhs) { }

	// RVA: 0x229649C Offset: 0x229649C VA: 0x229649C
	public static bool op_GreaterThan(ScriptableRenderPass lhs, ScriptableRenderPass rhs) { }

	// RVA: 0x22964C8 Offset: 0x22964C8 VA: 0x22964C8
	internal void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, ClearFlag clearFlags, Color clearColor, TextureDimension dimension) { }
}

// Namespace: UnityEngine.Rendering.Universal
