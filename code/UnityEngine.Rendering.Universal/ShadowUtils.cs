// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 343902-343945

public static class ShadowUtils // TypeDefIndex: 5820
{
	// Fields
	private static readonly RenderTextureFormat m_ShadowmapFormat; // 0x0
	private static readonly bool m_ForceShadowPointSampling; // 0x4

	// Methods

	// RVA: 0x229B5EC Offset: 0x229B5EC VA: 0x229B5EC
	private static void .cctor() { }

	// RVA: 0x229B6E0 Offset: 0x229B6E0 VA: 0x229B6E0
	public static bool ExtractDirectionalLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, int cascadeIndex, int shadowmapWidth, int shadowmapHeight, int shadowResolution, float shadowNearPlane, out Vector4 cascadeSplitDistance, out ShadowSliceData shadowSliceData, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix) { }

	// RVA: 0x229BB8C Offset: 0x229BB8C VA: 0x229BB8C
	public static bool ExtractSpotLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, out Matrix4x4 shadowMatrix, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix) { }

	// RVA: 0x229BCB4 Offset: 0x229BCB4 VA: 0x229BCB4
	public static void RenderShadowSlice(CommandBuffer cmd, ref ScriptableRenderContext context, ref ShadowSliceData shadowSliceData, ref ShadowDrawingSettings settings, Matrix4x4 proj, Matrix4x4 view) { }

	// RVA: 0x229BE10 Offset: 0x229BE10 VA: 0x229BE10
	public static void RenderShadowSlice(CommandBuffer cmd, ref ScriptableRenderContext context, ref ShadowSliceData shadowSliceData, ref ShadowDrawingSettings settings) { }

	// RVA: 0x229BEF0 Offset: 0x229BEF0 VA: 0x229BEF0
	public static int GetMaxTileResolutionInAtlas(int atlasWidth, int atlasHeight, int tileCount) { }

	// RVA: 0x229BA6C Offset: 0x229BA6C VA: 0x229BA6C
	public static void ApplySliceTransform(ref ShadowSliceData shadowSliceData, int atlasWidth, int atlasHeight) { }

	// RVA: 0x229BF8C Offset: 0x229BF8C VA: 0x229BF8C
	public static Vector4 GetShadowBias(ref VisibleLight shadowLight, int shadowLightIndex, ref ShadowData shadowData, Matrix4x4 lightProjectionMatrix, float shadowResolution) { }

	// RVA: 0x229C230 Offset: 0x229C230 VA: 0x229C230
	public static void SetupShadowCasterConstantBuffer(CommandBuffer cmd, ref VisibleLight shadowLight, Vector4 shadowBias) { }

	// RVA: 0x229C3BC Offset: 0x229C3BC VA: 0x229C3BC
	public static RenderTexture GetTemporaryShadowTexture(int width, int height, int bits) { }

	// RVA: 0x229B8D4 Offset: 0x229B8D4 VA: 0x229B8D4
	private static Matrix4x4 GetShadowTransform(Matrix4x4 proj, Matrix4x4 view) { }
}

// Namespace: UnityEngine.Rendering.Universal
[MovedFromAttribute] // RVA: 0xDFEB44 Offset: 0xDFEB44 VA: 0xDFEB44
