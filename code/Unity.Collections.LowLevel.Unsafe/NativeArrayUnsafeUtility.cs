// namespace: Unity.Collections.LowLevel.Unsafe
// kind: class
// source: dump.cs lines 263513-263699

public static class NativeArrayUnsafeUtility // TypeDefIndex: 3808
{
	// Methods

	// RVA: -1 Offset: -1
	public static NativeArray<T> ConvertExistingDataToNativeArray<T>(void* dataPointer, int length, Allocator allocator) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5CB60 Offset: 0x1F5CB60 VA: 0x1F5CB60
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Aabb>
	|
	|-RVA: 0x1F5CB6C Offset: 0x1F5CB6C VA: 0x1F5CB6C
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<AffineTransform>
	|
	|-RVA: 0x1F5CB78 Offset: 0x1F5CB78 VA: 0x1F5CB78
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<BIHNode>
	|
	|-RVA: 0x1F5CB84 Offset: 0x1F5CB84 VA: 0x1F5CB84
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<CellSpan>
	|
	|-RVA: 0x1F5CB90 Offset: 0x1F5CB90 VA: 0x1F5CB90
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<ColliderRigidbody>
	|
	|-RVA: 0x1F5CB9C Offset: 0x1F5CB9C VA: 0x1F5CB9C
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<ColliderShape>
	|
	|-RVA: 0x1F5CBA8 Offset: 0x1F5CBA8 VA: 0x1F5CBA8
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<CollisionMaterial>
	|
	|-RVA: 0x1F5CBB4 Offset: 0x1F5CBB4 VA: 0x1F5CBB4
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<DFNode>
	|
	|-RVA: 0x1F5CBC0 Offset: 0x1F5CBC0 VA: 0x1F5CBC0
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<DistanceFieldHeader>
	|
	|-RVA: 0x1F5CBCC Offset: 0x1F5CBCC VA: 0x1F5CBCC
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Edge>
	|
	|-RVA: 0x1F5CBD8 Offset: 0x1F5CBD8 VA: 0x1F5CBD8
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<EdgeMeshHeader>
	|
	|-RVA: 0x1F5CBE4 Offset: 0x1F5CBE4 VA: 0x1F5CBE4
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<HeightFieldHeader>
	|
	|-RVA: 0x1F5CBF0 Offset: 0x1F5CBF0 VA: 0x1F5CBF0
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Triangle>
	|
	|-RVA: 0x1F5CBFC Offset: 0x1F5CBFC VA: 0x1F5CBFC
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<TriangleMeshHeader>
	|
	|-RVA: 0x1F5CC08 Offset: 0x1F5CC08 VA: 0x1F5CC08
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<VInt4>
	|
	|-RVA: 0x1F5CC14 Offset: 0x1F5CC14 VA: 0x1F5CC14
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Oni.Contact>
	|
	|-RVA: 0x1F5CC20 Offset: 0x1F5CC20 VA: 0x1F5CC20
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<byte>
	|
	|-RVA: 0x1F5CC2C Offset: 0x1F5CC2C VA: 0x1F5CC2C
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>
	|
	|-RVA: 0x1F5CC38 Offset: 0x1F5CC38 VA: 0x1F5CC38
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<IntPtr>
	|
	|-RVA: 0x1F5CC44 Offset: 0x1F5CC44 VA: 0x1F5CC44
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<float>
	|
	|-RVA: 0x1F5CC50 Offset: 0x1F5CC50 VA: 0x1F5CC50
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<LightDataGI>
	|
	|-RVA: 0x1F5CC5C Offset: 0x1F5CC5C VA: 0x1F5CC5C
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Plane>
	|
	|-RVA: 0x1F5CC68 Offset: 0x1F5CC68 VA: 0x1F5CC68
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Quaternion>
	|
	|-RVA: 0x1F5CC74 Offset: 0x1F5CC74 VA: 0x1F5CC74
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<BatchVisibility>
	|
	|-RVA: 0x1F5CC80 Offset: 0x1F5CC80 VA: 0x1F5CC80
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<VisibleLight>
	|
	|-RVA: 0x1F5CC8C Offset: 0x1F5CC8C VA: 0x1F5CC8C
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Vector2>
	|
	|-RVA: 0x1F5CC98 Offset: 0x1F5CC98 VA: 0x1F5CC98
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Vector3>
	|
	|-RVA: 0x1F5CCA4 Offset: 0x1F5CCA4 VA: 0x1F5CCA4
	|-NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Vector4>
	*/

	[ExtensionAttribute] // RVA: 0xDB4934 Offset: 0xDB4934 VA: 0xDB4934
	// RVA: -1 Offset: -1
	public static void* GetUnsafePtr<T>(NativeArray<T> nativeArray) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193DAA8 Offset: 0x193DAA8 VA: 0x193DAA8
	|-NativeArrayUnsafeUtility.GetUnsafePtr<int>
	*/

	[ExtensionAttribute] // RVA: 0xDB4944 Offset: 0xDB4944 VA: 0xDB4944
	// RVA: -1 Offset: -1
	public static void* GetUnsafeReadOnlyPtr<T>(NativeArray<T> nativeArray) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193DAAC Offset: 0x193DAAC VA: 0x193DAAC
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<Aabb>
	|
	|-RVA: 0x193DAB0 Offset: 0x193DAB0 VA: 0x193DAB0
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<AffineTransform>
	|
	|-RVA: 0x193DAB4 Offset: 0x193DAB4 VA: 0x193DAB4
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<BIHNode>
	|
	|-RVA: 0x193DAB8 Offset: 0x193DAB8 VA: 0x193DAB8
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<CellSpan>
	|
	|-RVA: 0x193DABC Offset: 0x193DABC VA: 0x193DABC
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<ColliderRigidbody>
	|
	|-RVA: 0x193DAC0 Offset: 0x193DAC0 VA: 0x193DAC0
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<ColliderShape>
	|
	|-RVA: 0x193DAC4 Offset: 0x193DAC4 VA: 0x193DAC4
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<CollisionMaterial>
	|
	|-RVA: 0x193DAC8 Offset: 0x193DAC8 VA: 0x193DAC8
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<DFNode>
	|
	|-RVA: 0x193DACC Offset: 0x193DACC VA: 0x193DACC
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<DistanceFieldHeader>
	|
	|-RVA: 0x193DAD0 Offset: 0x193DAD0 VA: 0x193DAD0
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<Edge>
	|
	|-RVA: 0x193DAD4 Offset: 0x193DAD4 VA: 0x193DAD4
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<EdgeMeshHeader>
	|
	|-RVA: 0x193DAD8 Offset: 0x193DAD8 VA: 0x193DAD8
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<HeightFieldHeader>
	|
	|-RVA: 0x193DADC Offset: 0x193DADC VA: 0x193DADC
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<Triangle>
	|
	|-RVA: 0x193DAE0 Offset: 0x193DAE0 VA: 0x193DAE0
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<TriangleMeshHeader>
	|
	|-RVA: 0x193DAE4 Offset: 0x193DAE4 VA: 0x193DAE4
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<VInt4>
	|
	|-RVA: 0x193DAE8 Offset: 0x193DAE8 VA: 0x193DAE8
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<Oni.Contact>
	|
	|-RVA: 0x193DAEC Offset: 0x193DAEC VA: 0x193DAEC
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<int>
	|
	|-RVA: 0x193DAF0 Offset: 0x193DAF0 VA: 0x193DAF0
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<IntPtr>
	|
	|-RVA: 0x193DAF4 Offset: 0x193DAF4 VA: 0x193DAF4
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<float>
	|
	|-RVA: 0x193DAF8 Offset: 0x193DAF8 VA: 0x193DAF8
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<Quaternion>
	|
	|-RVA: 0x193DAFC Offset: 0x193DAFC VA: 0x193DAFC
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<ShaderInput.LightData>
	|
	|-RVA: 0x193DB00 Offset: 0x193DB00 VA: 0x193DB00
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<ShaderInput.ShadowData>
	|
	|-RVA: 0x193DB04 Offset: 0x193DB04 VA: 0x193DB04
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<Vector2>
	|
	|-RVA: 0x193DB08 Offset: 0x193DB08 VA: 0x193DB08
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<Vector3>
	|
	|-RVA: 0x193DB0C Offset: 0x193DB0C VA: 0x193DB0C
	|-NativeArrayUnsafeUtility.GetUnsafeReadOnlyPtr<Vector4>
	*/
}

// Namespace: Unity.Collections.LowLevel.Unsafe
[StaticAccessorAttribute] // RVA: 0xDACF40 Offset: 0xDACF40 VA: 0xDACF40
[NativeHeaderAttribute] // RVA: 0xDACF40 Offset: 0xDACF40 VA: 0xDACF40
