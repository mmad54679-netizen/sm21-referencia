// namespace: UnityEngine
// kind: class
// source: dump.cs lines 265874-265899

public sealed class GeometryUtility // TypeDefIndex: 3844
{
	// Methods

	// RVA: 0x2316EF4 Offset: 0x2316EF4 VA: 0x2316EF4
	public static void CalculateFrustumPlanes(Camera camera, Plane[] planes) { }

	// RVA: 0x2317050 Offset: 0x2317050 VA: 0x2317050
	public static void CalculateFrustumPlanes(Matrix4x4 worldToProjectionMatrix, Plane[] planes) { }

	// RVA: 0x23171B4 Offset: 0x23171B4 VA: 0x23171B4
	public static bool TestPlanesAABB(Plane[] planes, Bounds bounds) { }

	[NativeNameAttribute] // RVA: 0xDB58E0 Offset: 0xDB58E0 VA: 0xDB58E0
	// RVA: 0x2317164 Offset: 0x2317164 VA: 0x2317164
	private static void Internal_ExtractPlanes([Out] Plane[] planes, Matrix4x4 worldToProjectionMatrix) { }

	// RVA: 0x2317204 Offset: 0x2317204 VA: 0x2317204
	private static bool TestPlanesAABB_Injected(Plane[] planes, ref Bounds bounds) { }

	// RVA: 0x2317254 Offset: 0x2317254 VA: 0x2317254
	private static void Internal_ExtractPlanes_Injected([Out] Plane[] planes, ref Matrix4x4 worldToProjectionMatrix) { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDAD79C Offset: 0xDAD79C VA: 0xDAD79C
