// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 279122-279169

public sealed class GraphicsSettings : Object // TypeDefIndex: 4256
{
	// Properties
	public static bool lightsUseLinearIntensity { get; set; }
	public static bool useScriptableRenderPipelineBatching { set; }
	[NativeNameAttribute] // RVA: 0xDBE700 Offset: 0xDBE700 VA: 0xDBE700
	private static ScriptableObject INTERNAL_currentRenderPipeline { get; }
	public static RenderPipelineAsset currentRenderPipeline { get; }
	public static RenderPipelineAsset renderPipelineAsset { set; }
	[NativeNameAttribute] // RVA: 0xDBE738 Offset: 0xDBE738 VA: 0xDBE738
	private static ScriptableObject INTERNAL_defaultRenderPipeline { set; }
	public static RenderPipelineAsset defaultRenderPipeline { set; }

	// Methods

	// RVA: 0x22FA45C Offset: 0x22FA45C VA: 0x22FA45C
	public static bool get_lightsUseLinearIntensity() { }

	// RVA: 0x22FA490 Offset: 0x22FA490 VA: 0x22FA490
	public static void set_lightsUseLinearIntensity(bool value) { }

	// RVA: 0x22FA4D0 Offset: 0x22FA4D0 VA: 0x22FA4D0
	public static void set_useScriptableRenderPipelineBatching(bool value) { }

	// RVA: 0x22FA510 Offset: 0x22FA510 VA: 0x22FA510
	internal static bool AllowEnlightenSupportForUpgradedProject() { }

	// RVA: 0x22FA544 Offset: 0x22FA544 VA: 0x22FA544
	public static bool HasShaderDefine(GraphicsTier tier, BuiltinShaderDefine defineHash) { }

	// RVA: 0x22FA594 Offset: 0x22FA594 VA: 0x22FA594
	private static ScriptableObject get_INTERNAL_currentRenderPipeline() { }

	// RVA: 0x22FA5C8 Offset: 0x22FA5C8 VA: 0x22FA5C8
	public static RenderPipelineAsset get_currentRenderPipeline() { }

	// RVA: 0x22FA668 Offset: 0x22FA668 VA: 0x22FA668
	public static void set_renderPipelineAsset(RenderPipelineAsset value) { }

	// RVA: 0x22FA6E8 Offset: 0x22FA6E8 VA: 0x22FA6E8
	private static void set_INTERNAL_defaultRenderPipeline(ScriptableObject value) { }

	// RVA: 0x22FA6A8 Offset: 0x22FA6A8 VA: 0x22FA6A8
	public static void set_defaultRenderPipeline(RenderPipelineAsset value) { }
}

// Namespace: UnityEngine.Rendering
[RequiredByNativeCodeAttribute] // RVA: 0xDB114C Offset: 0xDB114C VA: 0xDB114C
