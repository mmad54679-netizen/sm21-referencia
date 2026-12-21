// namespace: UnityEngine
// kind: class
// source: dump.cs lines 266527-266615

public class Graphics // TypeDefIndex: 3858
{
	// Fields
	internal static readonly int kMaxDrawMeshInstanceCount; // 0x0

	// Properties
	[StaticAccessorAttribute] // RVA: 0xDBE284 Offset: 0xDBE284 VA: 0xDBE284
	public static GraphicsTier activeTier { get; }
	public static bool preserveFramebufferAlpha { get; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB5C30 Offset: 0xDB5C30 VA: 0xDB5C30
	// RVA: 0x2317CA8 Offset: 0x2317CA8 VA: 0x2317CA8
	private static int Internal_GetMaxDrawMeshInstanceCount() { }

	// RVA: 0x2317CDC Offset: 0x2317CDC VA: 0x2317CDC
	public static GraphicsTier get_activeTier() { }

	[StaticAccessorAttribute] // RVA: 0xDB5C68 Offset: 0xDB5C68 VA: 0xDB5C68
	[NativeMethodAttribute] // RVA: 0xDB5C68 Offset: 0xDB5C68 VA: 0xDB5C68
	// RVA: 0x2317D10 Offset: 0x2317D10 VA: 0x2317D10
	internal static bool GetPreserveFramebufferAlpha() { }

	// RVA: 0x2317D44 Offset: 0x2317D44 VA: 0x2317D44
	public static bool get_preserveFramebufferAlpha() { }

	[FreeFunctionAttribute] // RVA: 0xDB5CD0 Offset: 0xDB5CD0 VA: 0xDB5CD0
	// RVA: 0x2317DBC Offset: 0x2317DBC VA: 0x2317DBC
	private static void CopyTexture_Slice(Texture src, int srcElement, int srcMip, Texture dst, int dstElement, int dstMip) { }

	[FreeFunctionAttribute] // RVA: 0xDB5D08 Offset: 0xDB5D08 VA: 0xDB5D08
	// RVA: 0x2317E3C Offset: 0x2317E3C VA: 0x2317E3C
	private static void Internal_DrawMeshNow2(Mesh mesh, int subsetIndex, Matrix4x4 matrix) { }

	[FreeFunctionAttribute] // RVA: 0xDB5D40 Offset: 0xDB5D40 VA: 0xDB5D40
	// RVA: 0x2317F30 Offset: 0x2317F30 VA: 0x2317F30
	private static void Internal_DrawMesh(Mesh mesh, int submeshIndex, Matrix4x4 matrix, Material material, int layer, Camera camera, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	[FreeFunctionAttribute] // RVA: 0xDB5D78 Offset: 0xDB5D78 VA: 0xDB5D78
	// RVA: 0x23180F8 Offset: 0x23180F8 VA: 0x23180F8
	private static void Internal_DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	// RVA: 0x23181BC Offset: 0x23181BC VA: 0x23181BC
	public static void CopyTexture(Texture src, int srcElement, int srcMip, Texture dst, int dstElement, int dstMip) { }

	// RVA: 0x2318280 Offset: 0x2318280 VA: 0x2318280
	public static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix, int materialIndex) { }

	// RVA: 0x2318398 Offset: 0x2318398 VA: 0x2318398
	public static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix) { }

	// RVA: 0x231843C Offset: 0x231843C VA: 0x231843C
	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	// RVA: 0x23185CC Offset: 0x23185CC VA: 0x23185CC
	public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	// RVA: 0x2318A88 Offset: 0x2318A88 VA: 0x2318A88
	public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB5DB0 Offset: 0xDB5DB0 VA: 0xDB5DB0
	// RVA: 0x2318BCC Offset: 0x2318BCC VA: 0x2318BCC
	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB5DC0 Offset: 0xDB5DC0 VA: 0xDB5DC0
	// RVA: 0x2318CA8 Offset: 0x2318CA8 VA: 0x2318CA8
	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB5DD0 Offset: 0xDB5DD0 VA: 0xDB5DD0
	// RVA: 0x2318DAC Offset: 0x2318DAC VA: 0x2318DAC
	public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices, MaterialPropertyBlock properties) { }

	// RVA: 0x2318E68 Offset: 0x2318E68 VA: 0x2318E68
	private static void .cctor() { }

	// RVA: 0x2317ED8 Offset: 0x2317ED8 VA: 0x2317ED8
	private static void Internal_DrawMeshNow2_Injected(Mesh mesh, int subsetIndex, ref Matrix4x4 matrix) { }

	// RVA: 0x2318030 Offset: 0x2318030 VA: 0x2318030
	private static void Internal_DrawMesh_Injected(Mesh mesh, int submeshIndex, ref Matrix4x4 matrix, Material material, int layer, Camera camera, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDADAF8 Offset: 0xDADAF8 VA: 0xDADAF8
[NativeHeaderAttribute] // RVA: 0xDADAF8 Offset: 0xDADAF8 VA: 0xDADAF8
[NativeHeaderAttribute] // RVA: 0xDADAF8 Offset: 0xDADAF8 VA: 0xDADAF8
[StaticAccessorAttribute] // RVA: 0xDADAF8 Offset: 0xDADAF8 VA: 0xDADAF8
[NativeHeaderAttribute] // RVA: 0xDADAF8 Offset: 0xDADAF8 VA: 0xDADAF8
