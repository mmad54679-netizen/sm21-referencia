// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 346006-346127

internal static class RendererLighting // TypeDefIndex: 5878
{
	// Fields
	private static readonly ShaderTagId k_NormalsRenderingPassName; // 0x0
	private static readonly Color k_NormalClearColor; // 0x4
	private static readonly string k_SpriteLightKeyword; // 0x18
	private static readonly string k_UsePointLightCookiesKeyword; // 0x20
	private static readonly string k_LightQualityFastKeyword; // 0x28
	private static readonly string k_UseNormalMap; // 0x30
	private static readonly string k_UseAdditiveBlendingKeyword; // 0x38
	private const int k_NumberOfLightMaterials = 256;
	private static readonly string[] k_UseBlendStyleKeywords; // 0x40
	private static readonly string[] k_BlendFactorsPropNames; // 0x48
	private static readonly string[] k_MaskFilterPropNames; // 0x50
	private static readonly string[] k_InvertedFilterPropNames; // 0x58
	private static Renderer2DData s_Renderer2DData; // 0x60
	private static RenderingData s_RenderingData; // 0x68
	private static Light2DBlendStyle[] s_BlendStyles; // 0x240
	private static RenderTargetHandle[] s_LightRenderTargets; // 0x248
	private static bool[] s_LightRenderTargetsDirty; // 0x250
	private static RenderTargetHandle s_ShadowsRenderTarget; // 0x258
	private static RenderTargetHandle s_NormalsTarget; // 0x25C
	private static Texture s_LightLookupTexture; // 0x260
	private static Texture s_FalloffLookupTexture; // 0x268
	private static Material[] s_LightMaterials; // 0x270
	private static Material[] s_ShadowMaterials; // 0x278
	private static Material[] s_RemoveSelfShadowMaterials; // 0x280
	private static GraphicsFormat s_RenderTextureFormatToUse; // 0x288
	private static bool s_HasSetupRenderTextureFormatToUse; // 0x28C

	// Methods

	// RVA: 0x1C2DBDC Offset: 0x1C2DBDC VA: 0x1C2DBDC
	public static void Setup(RenderingData renderingData, Renderer2DData renderer2DData) { }

	// RVA: 0x1C2DFF8 Offset: 0x1C2DFF8 VA: 0x1C2DFF8
	public static void CreateNormalMapRenderTexture(CommandBuffer cmd) { }

	// RVA: 0x1C2E4B8 Offset: 0x1C2E4B8 VA: 0x1C2E4B8
	public static void CreateBlendStyleRenderTexture(CommandBuffer cmd, int blendStyleIndex) { }

	// RVA: 0x1C2E7B4 Offset: 0x1C2E7B4 VA: 0x1C2E7B4
	public static void EnableBlendStyle(CommandBuffer cmd, int blendStyleIndex, bool enabled) { }

	// RVA: 0x1C30D3C Offset: 0x1C30D3C VA: 0x1C30D3C
	public static void CreateShadowRenderTexture(CommandBuffer cmd, int blendStyleIndex) { }

	// RVA: 0x1C30F14 Offset: 0x1C30F14 VA: 0x1C30F14
	public static void ReleaseShadowRenderTexture(CommandBuffer cmd) { }

	// RVA: 0x1C2F040 Offset: 0x1C2F040 VA: 0x1C2F040
	public static void ReleaseRenderTextures(CommandBuffer cmd) { }

	// RVA: 0x1C30F90 Offset: 0x1C30F90 VA: 0x1C30F90
	private static void RenderShadows(CommandBuffer cmdBuffer, int layerToRender, Light2D light, float shadowIntensity, RenderTargetIdentifier renderTexture, RenderTargetIdentifier depthTexture) { }

	// RVA: 0x1C31A00 Offset: 0x1C31A00 VA: 0x1C31A00
	private static bool RenderLightSet(Camera camera, int blendStyleIndex, CommandBuffer cmdBuffer, int layerToRender, RenderTargetIdentifier renderTexture, List<Light2D> lights) { }

	// RVA: 0x1C32648 Offset: 0x1C32648 VA: 0x1C32648
	private static void RenderLightVolumeSet(Camera camera, int blendStyleIndex, CommandBuffer cmdBuffer, int layerToRender, RenderTargetIdentifier renderTexture, RenderTargetIdentifier depthTexture, List<Light2D> lights) { }

	// RVA: 0x1C2E218 Offset: 0x1C2E218 VA: 0x1C2E218
	public static void SetShapeLightShaderGlobals(CommandBuffer cmdBuffer) { }

	// RVA: 0x1C32D04 Offset: 0x1C32D04 VA: 0x1C32D04
	private static Texture GetLightLookupTexture() { }

	// RVA: 0x1C32C08 Offset: 0x1C32C08 VA: 0x1C32C08
	private static Texture GetFalloffLookupTexture() { }

	// RVA: 0x1C32E00 Offset: 0x1C32E00 VA: 0x1C32E00
	public static float GetNormalizedInnerRadius(Light2D light) { }

	// RVA: 0x1C32E1C Offset: 0x1C32E1C VA: 0x1C32E1C
	public static float GetNormalizedAngle(float angle) { }

	// RVA: 0x1C32E2C Offset: 0x1C32E2C VA: 0x1C32E2C
	public static void GetScaledLightInvMatrix(Light2D light, out Matrix4x4 retMatrix, bool includeRotation) { }

	// RVA: 0x1C32284 Offset: 0x1C32284 VA: 0x1C32284
	public static void SetPointLightShaderGlobals(CommandBuffer cmdBuffer, Light2D light) { }

	// RVA: 0x1C2ED0C Offset: 0x1C2ED0C VA: 0x1C2ED0C
	public static void ClearDirtyLighting(CommandBuffer cmdBuffer, uint blendStylesUsed) { }

	// RVA: 0x1C2E878 Offset: 0x1C2E878 VA: 0x1C2E878
	public static void RenderNormals(ScriptableRenderContext renderContext, CullingResults cullResults, DrawingSettings drawSettings, FilteringSettings filterSettings, RenderTargetIdentifier depthTarget) { }

	// RVA: 0x1C2EA24 Offset: 0x1C2EA24 VA: 0x1C2EA24
	public static void RenderLights(Camera camera, CommandBuffer cmdBuffer, int layerToRender, uint blendStylesUsed) { }

	// RVA: 0x1C2EEBC Offset: 0x1C2EEBC VA: 0x1C2EEBC
	public static void RenderLightVolumes(Camera camera, CommandBuffer cmdBuffer, int layerToRender, RenderTargetIdentifier renderTarget, RenderTargetIdentifier depthTarget, uint blendStylesUsed) { }

	// RVA: 0x1C32FFC Offset: 0x1C32FFC VA: 0x1C32FFC
	private static void SetBlendModes(Material material, BlendMode src, BlendMode dst) { }

	// RVA: 0x1C33088 Offset: 0x1C33088 VA: 0x1C33088
	private static uint GetLightMaterialIndex(Light2D light, bool isVolume) { }

	// RVA: 0x1C331F8 Offset: 0x1C331F8 VA: 0x1C331F8
	private static Material CreateLightMaterial(Light2D light, bool isVolume) { }

	// RVA: 0x1C320E8 Offset: 0x1C320E8 VA: 0x1C320E8
	private static Material GetLightMaterial(Light2D light, bool isVolume) { }

	// RVA: 0x1C315D0 Offset: 0x1C315D0 VA: 0x1C315D0
	private static Material GetShadowMaterial(int index) { }

	// RVA: 0x1C317E8 Offset: 0x1C317E8 VA: 0x1C317E8
	private static Material GetRemoveSelfShadowMaterial(int index) { }

	// RVA: 0x1C33568 Offset: 0x1C33568 VA: 0x1C33568
	private static void .cctor() { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal
[DisallowMultipleComponent] // RVA: 0xDFEFAC Offset: 0xDFEFAC VA: 0xDFEFAC
[AddComponentMenu] // RVA: 0xDFEFAC Offset: 0xDFEFAC VA: 0xDFEFAC
[RequireComponent] // RVA: 0xDFEFAC Offset: 0xDFEFAC VA: 0xDFEFAC
[MovedFromAttribute] // RVA: 0xDFEFAC Offset: 0xDFEFAC VA: 0xDFEFAC
