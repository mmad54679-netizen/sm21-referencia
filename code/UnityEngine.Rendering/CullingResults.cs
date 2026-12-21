// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 279802-279895

public struct CullingResults : IEquatable<CullingResults> // TypeDefIndex: 4270
{
	// Fields
	internal IntPtr ptr; // 0x0
	private CullingAllocationInfo* m_AllocationInfo; // 0x8

	// Properties
	public NativeArray<VisibleLight> visibleLights { get; }
	public int lightAndReflectionProbeIndexCount { get; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDBB230 Offset: 0xDBB230 VA: 0xDBB230
	// RVA: 0x22F8EA8 Offset: 0x22F8EA8 VA: 0x22F8EA8
	private static int GetLightIndexCount(IntPtr cullingResultsPtr) { }

	[FreeFunctionAttribute] // RVA: 0xDBB268 Offset: 0xDBB268 VA: 0xDBB268
	// RVA: 0x22F8EE8 Offset: 0x22F8EE8 VA: 0x22F8EE8
	private static int GetReflectionProbeIndexCount(IntPtr cullingResultsPtr) { }

	[FreeFunctionAttribute] // RVA: 0xDBB2A0 Offset: 0xDBB2A0 VA: 0xDBB2A0
	// RVA: 0x22F8F28 Offset: 0x22F8F28 VA: 0x22F8F28
	private static void FillLightAndReflectionProbeIndices(IntPtr cullingResultsPtr, ComputeBuffer computeBuffer) { }

	[FreeFunctionAttribute] // RVA: 0xDBB2D8 Offset: 0xDBB2D8 VA: 0xDBB2D8
	// RVA: 0x22F8F78 Offset: 0x22F8F78 VA: 0x22F8F78
	private static int GetLightIndexMapSize(IntPtr cullingResultsPtr) { }

	[FreeFunctionAttribute] // RVA: 0xDBB310 Offset: 0xDBB310 VA: 0xDBB310
	// RVA: 0x22F8FB8 Offset: 0x22F8FB8 VA: 0x22F8FB8
	private static void FillLightIndexMap(IntPtr cullingResultsPtr, IntPtr indexMapPtr, int indexMapSize) { }

	[FreeFunctionAttribute] // RVA: 0xDBB348 Offset: 0xDBB348 VA: 0xDBB348
	// RVA: 0x22F9010 Offset: 0x22F9010 VA: 0x22F9010
	private static void SetLightIndexMap(IntPtr cullingResultsPtr, IntPtr indexMapPtr, int indexMapSize) { }

	[FreeFunctionAttribute] // RVA: 0xDBB380 Offset: 0xDBB380 VA: 0xDBB380
	// RVA: 0x22F9068 Offset: 0x22F9068 VA: 0x22F9068
	private static bool GetShadowCasterBounds(IntPtr cullingResultsPtr, int lightIndex, out Bounds bounds) { }

	[FreeFunctionAttribute] // RVA: 0xDBB3B8 Offset: 0xDBB3B8 VA: 0xDBB3B8
	// RVA: 0x22F90C0 Offset: 0x22F90C0 VA: 0x22F90C0
	private static bool ComputeSpotShadowMatricesAndCullingPrimitives(IntPtr cullingResultsPtr, int activeLightIndex, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	[FreeFunctionAttribute] // RVA: 0xDBB3F0 Offset: 0xDBB3F0 VA: 0xDBB3F0
	// RVA: 0x22F9130 Offset: 0x22F9130 VA: 0x22F9130
	private static bool ComputeDirectionalShadowMatricesAndCullingPrimitives(IntPtr cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	// RVA: 0xF54160 Offset: 0xF54160 VA: 0xF54160
	public NativeArray<VisibleLight> get_visibleLights() { }

	// RVA: -1 Offset: -1
	private NativeArray<T> GetNativeArray<T>(void* dataPointer, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF498EC Offset: 0xF498EC VA: 0xF498EC
	|-CullingResults.GetNativeArray<VisibleLight>
	*/

	// RVA: 0xF54168 Offset: 0xF54168 VA: 0xF54168
	public int get_lightAndReflectionProbeIndexCount() { }

	// RVA: 0xF54170 Offset: 0xF54170 VA: 0xF54170
	public void FillLightAndReflectionProbeIndices(ComputeBuffer computeBuffer) { }

	// RVA: 0xF541C0 Offset: 0xF541C0 VA: 0xF541C0
	public NativeArray<int> GetLightIndexMap(Allocator allocator) { }

	// RVA: 0xF541C8 Offset: 0xF541C8 VA: 0xF541C8
	public void SetLightIndexMap(NativeArray<int> lightIndexMap) { }

	// RVA: 0xF541D0 Offset: 0xF541D0 VA: 0xF541D0
	public bool GetShadowCasterBounds(int lightIndex, out Bounds outBounds) { }

	// RVA: 0xF54228 Offset: 0xF54228 VA: 0xF54228
	public bool ComputeSpotShadowMatricesAndCullingPrimitives(int activeLightIndex, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	// RVA: 0xF54298 Offset: 0xF54298 VA: 0xF54298
	public bool ComputeDirectionalShadowMatricesAndCullingPrimitives(int activeLightIndex, int splitIndex, int splitCount, Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	// RVA: 0xF542A0 Offset: 0xF542A0 VA: 0xF542A0 Slot: 4
	public bool Equals(CullingResults other) { }

	// RVA: 0xF542A8 Offset: 0xF542A8 VA: 0xF542A8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF542B0 Offset: 0xF542B0 VA: 0xF542B0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x22F91F4 Offset: 0x22F91F4 VA: 0x22F91F4
	private static bool ComputeDirectionalShadowMatricesAndCullingPrimitives_Injected(IntPtr cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, ref Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }
}

// Namespace: UnityEngine.Rendering
