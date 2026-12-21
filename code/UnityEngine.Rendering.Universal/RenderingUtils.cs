// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 343413-343487

public static class RenderingUtils // TypeDefIndex: 5808
{
	// Fields
	private static List<ShaderTagId> m_LegacyShaderPassNames; // 0x0
	private static Mesh s_FullscreenMesh; // 0x8
	private static Material s_ErrorMaterial; // 0x10
	private static Dictionary<RenderTextureFormat, bool> m_RenderTextureFormatSupport; // 0x18
	private static Dictionary<GraphicsFormat, bool> m_GraphicsFormatSupport; // 0x20

	// Properties
	public static Mesh fullscreenMesh { get; }
	internal static bool useStructuredBuffer { get; }
	private static Material errorMaterial { get; }

	// Methods

	// RVA: 0x2293E90 Offset: 0x2293E90 VA: 0x2293E90
	public static Mesh get_fullscreenMesh() { }

	// RVA: 0x2294268 Offset: 0x2294268 VA: 0x2294268
	internal static bool get_useStructuredBuffer() { }

	// RVA: 0x2294270 Offset: 0x2294270 VA: 0x2294270
	private static Material get_errorMaterial() { }

	// RVA: 0x229440C Offset: 0x229440C VA: 0x229440C
	public static void SetViewAndProjectionMatrices(CommandBuffer cmd, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, bool setInverseMatrices) { }

	[ConditionalAttribute] // RVA: 0xE01BE0 Offset: 0xE01BE0 VA: 0xE01BE0
	[ConditionalAttribute] // RVA: 0xE01BE0 Offset: 0xE01BE0 VA: 0xE01BE0
	// RVA: 0x22946D0 Offset: 0x22946D0 VA: 0x22946D0
	internal static void RenderObjectsWithError(ScriptableRenderContext context, ref CullingResults cullResults, Camera camera, FilteringSettings filterSettings, SortingCriteria sortFlags) { }

	// RVA: 0x2294968 Offset: 0x2294968 VA: 0x2294968
	internal static void ClearSystemInfoCache() { }

	// RVA: 0x2294A04 Offset: 0x2294A04 VA: 0x2294A04
	public static bool SupportsRenderTextureFormat(RenderTextureFormat format) { }

	// RVA: 0x2294AFC Offset: 0x2294AFC VA: 0x2294AFC
	public static bool SupportsGraphicsFormat(GraphicsFormat format, FormatUsage usage) { }

	// RVA: 0x2294BFC Offset: 0x2294BFC VA: 0x2294BFC
	internal static int GetLastValidColorBufferIndex(RenderTargetIdentifier[] colorBuffers) { }

	// RVA: 0x2294CC8 Offset: 0x2294CC8 VA: 0x2294CC8
	internal static uint GetValidColorBufferCount(RenderTargetIdentifier[] colorBuffers) { }

	// RVA: 0x2294DA4 Offset: 0x2294DA4 VA: 0x2294DA4
	internal static bool IsMRT(RenderTargetIdentifier[] colorBuffers) { }

	// RVA: 0x2294E14 Offset: 0x2294E14 VA: 0x2294E14
	internal static bool Contains(RenderTargetIdentifier[] source, RenderTargetIdentifier value) { }

	// RVA: 0x2294ECC Offset: 0x2294ECC VA: 0x2294ECC
	internal static int IndexOf(RenderTargetIdentifier[] source, RenderTargetIdentifier value) { }

	// RVA: 0x2294F80 Offset: 0x2294F80 VA: 0x2294F80
	internal static uint CountDistinct(RenderTargetIdentifier[] source, RenderTargetIdentifier value) { }

	// RVA: 0x22950AC Offset: 0x22950AC VA: 0x22950AC
	internal static int LastValid(RenderTargetIdentifier[] source) { }

	// RVA: 0x229517C Offset: 0x229517C VA: 0x229517C
	internal static bool Contains(ClearFlag a, ClearFlag b) { }

	// RVA: 0x2295188 Offset: 0x2295188 VA: 0x2295188
	internal static bool SequenceEqual(RenderTargetIdentifier[] left, RenderTargetIdentifier[] right) { }

	// RVA: 0x229527C Offset: 0x229527C VA: 0x229527C
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[MovedFromAttribute] // RVA: 0xDFE970 Offset: 0xDFE970 VA: 0xDFE970
