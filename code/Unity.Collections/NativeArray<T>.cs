// namespace: Unity.Collections
// kind: struct
// source: dump.cs lines 261509-262803

public struct NativeArray<T> : IDisposable, IEnumerable<T>, IEnumerable, IEquatable<NativeArray<T>> // TypeDefIndex: 3793
{
	// Fields
	[NativeDisableUnsafePtrRestrictionAttribute] // RVA: 0xDB1FF4 Offset: 0xDB1FF4 VA: 0xDB1FF4
	internal void* m_Buffer; // 0x0
	internal int m_Length; // 0x0
	internal Allocator m_AllocatorLabel; // 0x0

	// Properties
	public int Length { get; }
	public T Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(int length, Allocator allocator, NativeArrayOptions options = 1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4CF58 Offset: 0xF4CF58 VA: 0xF4CF58
	|-NativeArray<Aabb>..ctor
	|
	|-RVA: 0xF4D068 Offset: 0xF4D068 VA: 0xF4D068
	|-NativeArray<AffineTransform>..ctor
	|
	|-RVA: 0xF4D188 Offset: 0xF4D188 VA: 0xF4D188
	|-NativeArray<BIHNode>..ctor
	|
	|-RVA: 0xF4D2A8 Offset: 0xF4D2A8 VA: 0xF4D2A8
	|-NativeArray<CellSpan>..ctor
	|
	|-RVA: 0xF4D3B8 Offset: 0xF4D3B8 VA: 0xF4D3B8
	|-NativeArray<ColliderRigidbody>..ctor
	|
	|-RVA: 0xF4D4CC Offset: 0xF4D4CC VA: 0xF4D4CC
	|-NativeArray<ColliderShape>..ctor
	|
	|-RVA: 0xF4D5EC Offset: 0xF4D5EC VA: 0xF4D5EC
	|-NativeArray<CollisionMaterial>..ctor
	|
	|-RVA: 0xF4D6FC Offset: 0xF4D6FC VA: 0xF4D6FC
	|-NativeArray<DFNode>..ctor
	|
	|-RVA: 0xF4D81C Offset: 0xF4D81C VA: 0xF4D81C
	|-NativeArray<DistanceFieldHeader>..ctor
	|
	|-RVA: 0xF4D914 Offset: 0xF4D914 VA: 0xF4D914
	|-NativeArray<Edge>..ctor
	|
	|-RVA: 0xF4DA34 Offset: 0xF4DA34 VA: 0xF4DA34
	|-NativeArray<EdgeMeshHeader>..ctor
	|
	|-RVA: 0xF4DB54 Offset: 0xF4DB54 VA: 0xF4DB54
	|-NativeArray<HeightFieldHeader>..ctor
	|
	|-RVA: 0xF4DC4C Offset: 0xF4DC4C VA: 0xF4DC4C
	|-NativeArray<Triangle>..ctor
	|
	|-RVA: 0xF4DD6C Offset: 0xF4DD6C VA: 0xF4DD6C
	|-NativeArray<TriangleMeshHeader>..ctor
	|
	|-RVA: 0xF4DE8C Offset: 0xF4DE8C VA: 0xF4DE8C
	|-NativeArray<VInt4>..ctor
	|
	|-RVA: 0xF4DF8C Offset: 0xF4DF8C VA: 0xF4DF8C
	|-NativeArray<Oni.Contact>..ctor
	|
	|-RVA: 0xF4E0A0 Offset: 0xF4E0A0 VA: 0xF4E0A0
	|-NativeArray<byte>..ctor
	|
	|-RVA: 0xF4E198 Offset: 0xF4E198 VA: 0xF4E198
	|-NativeArray<int>..ctor
	|
	|-RVA: 0xF4E290 Offset: 0xF4E290 VA: 0xF4E290
	|-NativeArray<Int32Enum>..ctor
	|-NativeArray<RenderPassEvent>..ctor
	|
	|-RVA: 0xF4E388 Offset: 0xF4E388 VA: 0xF4E388
	|-NativeArray<IntPtr>..ctor
	|
	|-RVA: 0xF4E480 Offset: 0xF4E480 VA: 0xF4E480
	|-NativeArray<float>..ctor
	|
	|-RVA: 0xF4E578 Offset: 0xF4E578 VA: 0xF4E578
	|-NativeArray<LightDataGI>..ctor
	|
	|-RVA: 0xF5C34C Offset: 0xF5C34C VA: 0xF5C34C
	|-NativeArray<Plane>..ctor
	|
	|-RVA: 0xF5C41C Offset: 0xF5C41C VA: 0xF5C41C
	|-NativeArray<Quaternion>..ctor
	|
	|-RVA: 0xF5C4EC Offset: 0xF5C4EC VA: 0xF5C4EC
	|-NativeArray<BatchVisibility>..ctor
	|
	|-RVA: 0xF5C5C4 Offset: 0xF5C5C4 VA: 0xF5C5C4
	|-NativeArray<ShaderInput.LightData>..ctor
	|
	|-RVA: 0xF5C6A0 Offset: 0xF5C6A0 VA: 0xF5C6A0
	|-NativeArray<ShaderInput.ShadowData>..ctor
	|
	|-RVA: 0xF5C77C Offset: 0xF5C77C VA: 0xF5C77C
	|-NativeArray<VisibleLight>..ctor
	|
	|-RVA: 0xF5C858 Offset: 0xF5C858 VA: 0xF5C858
	|-NativeArray<Vector2>..ctor
	|
	|-RVA: 0xF5C920 Offset: 0xF5C920 VA: 0xF5C920
	|-NativeArray<Vector3>..ctor
	|
	|-RVA: 0xF5C9F8 Offset: 0xF5C9F8 VA: 0xF5C9F8
	|-NativeArray<Vector4>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void Allocate(int length, Allocator allocator, out NativeArray<T> array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20AD844 Offset: 0x20AD844 VA: 0x20AD844
	|-NativeArray<Aabb>.Allocate
	|
	|-RVA: 0x20ADEA4 Offset: 0x20ADEA4 VA: 0x20ADEA4
	|-NativeArray<AffineTransform>.Allocate
	|
	|-RVA: 0x20AE528 Offset: 0x20AE528 VA: 0x20AE528
	|-NativeArray<BIHNode>.Allocate
	|
	|-RVA: 0x20AEBA4 Offset: 0x20AEBA4 VA: 0x20AEBA4
	|-NativeArray<CellSpan>.Allocate
	|
	|-RVA: 0x20AF204 Offset: 0x20AF204 VA: 0x20AF204
	|-NativeArray<ColliderRigidbody>.Allocate
	|
	|-RVA: 0x20AF8A4 Offset: 0x20AF8A4 VA: 0x20AF8A4
	|-NativeArray<ColliderShape>.Allocate
	|
	|-RVA: 0x20AFF28 Offset: 0x20AFF28 VA: 0x20AFF28
	|-NativeArray<CollisionMaterial>.Allocate
	|
	|-RVA: 0x20B0588 Offset: 0x20B0588 VA: 0x20B0588
	|-NativeArray<DFNode>.Allocate
	|
	|-RVA: 0x20B0C0C Offset: 0x20B0C0C VA: 0x20B0C0C
	|-NativeArray<DistanceFieldHeader>.Allocate
	|
	|-RVA: 0x20B1240 Offset: 0x20B1240 VA: 0x20B1240
	|-NativeArray<Edge>.Allocate
	|
	|-RVA: 0x20B18C4 Offset: 0x20B18C4 VA: 0x20B18C4
	|-NativeArray<EdgeMeshHeader>.Allocate
	|
	|-RVA: 0x20B1F40 Offset: 0x20B1F40 VA: 0x20B1F40
	|-NativeArray<HeightFieldHeader>.Allocate
	|
	|-RVA: 0x20B2574 Offset: 0x20B2574 VA: 0x20B2574
	|-NativeArray<Triangle>.Allocate
	|
	|-RVA: 0x20B2BFC Offset: 0x20B2BFC VA: 0x20B2BFC
	|-NativeArray<TriangleMeshHeader>.Allocate
	|
	|-RVA: 0x20B3278 Offset: 0x20B3278 VA: 0x20B3278
	|-NativeArray<VInt4>.Allocate
	|
	|-RVA: 0x20B38B4 Offset: 0x20B38B4 VA: 0x20B38B4
	|-NativeArray<Oni.Contact>.Allocate
	|
	|-RVA: 0x20B3F54 Offset: 0x20B3F54 VA: 0x20B3F54
	|-NativeArray<byte>.Allocate
	|
	|-RVA: 0x20B4588 Offset: 0x20B4588 VA: 0x20B4588
	|-NativeArray<int>.Allocate
	|
	|-RVA: 0x20B4BBC Offset: 0x20B4BBC VA: 0x20B4BBC
	|-NativeArray<Int32Enum>.Allocate
	|
	|-RVA: 0x20B51F0 Offset: 0x20B51F0 VA: 0x20B51F0
	|-NativeArray<IntPtr>.Allocate
	|
	|-RVA: 0x20B5824 Offset: 0x20B5824 VA: 0x20B5824
	|-NativeArray<float>.Allocate
	|
	|-RVA: 0x20B5E60 Offset: 0x20B5E60 VA: 0x20B5E60
	|-NativeArray<LightDataGI>.Allocate
	|
	|-RVA: 0x2517390 Offset: 0x2517390 VA: 0x2517390
	|-NativeArray<Plane>.Allocate
	|
	|-RVA: 0x2517A3C Offset: 0x2517A3C VA: 0x2517A3C
	|-NativeArray<Quaternion>.Allocate
	|
	|-RVA: 0x25180E8 Offset: 0x25180E8 VA: 0x25180E8
	|-NativeArray<BatchVisibility>.Allocate
	|
	|-RVA: 0x251877C Offset: 0x251877C VA: 0x251877C
	|-NativeArray<ShaderInput.LightData>.Allocate
	|
	|-RVA: 0x2518E64 Offset: 0x2518E64 VA: 0x2518E64
	|-NativeArray<ShaderInput.ShadowData>.Allocate
	|
	|-RVA: 0x251954C Offset: 0x251954C VA: 0x251954C
	|-NativeArray<VisibleLight>.Allocate
	|
	|-RVA: 0x2519C44 Offset: 0x2519C44 VA: 0x2519C44
	|-NativeArray<Vector2>.Allocate
	|
	|-RVA: 0x251A2D8 Offset: 0x251A2D8 VA: 0x251A2D8
	|-NativeArray<Vector3>.Allocate
	|
	|-RVA: 0x251A984 Offset: 0x251A984 VA: 0x251A984
	|-NativeArray<Vector4>.Allocate
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4CF60 Offset: 0xF4CF60 VA: 0xF4CF60
	|-NativeArray<Aabb>.get_Length
	|
	|-RVA: 0xF4D070 Offset: 0xF4D070 VA: 0xF4D070
	|-NativeArray<AffineTransform>.get_Length
	|
	|-RVA: 0xF4D190 Offset: 0xF4D190 VA: 0xF4D190
	|-NativeArray<BIHNode>.get_Length
	|
	|-RVA: 0xF4D2B0 Offset: 0xF4D2B0 VA: 0xF4D2B0
	|-NativeArray<CellSpan>.get_Length
	|
	|-RVA: 0xF4D3C0 Offset: 0xF4D3C0 VA: 0xF4D3C0
	|-NativeArray<ColliderRigidbody>.get_Length
	|
	|-RVA: 0xF4D4D4 Offset: 0xF4D4D4 VA: 0xF4D4D4
	|-NativeArray<ColliderShape>.get_Length
	|
	|-RVA: 0xF4D5F4 Offset: 0xF4D5F4 VA: 0xF4D5F4
	|-NativeArray<CollisionMaterial>.get_Length
	|
	|-RVA: 0xF4D704 Offset: 0xF4D704 VA: 0xF4D704
	|-NativeArray<DFNode>.get_Length
	|
	|-RVA: 0xF4D824 Offset: 0xF4D824 VA: 0xF4D824
	|-NativeArray<DistanceFieldHeader>.get_Length
	|
	|-RVA: 0xF4D91C Offset: 0xF4D91C VA: 0xF4D91C
	|-NativeArray<Edge>.get_Length
	|
	|-RVA: 0xF4DA3C Offset: 0xF4DA3C VA: 0xF4DA3C
	|-NativeArray<EdgeMeshHeader>.get_Length
	|
	|-RVA: 0xF4DB5C Offset: 0xF4DB5C VA: 0xF4DB5C
	|-NativeArray<HeightFieldHeader>.get_Length
	|
	|-RVA: 0xF4DC54 Offset: 0xF4DC54 VA: 0xF4DC54
	|-NativeArray<Triangle>.get_Length
	|
	|-RVA: 0xF4DD74 Offset: 0xF4DD74 VA: 0xF4DD74
	|-NativeArray<TriangleMeshHeader>.get_Length
	|
	|-RVA: 0xF4DE94 Offset: 0xF4DE94 VA: 0xF4DE94
	|-NativeArray<VInt4>.get_Length
	|
	|-RVA: 0xF4DF94 Offset: 0xF4DF94 VA: 0xF4DF94
	|-NativeArray<Oni.Contact>.get_Length
	|
	|-RVA: 0xF4E0A8 Offset: 0xF4E0A8 VA: 0xF4E0A8
	|-NativeArray<byte>.get_Length
	|
	|-RVA: 0xF4E1A0 Offset: 0xF4E1A0 VA: 0xF4E1A0
	|-NativeArray<int>.get_Length
	|
	|-RVA: 0xF4E298 Offset: 0xF4E298 VA: 0xF4E298
	|-NativeArray<Int32Enum>.get_Length
	|
	|-RVA: 0xF4E390 Offset: 0xF4E390 VA: 0xF4E390
	|-NativeArray<IntPtr>.get_Length
	|
	|-RVA: 0xF4E488 Offset: 0xF4E488 VA: 0xF4E488
	|-NativeArray<float>.get_Length
	|
	|-RVA: 0xF4E580 Offset: 0xF4E580 VA: 0xF4E580
	|-NativeArray<LightDataGI>.get_Length
	|
	|-RVA: 0xF5C354 Offset: 0xF5C354 VA: 0xF5C354
	|-NativeArray<Plane>.get_Length
	|
	|-RVA: 0xF5C424 Offset: 0xF5C424 VA: 0xF5C424
	|-NativeArray<Quaternion>.get_Length
	|
	|-RVA: 0xF5C4F4 Offset: 0xF5C4F4 VA: 0xF5C4F4
	|-NativeArray<BatchVisibility>.get_Length
	|
	|-RVA: 0xF5C5CC Offset: 0xF5C5CC VA: 0xF5C5CC
	|-NativeArray<ShaderInput.LightData>.get_Length
	|
	|-RVA: 0xF5C6A8 Offset: 0xF5C6A8 VA: 0xF5C6A8
	|-NativeArray<ShaderInput.ShadowData>.get_Length
	|
	|-RVA: 0xF5C784 Offset: 0xF5C784 VA: 0xF5C784
	|-NativeArray<VisibleLight>.get_Length
	|
	|-RVA: 0xF5C860 Offset: 0xF5C860 VA: 0xF5C860
	|-NativeArray<Vector2>.get_Length
	|
	|-RVA: 0xF5C928 Offset: 0xF5C928 VA: 0xF5C928
	|-NativeArray<Vector3>.get_Length
	|
	|-RVA: 0xF5CA00 Offset: 0xF5CA00 VA: 0xF5CA00
	|-NativeArray<Vector4>.get_Length
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4CF68 Offset: 0xF4CF68 VA: 0xF4CF68
	|-NativeArray<Aabb>.get_Item
	|
	|-RVA: 0xF4D078 Offset: 0xF4D078 VA: 0xF4D078
	|-NativeArray<AffineTransform>.get_Item
	|
	|-RVA: 0xF4D198 Offset: 0xF4D198 VA: 0xF4D198
	|-NativeArray<BIHNode>.get_Item
	|
	|-RVA: 0xF4D2B8 Offset: 0xF4D2B8 VA: 0xF4D2B8
	|-NativeArray<CellSpan>.get_Item
	|
	|-RVA: 0xF4D3C8 Offset: 0xF4D3C8 VA: 0xF4D3C8
	|-NativeArray<ColliderRigidbody>.get_Item
	|
	|-RVA: 0xF4D4DC Offset: 0xF4D4DC VA: 0xF4D4DC
	|-NativeArray<ColliderShape>.get_Item
	|
	|-RVA: 0xF4D5FC Offset: 0xF4D5FC VA: 0xF4D5FC
	|-NativeArray<CollisionMaterial>.get_Item
	|
	|-RVA: 0xF4D70C Offset: 0xF4D70C VA: 0xF4D70C
	|-NativeArray<DFNode>.get_Item
	|
	|-RVA: 0xF4D82C Offset: 0xF4D82C VA: 0xF4D82C
	|-NativeArray<DistanceFieldHeader>.get_Item
	|
	|-RVA: 0xF4D924 Offset: 0xF4D924 VA: 0xF4D924
	|-NativeArray<Edge>.get_Item
	|
	|-RVA: 0xF4DA44 Offset: 0xF4DA44 VA: 0xF4DA44
	|-NativeArray<EdgeMeshHeader>.get_Item
	|
	|-RVA: 0xF4DB64 Offset: 0xF4DB64 VA: 0xF4DB64
	|-NativeArray<HeightFieldHeader>.get_Item
	|
	|-RVA: 0xF4DC5C Offset: 0xF4DC5C VA: 0xF4DC5C
	|-NativeArray<Triangle>.get_Item
	|
	|-RVA: 0xF4DD7C Offset: 0xF4DD7C VA: 0xF4DD7C
	|-NativeArray<TriangleMeshHeader>.get_Item
	|
	|-RVA: 0xF4DE9C Offset: 0xF4DE9C VA: 0xF4DE9C
	|-NativeArray<VInt4>.get_Item
	|
	|-RVA: 0xF4DF9C Offset: 0xF4DF9C VA: 0xF4DF9C
	|-NativeArray<Oni.Contact>.get_Item
	|
	|-RVA: 0xF4E0B0 Offset: 0xF4E0B0 VA: 0xF4E0B0
	|-NativeArray<byte>.get_Item
	|
	|-RVA: 0xF4E1A8 Offset: 0xF4E1A8 VA: 0xF4E1A8
	|-NativeArray<int>.get_Item
	|
	|-RVA: 0xF4E2A0 Offset: 0xF4E2A0 VA: 0xF4E2A0
	|-NativeArray<Int32Enum>.get_Item
	|
	|-RVA: 0xF4E398 Offset: 0xF4E398 VA: 0xF4E398
	|-NativeArray<IntPtr>.get_Item
	|
	|-RVA: 0xF4E490 Offset: 0xF4E490 VA: 0xF4E490
	|-NativeArray<float>.get_Item
	|
	|-RVA: 0xF4E588 Offset: 0xF4E588 VA: 0xF4E588
	|-NativeArray<LightDataGI>.get_Item
	|
	|-RVA: 0xF5C35C Offset: 0xF5C35C VA: 0xF5C35C
	|-NativeArray<Plane>.get_Item
	|
	|-RVA: 0xF5C42C Offset: 0xF5C42C VA: 0xF5C42C
	|-NativeArray<Quaternion>.get_Item
	|
	|-RVA: 0xF5C4FC Offset: 0xF5C4FC VA: 0xF5C4FC
	|-NativeArray<BatchVisibility>.get_Item
	|
	|-RVA: 0xF5C5D4 Offset: 0xF5C5D4 VA: 0xF5C5D4
	|-NativeArray<ShaderInput.LightData>.get_Item
	|
	|-RVA: 0xF5C6B0 Offset: 0xF5C6B0 VA: 0xF5C6B0
	|-NativeArray<ShaderInput.ShadowData>.get_Item
	|
	|-RVA: 0xF5C78C Offset: 0xF5C78C VA: 0xF5C78C
	|-NativeArray<VisibleLight>.get_Item
	|
	|-RVA: 0xF5C868 Offset: 0xF5C868 VA: 0xF5C868
	|-NativeArray<Vector2>.get_Item
	|
	|-RVA: 0xF5C930 Offset: 0xF5C930 VA: 0xF5C930
	|-NativeArray<Vector3>.get_Item
	|
	|-RVA: 0xF5CA08 Offset: 0xF5CA08 VA: 0xF5CA08
	|-NativeArray<Vector4>.get_Item
	*/

	[WriteAccessRequiredAttribute] // RVA: 0xDB4914 Offset: 0xDB4914 VA: 0xDB4914
	// RVA: -1 Offset: -1
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4CF80 Offset: 0xF4CF80 VA: 0xF4CF80
	|-NativeArray<Aabb>.set_Item
	|
	|-RVA: 0xF4D098 Offset: 0xF4D098 VA: 0xF4D098
	|-NativeArray<AffineTransform>.set_Item
	|
	|-RVA: 0xF4D1B8 Offset: 0xF4D1B8 VA: 0xF4D1B8
	|-NativeArray<BIHNode>.set_Item
	|
	|-RVA: 0xF4D2D0 Offset: 0xF4D2D0 VA: 0xF4D2D0
	|-NativeArray<CellSpan>.set_Item
	|
	|-RVA: 0xF4D3E0 Offset: 0xF4D3E0 VA: 0xF4D3E0
	|-NativeArray<ColliderRigidbody>.set_Item
	|
	|-RVA: 0xF4D4FC Offset: 0xF4D4FC VA: 0xF4D4FC
	|-NativeArray<ColliderShape>.set_Item
	|
	|-RVA: 0xF4D614 Offset: 0xF4D614 VA: 0xF4D614
	|-NativeArray<CollisionMaterial>.set_Item
	|
	|-RVA: 0xF4D72C Offset: 0xF4D72C VA: 0xF4D72C
	|-NativeArray<DFNode>.set_Item
	|
	|-RVA: 0xF4D838 Offset: 0xF4D838 VA: 0xF4D838
	|-NativeArray<DistanceFieldHeader>.set_Item
	|
	|-RVA: 0xF4D944 Offset: 0xF4D944 VA: 0xF4D944
	|-NativeArray<Edge>.set_Item
	|
	|-RVA: 0xF4DA64 Offset: 0xF4DA64 VA: 0xF4DA64
	|-NativeArray<EdgeMeshHeader>.set_Item
	|
	|-RVA: 0xF4DB70 Offset: 0xF4DB70 VA: 0xF4DB70
	|-NativeArray<HeightFieldHeader>.set_Item
	|
	|-RVA: 0xF4DC7C Offset: 0xF4DC7C VA: 0xF4DC7C
	|-NativeArray<Triangle>.set_Item
	|
	|-RVA: 0xF4DD9C Offset: 0xF4DD9C VA: 0xF4DD9C
	|-NativeArray<TriangleMeshHeader>.set_Item
	|
	|-RVA: 0xF4DEAC Offset: 0xF4DEAC VA: 0xF4DEAC
	|-NativeArray<VInt4>.set_Item
	|
	|-RVA: 0xF4DFB4 Offset: 0xF4DFB4 VA: 0xF4DFB4
	|-NativeArray<Oni.Contact>.set_Item
	|
	|-RVA: 0xF4E0BC Offset: 0xF4E0BC VA: 0xF4E0BC
	|-NativeArray<byte>.set_Item
	|
	|-RVA: 0xF4E1B4 Offset: 0xF4E1B4 VA: 0xF4E1B4
	|-NativeArray<int>.set_Item
	|
	|-RVA: 0xF4E2AC Offset: 0xF4E2AC VA: 0xF4E2AC
	|-NativeArray<Int32Enum>.set_Item
	|
	|-RVA: 0xF4E3A4 Offset: 0xF4E3A4 VA: 0xF4E3A4
	|-NativeArray<IntPtr>.set_Item
	|
	|-RVA: 0xF4E49C Offset: 0xF4E49C VA: 0xF4E49C
	|-NativeArray<float>.set_Item
	|
	|-RVA: 0xF4E5A0 Offset: 0xF4E5A0 VA: 0xF4E5A0
	|-NativeArray<LightDataGI>.set_Item
	|
	|-RVA: 0xF5C370 Offset: 0xF5C370 VA: 0xF5C370
	|-NativeArray<Plane>.set_Item
	|
	|-RVA: 0xF5C440 Offset: 0xF5C440 VA: 0xF5C440
	|-NativeArray<Quaternion>.set_Item
	|
	|-RVA: 0xF5C514 Offset: 0xF5C514 VA: 0xF5C514
	|-NativeArray<BatchVisibility>.set_Item
	|
	|-RVA: 0xF5C5EC Offset: 0xF5C5EC VA: 0xF5C5EC
	|-NativeArray<ShaderInput.LightData>.set_Item
	|
	|-RVA: 0xF5C6C8 Offset: 0xF5C6C8 VA: 0xF5C6C8
	|-NativeArray<ShaderInput.ShadowData>.set_Item
	|
	|-RVA: 0xF5C7A4 Offset: 0xF5C7A4 VA: 0xF5C7A4
	|-NativeArray<VisibleLight>.set_Item
	|
	|-RVA: 0xF5C878 Offset: 0xF5C878 VA: 0xF5C878
	|-NativeArray<Vector2>.set_Item
	|
	|-RVA: 0xF5C948 Offset: 0xF5C948 VA: 0xF5C948
	|-NativeArray<Vector3>.set_Item
	|
	|-RVA: 0xF5CA1C Offset: 0xF5CA1C VA: 0xF5CA1C
	|-NativeArray<Vector4>.set_Item
	*/

	// RVA: -1 Offset: -1
	private void Deallocate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4CF98 Offset: 0xF4CF98 VA: 0xF4CF98
	|-NativeArray<Aabb>.Deallocate
	|
	|-RVA: 0xF4D0B8 Offset: 0xF4D0B8 VA: 0xF4D0B8
	|-NativeArray<AffineTransform>.Deallocate
	|
	|-RVA: 0xF4D1D8 Offset: 0xF4D1D8 VA: 0xF4D1D8
	|-NativeArray<BIHNode>.Deallocate
	|
	|-RVA: 0xF4D2E8 Offset: 0xF4D2E8 VA: 0xF4D2E8
	|-NativeArray<CellSpan>.Deallocate
	|
	|-RVA: 0xF4D3FC Offset: 0xF4D3FC VA: 0xF4D3FC
	|-NativeArray<ColliderRigidbody>.Deallocate
	|
	|-RVA: 0xF4D51C Offset: 0xF4D51C VA: 0xF4D51C
	|-NativeArray<ColliderShape>.Deallocate
	|
	|-RVA: 0xF4D62C Offset: 0xF4D62C VA: 0xF4D62C
	|-NativeArray<CollisionMaterial>.Deallocate
	|
	|-RVA: 0xF4D74C Offset: 0xF4D74C VA: 0xF4D74C
	|-NativeArray<DFNode>.Deallocate
	|
	|-RVA: 0xF4D844 Offset: 0xF4D844 VA: 0xF4D844
	|-NativeArray<DistanceFieldHeader>.Deallocate
	|
	|-RVA: 0xF4D964 Offset: 0xF4D964 VA: 0xF4D964
	|-NativeArray<Edge>.Deallocate
	|
	|-RVA: 0xF4DA84 Offset: 0xF4DA84 VA: 0xF4DA84
	|-NativeArray<EdgeMeshHeader>.Deallocate
	|
	|-RVA: 0xF4DB7C Offset: 0xF4DB7C VA: 0xF4DB7C
	|-NativeArray<HeightFieldHeader>.Deallocate
	|
	|-RVA: 0xF4DC9C Offset: 0xF4DC9C VA: 0xF4DC9C
	|-NativeArray<Triangle>.Deallocate
	|
	|-RVA: 0xF4DDBC Offset: 0xF4DDBC VA: 0xF4DDBC
	|-NativeArray<TriangleMeshHeader>.Deallocate
	|
	|-RVA: 0xF4DEBC Offset: 0xF4DEBC VA: 0xF4DEBC
	|-NativeArray<VInt4>.Deallocate
	|
	|-RVA: 0xF4DFD0 Offset: 0xF4DFD0 VA: 0xF4DFD0
	|-NativeArray<Oni.Contact>.Deallocate
	|
	|-RVA: 0xF4E0C8 Offset: 0xF4E0C8 VA: 0xF4E0C8
	|-NativeArray<byte>.Deallocate
	|
	|-RVA: 0xF4E1C0 Offset: 0xF4E1C0 VA: 0xF4E1C0
	|-NativeArray<int>.Deallocate
	|
	|-RVA: 0xF4E2B8 Offset: 0xF4E2B8 VA: 0xF4E2B8
	|-NativeArray<Int32Enum>.Deallocate
	|
	|-RVA: 0xF4E3B0 Offset: 0xF4E3B0 VA: 0xF4E3B0
	|-NativeArray<IntPtr>.Deallocate
	|
	|-RVA: 0xF4E4A8 Offset: 0xF4E4A8 VA: 0xF4E4A8
	|-NativeArray<float>.Deallocate
	|
	|-RVA: 0xF4E5BC Offset: 0xF4E5BC VA: 0xF4E5BC
	|-NativeArray<LightDataGI>.Deallocate
	|
	|-RVA: 0xF5C384 Offset: 0xF5C384 VA: 0xF5C384
	|-NativeArray<Plane>.Deallocate
	|
	|-RVA: 0xF5C454 Offset: 0xF5C454 VA: 0xF5C454
	|-NativeArray<Quaternion>.Deallocate
	|
	|-RVA: 0xF5C52C Offset: 0xF5C52C VA: 0xF5C52C
	|-NativeArray<BatchVisibility>.Deallocate
	|
	|-RVA: 0xF5C608 Offset: 0xF5C608 VA: 0xF5C608
	|-NativeArray<ShaderInput.LightData>.Deallocate
	|
	|-RVA: 0xF5C6E4 Offset: 0xF5C6E4 VA: 0xF5C6E4
	|-NativeArray<ShaderInput.ShadowData>.Deallocate
	|
	|-RVA: 0xF5C7C0 Offset: 0xF5C7C0 VA: 0xF5C7C0
	|-NativeArray<VisibleLight>.Deallocate
	|
	|-RVA: 0xF5C888 Offset: 0xF5C888 VA: 0xF5C888
	|-NativeArray<Vector2>.Deallocate
	|
	|-RVA: 0xF5C960 Offset: 0xF5C960 VA: 0xF5C960
	|-NativeArray<Vector3>.Deallocate
	|
	|-RVA: 0xF5CA30 Offset: 0xF5CA30 VA: 0xF5CA30
	|-NativeArray<Vector4>.Deallocate
	*/

	[WriteAccessRequiredAttribute] // RVA: 0xDB4924 Offset: 0xDB4924 VA: 0xDB4924
	// RVA: -1 Offset: -1 Slot: 4
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4CFCC Offset: 0xF4CFCC VA: 0xF4CFCC
	|-NativeArray<Aabb>.Dispose
	|
	|-RVA: 0xF4D0EC Offset: 0xF4D0EC VA: 0xF4D0EC
	|-NativeArray<AffineTransform>.Dispose
	|
	|-RVA: 0xF4D20C Offset: 0xF4D20C VA: 0xF4D20C
	|-NativeArray<BIHNode>.Dispose
	|
	|-RVA: 0xF4D31C Offset: 0xF4D31C VA: 0xF4D31C
	|-NativeArray<CellSpan>.Dispose
	|
	|-RVA: 0xF4D430 Offset: 0xF4D430 VA: 0xF4D430
	|-NativeArray<ColliderRigidbody>.Dispose
	|
	|-RVA: 0xF4D550 Offset: 0xF4D550 VA: 0xF4D550
	|-NativeArray<ColliderShape>.Dispose
	|
	|-RVA: 0xF4D660 Offset: 0xF4D660 VA: 0xF4D660
	|-NativeArray<CollisionMaterial>.Dispose
	|
	|-RVA: 0xF4D780 Offset: 0xF4D780 VA: 0xF4D780
	|-NativeArray<DFNode>.Dispose
	|
	|-RVA: 0xF4D878 Offset: 0xF4D878 VA: 0xF4D878
	|-NativeArray<DistanceFieldHeader>.Dispose
	|
	|-RVA: 0xF4D998 Offset: 0xF4D998 VA: 0xF4D998
	|-NativeArray<Edge>.Dispose
	|
	|-RVA: 0xF4DAB8 Offset: 0xF4DAB8 VA: 0xF4DAB8
	|-NativeArray<EdgeMeshHeader>.Dispose
	|
	|-RVA: 0xF4DBB0 Offset: 0xF4DBB0 VA: 0xF4DBB0
	|-NativeArray<HeightFieldHeader>.Dispose
	|
	|-RVA: 0xF4DCD0 Offset: 0xF4DCD0 VA: 0xF4DCD0
	|-NativeArray<Triangle>.Dispose
	|
	|-RVA: 0xF4DDF0 Offset: 0xF4DDF0 VA: 0xF4DDF0
	|-NativeArray<TriangleMeshHeader>.Dispose
	|
	|-RVA: 0xF4DEF0 Offset: 0xF4DEF0 VA: 0xF4DEF0
	|-NativeArray<VInt4>.Dispose
	|
	|-RVA: 0xF4E004 Offset: 0xF4E004 VA: 0xF4E004
	|-NativeArray<Oni.Contact>.Dispose
	|
	|-RVA: 0xF4E0FC Offset: 0xF4E0FC VA: 0xF4E0FC
	|-NativeArray<byte>.Dispose
	|
	|-RVA: 0xF4E1F4 Offset: 0xF4E1F4 VA: 0xF4E1F4
	|-NativeArray<int>.Dispose
	|
	|-RVA: 0xF4E2EC Offset: 0xF4E2EC VA: 0xF4E2EC
	|-NativeArray<Int32Enum>.Dispose
	|-NativeArray<RenderPassEvent>.Dispose
	|
	|-RVA: 0xF4E3E4 Offset: 0xF4E3E4 VA: 0xF4E3E4
	|-NativeArray<IntPtr>.Dispose
	|
	|-RVA: 0xF4E4DC Offset: 0xF4E4DC VA: 0xF4E4DC
	|-NativeArray<float>.Dispose
	|
	|-RVA: 0xF4E5F0 Offset: 0xF4E5F0 VA: 0xF4E5F0
	|-NativeArray<LightDataGI>.Dispose
	|
	|-RVA: 0xF5C3B8 Offset: 0xF5C3B8 VA: 0xF5C3B8
	|-NativeArray<Plane>.Dispose
	|
	|-RVA: 0xF5C488 Offset: 0xF5C488 VA: 0xF5C488
	|-NativeArray<Quaternion>.Dispose
	|
	|-RVA: 0xF5C560 Offset: 0xF5C560 VA: 0xF5C560
	|-NativeArray<BatchVisibility>.Dispose
	|
	|-RVA: 0xF5C63C Offset: 0xF5C63C VA: 0xF5C63C
	|-NativeArray<ShaderInput.LightData>.Dispose
	|
	|-RVA: 0xF5C718 Offset: 0xF5C718 VA: 0xF5C718
	|-NativeArray<ShaderInput.ShadowData>.Dispose
	|
	|-RVA: 0xF5C7F4 Offset: 0xF5C7F4 VA: 0xF5C7F4
	|-NativeArray<VisibleLight>.Dispose
	|
	|-RVA: 0xF5C8BC Offset: 0xF5C8BC VA: 0xF5C8BC
	|-NativeArray<Vector2>.Dispose
	|
	|-RVA: 0xF5C994 Offset: 0xF5C994 VA: 0xF5C994
	|-NativeArray<Vector3>.Dispose
	|
	|-RVA: 0xF5CA64 Offset: 0xF5CA64 VA: 0xF5CA64
	|-NativeArray<Vector4>.Dispose
	*/

	// RVA: -1 Offset: -1
	public NativeArray.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4CFD4 Offset: 0xF4CFD4 VA: 0xF4CFD4
	|-NativeArray<Aabb>.GetEnumerator
	|
	|-RVA: 0xF4D0F4 Offset: 0xF4D0F4 VA: 0xF4D0F4
	|-NativeArray<AffineTransform>.GetEnumerator
	|
	|-RVA: 0xF4D214 Offset: 0xF4D214 VA: 0xF4D214
	|-NativeArray<BIHNode>.GetEnumerator
	|
	|-RVA: 0xF4D324 Offset: 0xF4D324 VA: 0xF4D324
	|-NativeArray<CellSpan>.GetEnumerator
	|
	|-RVA: 0xF4D438 Offset: 0xF4D438 VA: 0xF4D438
	|-NativeArray<ColliderRigidbody>.GetEnumerator
	|
	|-RVA: 0xF4D558 Offset: 0xF4D558 VA: 0xF4D558
	|-NativeArray<ColliderShape>.GetEnumerator
	|
	|-RVA: 0xF4D668 Offset: 0xF4D668 VA: 0xF4D668
	|-NativeArray<CollisionMaterial>.GetEnumerator
	|
	|-RVA: 0xF4D788 Offset: 0xF4D788 VA: 0xF4D788
	|-NativeArray<DFNode>.GetEnumerator
	|
	|-RVA: 0xF4D880 Offset: 0xF4D880 VA: 0xF4D880
	|-NativeArray<DistanceFieldHeader>.GetEnumerator
	|
	|-RVA: 0xF4D9A0 Offset: 0xF4D9A0 VA: 0xF4D9A0
	|-NativeArray<Edge>.GetEnumerator
	|
	|-RVA: 0xF4DAC0 Offset: 0xF4DAC0 VA: 0xF4DAC0
	|-NativeArray<EdgeMeshHeader>.GetEnumerator
	|
	|-RVA: 0xF4DBB8 Offset: 0xF4DBB8 VA: 0xF4DBB8
	|-NativeArray<HeightFieldHeader>.GetEnumerator
	|
	|-RVA: 0xF4DCD8 Offset: 0xF4DCD8 VA: 0xF4DCD8
	|-NativeArray<Triangle>.GetEnumerator
	|
	|-RVA: 0xF4DDF8 Offset: 0xF4DDF8 VA: 0xF4DDF8
	|-NativeArray<TriangleMeshHeader>.GetEnumerator
	|
	|-RVA: 0xF4DEF8 Offset: 0xF4DEF8 VA: 0xF4DEF8
	|-NativeArray<VInt4>.GetEnumerator
	|
	|-RVA: 0xF4E00C Offset: 0xF4E00C VA: 0xF4E00C
	|-NativeArray<Oni.Contact>.GetEnumerator
	|
	|-RVA: 0xF4E104 Offset: 0xF4E104 VA: 0xF4E104
	|-NativeArray<byte>.GetEnumerator
	|
	|-RVA: 0xF4E1FC Offset: 0xF4E1FC VA: 0xF4E1FC
	|-NativeArray<int>.GetEnumerator
	|
	|-RVA: 0xF4E2F4 Offset: 0xF4E2F4 VA: 0xF4E2F4
	|-NativeArray<Int32Enum>.GetEnumerator
	|
	|-RVA: 0xF4E3EC Offset: 0xF4E3EC VA: 0xF4E3EC
	|-NativeArray<IntPtr>.GetEnumerator
	|
	|-RVA: 0xF4E4E4 Offset: 0xF4E4E4 VA: 0xF4E4E4
	|-NativeArray<float>.GetEnumerator
	|
	|-RVA: 0xF4E5F8 Offset: 0xF4E5F8 VA: 0xF4E5F8
	|-NativeArray<LightDataGI>.GetEnumerator
	|
	|-RVA: 0xF5C3C0 Offset: 0xF5C3C0 VA: 0xF5C3C0
	|-NativeArray<Plane>.GetEnumerator
	|
	|-RVA: 0xF5C490 Offset: 0xF5C490 VA: 0xF5C490
	|-NativeArray<Quaternion>.GetEnumerator
	|
	|-RVA: 0xF5C568 Offset: 0xF5C568 VA: 0xF5C568
	|-NativeArray<BatchVisibility>.GetEnumerator
	|
	|-RVA: 0xF5C644 Offset: 0xF5C644 VA: 0xF5C644
	|-NativeArray<ShaderInput.LightData>.GetEnumerator
	|
	|-RVA: 0xF5C720 Offset: 0xF5C720 VA: 0xF5C720
	|-NativeArray<ShaderInput.ShadowData>.GetEnumerator
	|
	|-RVA: 0xF5C7FC Offset: 0xF5C7FC VA: 0xF5C7FC
	|-NativeArray<VisibleLight>.GetEnumerator
	|
	|-RVA: 0xF5C8C4 Offset: 0xF5C8C4 VA: 0xF5C8C4
	|-NativeArray<Vector2>.GetEnumerator
	|
	|-RVA: 0xF5C99C Offset: 0xF5C99C VA: 0xF5C99C
	|-NativeArray<Vector3>.GetEnumerator
	|
	|-RVA: 0xF5CA6C Offset: 0xF5CA6C VA: 0xF5CA6C
	|-NativeArray<Vector4>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4D014 Offset: 0xF4D014 VA: 0xF4D014
	|-NativeArray<Aabb>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4D134 Offset: 0xF4D134 VA: 0xF4D134
	|-NativeArray<AffineTransform>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4D254 Offset: 0xF4D254 VA: 0xF4D254
	|-NativeArray<BIHNode>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4D364 Offset: 0xF4D364 VA: 0xF4D364
	|-NativeArray<CellSpan>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4D478 Offset: 0xF4D478 VA: 0xF4D478
	|-NativeArray<ColliderRigidbody>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4D598 Offset: 0xF4D598 VA: 0xF4D598
	|-NativeArray<ColliderShape>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4D6A8 Offset: 0xF4D6A8 VA: 0xF4D6A8
	|-NativeArray<CollisionMaterial>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4D7C8 Offset: 0xF4D7C8 VA: 0xF4D7C8
	|-NativeArray<DFNode>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4D8C0 Offset: 0xF4D8C0 VA: 0xF4D8C0
	|-NativeArray<DistanceFieldHeader>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4D9E0 Offset: 0xF4D9E0 VA: 0xF4D9E0
	|-NativeArray<Edge>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4DB00 Offset: 0xF4DB00 VA: 0xF4DB00
	|-NativeArray<EdgeMeshHeader>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4DBF8 Offset: 0xF4DBF8 VA: 0xF4DBF8
	|-NativeArray<HeightFieldHeader>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4DD18 Offset: 0xF4DD18 VA: 0xF4DD18
	|-NativeArray<Triangle>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4DE38 Offset: 0xF4DE38 VA: 0xF4DE38
	|-NativeArray<TriangleMeshHeader>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4DF38 Offset: 0xF4DF38 VA: 0xF4DF38
	|-NativeArray<VInt4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4E04C Offset: 0xF4E04C VA: 0xF4E04C
	|-NativeArray<Oni.Contact>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4E144 Offset: 0xF4E144 VA: 0xF4E144
	|-NativeArray<byte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4E23C Offset: 0xF4E23C VA: 0xF4E23C
	|-NativeArray<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4E334 Offset: 0xF4E334 VA: 0xF4E334
	|-NativeArray<Int32Enum>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4E42C Offset: 0xF4E42C VA: 0xF4E42C
	|-NativeArray<IntPtr>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4E524 Offset: 0xF4E524 VA: 0xF4E524
	|-NativeArray<float>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF4E638 Offset: 0xF4E638 VA: 0xF4E638
	|-NativeArray<LightDataGI>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5C3C8 Offset: 0xF5C3C8 VA: 0xF5C3C8
	|-NativeArray<Plane>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5C498 Offset: 0xF5C498 VA: 0xF5C498
	|-NativeArray<Quaternion>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5C570 Offset: 0xF5C570 VA: 0xF5C570
	|-NativeArray<BatchVisibility>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5C64C Offset: 0xF5C64C VA: 0xF5C64C
	|-NativeArray<ShaderInput.LightData>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5C728 Offset: 0xF5C728 VA: 0xF5C728
	|-NativeArray<ShaderInput.ShadowData>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5C804 Offset: 0xF5C804 VA: 0xF5C804
	|-NativeArray<VisibleLight>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5C8CC Offset: 0xF5C8CC VA: 0xF5C8CC
	|-NativeArray<Vector2>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5C9A4 Offset: 0xF5C9A4 VA: 0xF5C9A4
	|-NativeArray<Vector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5CA74 Offset: 0xF5CA74 VA: 0xF5CA74
	|-NativeArray<Vector4>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4D01C Offset: 0xF4D01C VA: 0xF4D01C
	|-NativeArray<Aabb>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4D13C Offset: 0xF4D13C VA: 0xF4D13C
	|-NativeArray<AffineTransform>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4D25C Offset: 0xF4D25C VA: 0xF4D25C
	|-NativeArray<BIHNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4D36C Offset: 0xF4D36C VA: 0xF4D36C
	|-NativeArray<CellSpan>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4D480 Offset: 0xF4D480 VA: 0xF4D480
	|-NativeArray<ColliderRigidbody>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4D5A0 Offset: 0xF4D5A0 VA: 0xF4D5A0
	|-NativeArray<ColliderShape>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4D6B0 Offset: 0xF4D6B0 VA: 0xF4D6B0
	|-NativeArray<CollisionMaterial>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4D7D0 Offset: 0xF4D7D0 VA: 0xF4D7D0
	|-NativeArray<DFNode>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4D8C8 Offset: 0xF4D8C8 VA: 0xF4D8C8
	|-NativeArray<DistanceFieldHeader>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4D9E8 Offset: 0xF4D9E8 VA: 0xF4D9E8
	|-NativeArray<Edge>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4DB08 Offset: 0xF4DB08 VA: 0xF4DB08
	|-NativeArray<EdgeMeshHeader>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4DC00 Offset: 0xF4DC00 VA: 0xF4DC00
	|-NativeArray<HeightFieldHeader>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4DD20 Offset: 0xF4DD20 VA: 0xF4DD20
	|-NativeArray<Triangle>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4DE40 Offset: 0xF4DE40 VA: 0xF4DE40
	|-NativeArray<TriangleMeshHeader>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4DF40 Offset: 0xF4DF40 VA: 0xF4DF40
	|-NativeArray<VInt4>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4E054 Offset: 0xF4E054 VA: 0xF4E054
	|-NativeArray<Oni.Contact>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4E14C Offset: 0xF4E14C VA: 0xF4E14C
	|-NativeArray<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4E244 Offset: 0xF4E244 VA: 0xF4E244
	|-NativeArray<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4E33C Offset: 0xF4E33C VA: 0xF4E33C
	|-NativeArray<Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4E434 Offset: 0xF4E434 VA: 0xF4E434
	|-NativeArray<IntPtr>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4E52C Offset: 0xF4E52C VA: 0xF4E52C
	|-NativeArray<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF4E640 Offset: 0xF4E640 VA: 0xF4E640
	|-NativeArray<LightDataGI>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5C3D0 Offset: 0xF5C3D0 VA: 0xF5C3D0
	|-NativeArray<Plane>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5C4A0 Offset: 0xF5C4A0 VA: 0xF5C4A0
	|-NativeArray<Quaternion>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5C578 Offset: 0xF5C578 VA: 0xF5C578
	|-NativeArray<BatchVisibility>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5C654 Offset: 0xF5C654 VA: 0xF5C654
	|-NativeArray<ShaderInput.LightData>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5C730 Offset: 0xF5C730 VA: 0xF5C730
	|-NativeArray<ShaderInput.ShadowData>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5C80C Offset: 0xF5C80C VA: 0xF5C80C
	|-NativeArray<VisibleLight>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5C8D4 Offset: 0xF5C8D4 VA: 0xF5C8D4
	|-NativeArray<Vector2>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5C9AC Offset: 0xF5C9AC VA: 0xF5C9AC
	|-NativeArray<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5CA7C Offset: 0xF5CA7C VA: 0xF5CA7C
	|-NativeArray<Vector4>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public bool Equals(NativeArray<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4D024 Offset: 0xF4D024 VA: 0xF4D024
	|-NativeArray<Aabb>.Equals
	|
	|-RVA: 0xF4D144 Offset: 0xF4D144 VA: 0xF4D144
	|-NativeArray<AffineTransform>.Equals
	|
	|-RVA: 0xF4D264 Offset: 0xF4D264 VA: 0xF4D264
	|-NativeArray<BIHNode>.Equals
	|
	|-RVA: 0xF4D374 Offset: 0xF4D374 VA: 0xF4D374
	|-NativeArray<CellSpan>.Equals
	|
	|-RVA: 0xF4D488 Offset: 0xF4D488 VA: 0xF4D488
	|-NativeArray<ColliderRigidbody>.Equals
	|
	|-RVA: 0xF4D5A8 Offset: 0xF4D5A8 VA: 0xF4D5A8
	|-NativeArray<ColliderShape>.Equals
	|
	|-RVA: 0xF4D6B8 Offset: 0xF4D6B8 VA: 0xF4D6B8
	|-NativeArray<CollisionMaterial>.Equals
	|
	|-RVA: 0xF4D7D8 Offset: 0xF4D7D8 VA: 0xF4D7D8
	|-NativeArray<DFNode>.Equals
	|
	|-RVA: 0xF4D8D0 Offset: 0xF4D8D0 VA: 0xF4D8D0
	|-NativeArray<DistanceFieldHeader>.Equals
	|
	|-RVA: 0xF4D9F0 Offset: 0xF4D9F0 VA: 0xF4D9F0
	|-NativeArray<Edge>.Equals
	|
	|-RVA: 0xF4DB10 Offset: 0xF4DB10 VA: 0xF4DB10
	|-NativeArray<EdgeMeshHeader>.Equals
	|
	|-RVA: 0xF4DC08 Offset: 0xF4DC08 VA: 0xF4DC08
	|-NativeArray<HeightFieldHeader>.Equals
	|
	|-RVA: 0xF4DD28 Offset: 0xF4DD28 VA: 0xF4DD28
	|-NativeArray<Triangle>.Equals
	|
	|-RVA: 0xF4DE48 Offset: 0xF4DE48 VA: 0xF4DE48
	|-NativeArray<TriangleMeshHeader>.Equals
	|
	|-RVA: 0xF4DF48 Offset: 0xF4DF48 VA: 0xF4DF48
	|-NativeArray<VInt4>.Equals
	|
	|-RVA: 0xF4E05C Offset: 0xF4E05C VA: 0xF4E05C
	|-NativeArray<Oni.Contact>.Equals
	|
	|-RVA: 0xF4E154 Offset: 0xF4E154 VA: 0xF4E154
	|-NativeArray<byte>.Equals
	|
	|-RVA: 0xF4E24C Offset: 0xF4E24C VA: 0xF4E24C
	|-NativeArray<int>.Equals
	|
	|-RVA: 0xF4E344 Offset: 0xF4E344 VA: 0xF4E344
	|-NativeArray<Int32Enum>.Equals
	|
	|-RVA: 0xF4E43C Offset: 0xF4E43C VA: 0xF4E43C
	|-NativeArray<IntPtr>.Equals
	|
	|-RVA: 0xF4E534 Offset: 0xF4E534 VA: 0xF4E534
	|-NativeArray<float>.Equals
	|
	|-RVA: 0xF4E648 Offset: 0xF4E648 VA: 0xF4E648
	|-NativeArray<LightDataGI>.Equals
	|
	|-RVA: 0xF5C3D8 Offset: 0xF5C3D8 VA: 0xF5C3D8
	|-NativeArray<Plane>.Equals
	|
	|-RVA: 0xF5C4A8 Offset: 0xF5C4A8 VA: 0xF5C4A8
	|-NativeArray<Quaternion>.Equals
	|
	|-RVA: 0xF5C580 Offset: 0xF5C580 VA: 0xF5C580
	|-NativeArray<BatchVisibility>.Equals
	|
	|-RVA: 0xF5C65C Offset: 0xF5C65C VA: 0xF5C65C
	|-NativeArray<ShaderInput.LightData>.Equals
	|
	|-RVA: 0xF5C738 Offset: 0xF5C738 VA: 0xF5C738
	|-NativeArray<ShaderInput.ShadowData>.Equals
	|
	|-RVA: 0xF5C814 Offset: 0xF5C814 VA: 0xF5C814
	|-NativeArray<VisibleLight>.Equals
	|
	|-RVA: 0xF5C8DC Offset: 0xF5C8DC VA: 0xF5C8DC
	|-NativeArray<Vector2>.Equals
	|
	|-RVA: 0xF5C9B4 Offset: 0xF5C9B4 VA: 0xF5C9B4
	|-NativeArray<Vector3>.Equals
	|
	|-RVA: 0xF5CA84 Offset: 0xF5CA84 VA: 0xF5CA84
	|-NativeArray<Vector4>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4D048 Offset: 0xF4D048 VA: 0xF4D048
	|-NativeArray<Aabb>.Equals
	|
	|-RVA: 0xF4D168 Offset: 0xF4D168 VA: 0xF4D168
	|-NativeArray<AffineTransform>.Equals
	|
	|-RVA: 0xF4D288 Offset: 0xF4D288 VA: 0xF4D288
	|-NativeArray<BIHNode>.Equals
	|
	|-RVA: 0xF4D398 Offset: 0xF4D398 VA: 0xF4D398
	|-NativeArray<CellSpan>.Equals
	|
	|-RVA: 0xF4D4AC Offset: 0xF4D4AC VA: 0xF4D4AC
	|-NativeArray<ColliderRigidbody>.Equals
	|
	|-RVA: 0xF4D5CC Offset: 0xF4D5CC VA: 0xF4D5CC
	|-NativeArray<ColliderShape>.Equals
	|
	|-RVA: 0xF4D6DC Offset: 0xF4D6DC VA: 0xF4D6DC
	|-NativeArray<CollisionMaterial>.Equals
	|
	|-RVA: 0xF4D7FC Offset: 0xF4D7FC VA: 0xF4D7FC
	|-NativeArray<DFNode>.Equals
	|
	|-RVA: 0xF4D8F4 Offset: 0xF4D8F4 VA: 0xF4D8F4
	|-NativeArray<DistanceFieldHeader>.Equals
	|
	|-RVA: 0xF4DA14 Offset: 0xF4DA14 VA: 0xF4DA14
	|-NativeArray<Edge>.Equals
	|
	|-RVA: 0xF4DB34 Offset: 0xF4DB34 VA: 0xF4DB34
	|-NativeArray<EdgeMeshHeader>.Equals
	|
	|-RVA: 0xF4DC2C Offset: 0xF4DC2C VA: 0xF4DC2C
	|-NativeArray<HeightFieldHeader>.Equals
	|
	|-RVA: 0xF4DD4C Offset: 0xF4DD4C VA: 0xF4DD4C
	|-NativeArray<Triangle>.Equals
	|
	|-RVA: 0xF4DE6C Offset: 0xF4DE6C VA: 0xF4DE6C
	|-NativeArray<TriangleMeshHeader>.Equals
	|
	|-RVA: 0xF4DF6C Offset: 0xF4DF6C VA: 0xF4DF6C
	|-NativeArray<VInt4>.Equals
	|
	|-RVA: 0xF4E080 Offset: 0xF4E080 VA: 0xF4E080
	|-NativeArray<Oni.Contact>.Equals
	|
	|-RVA: 0xF4E178 Offset: 0xF4E178 VA: 0xF4E178
	|-NativeArray<byte>.Equals
	|
	|-RVA: 0xF4E270 Offset: 0xF4E270 VA: 0xF4E270
	|-NativeArray<int>.Equals
	|
	|-RVA: 0xF4E368 Offset: 0xF4E368 VA: 0xF4E368
	|-NativeArray<Int32Enum>.Equals
	|
	|-RVA: 0xF4E460 Offset: 0xF4E460 VA: 0xF4E460
	|-NativeArray<IntPtr>.Equals
	|
	|-RVA: 0xF4E558 Offset: 0xF4E558 VA: 0xF4E558
	|-NativeArray<float>.Equals
	|
	|-RVA: 0xF4E66C Offset: 0xF4E66C VA: 0xF4E66C
	|-NativeArray<LightDataGI>.Equals
	|
	|-RVA: 0xF5C3FC Offset: 0xF5C3FC VA: 0xF5C3FC
	|-NativeArray<Plane>.Equals
	|
	|-RVA: 0xF5C4CC Offset: 0xF5C4CC VA: 0xF5C4CC
	|-NativeArray<Quaternion>.Equals
	|
	|-RVA: 0xF5C5A4 Offset: 0xF5C5A4 VA: 0xF5C5A4
	|-NativeArray<BatchVisibility>.Equals
	|
	|-RVA: 0xF5C680 Offset: 0xF5C680 VA: 0xF5C680
	|-NativeArray<ShaderInput.LightData>.Equals
	|
	|-RVA: 0xF5C75C Offset: 0xF5C75C VA: 0xF5C75C
	|-NativeArray<ShaderInput.ShadowData>.Equals
	|
	|-RVA: 0xF5C838 Offset: 0xF5C838 VA: 0xF5C838
	|-NativeArray<VisibleLight>.Equals
	|
	|-RVA: 0xF5C900 Offset: 0xF5C900 VA: 0xF5C900
	|-NativeArray<Vector2>.Equals
	|
	|-RVA: 0xF5C9D8 Offset: 0xF5C9D8 VA: 0xF5C9D8
	|-NativeArray<Vector3>.Equals
	|
	|-RVA: 0xF5CAA8 Offset: 0xF5CAA8 VA: 0xF5CAA8
	|-NativeArray<Vector4>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4D050 Offset: 0xF4D050 VA: 0xF4D050
	|-NativeArray<Aabb>.GetHashCode
	|
	|-RVA: 0xF4D170 Offset: 0xF4D170 VA: 0xF4D170
	|-NativeArray<AffineTransform>.GetHashCode
	|
	|-RVA: 0xF4D290 Offset: 0xF4D290 VA: 0xF4D290
	|-NativeArray<BIHNode>.GetHashCode
	|
	|-RVA: 0xF4D3A0 Offset: 0xF4D3A0 VA: 0xF4D3A0
	|-NativeArray<CellSpan>.GetHashCode
	|
	|-RVA: 0xF4D4B4 Offset: 0xF4D4B4 VA: 0xF4D4B4
	|-NativeArray<ColliderRigidbody>.GetHashCode
	|
	|-RVA: 0xF4D5D4 Offset: 0xF4D5D4 VA: 0xF4D5D4
	|-NativeArray<ColliderShape>.GetHashCode
	|
	|-RVA: 0xF4D6E4 Offset: 0xF4D6E4 VA: 0xF4D6E4
	|-NativeArray<CollisionMaterial>.GetHashCode
	|
	|-RVA: 0xF4D804 Offset: 0xF4D804 VA: 0xF4D804
	|-NativeArray<DFNode>.GetHashCode
	|
	|-RVA: 0xF4D8FC Offset: 0xF4D8FC VA: 0xF4D8FC
	|-NativeArray<DistanceFieldHeader>.GetHashCode
	|
	|-RVA: 0xF4DA1C Offset: 0xF4DA1C VA: 0xF4DA1C
	|-NativeArray<Edge>.GetHashCode
	|
	|-RVA: 0xF4DB3C Offset: 0xF4DB3C VA: 0xF4DB3C
	|-NativeArray<EdgeMeshHeader>.GetHashCode
	|
	|-RVA: 0xF4DC34 Offset: 0xF4DC34 VA: 0xF4DC34
	|-NativeArray<HeightFieldHeader>.GetHashCode
	|
	|-RVA: 0xF4DD54 Offset: 0xF4DD54 VA: 0xF4DD54
	|-NativeArray<Triangle>.GetHashCode
	|
	|-RVA: 0xF4DE74 Offset: 0xF4DE74 VA: 0xF4DE74
	|-NativeArray<TriangleMeshHeader>.GetHashCode
	|
	|-RVA: 0xF4DF74 Offset: 0xF4DF74 VA: 0xF4DF74
	|-NativeArray<VInt4>.GetHashCode
	|
	|-RVA: 0xF4E088 Offset: 0xF4E088 VA: 0xF4E088
	|-NativeArray<Oni.Contact>.GetHashCode
	|
	|-RVA: 0xF4E180 Offset: 0xF4E180 VA: 0xF4E180
	|-NativeArray<byte>.GetHashCode
	|
	|-RVA: 0xF4E278 Offset: 0xF4E278 VA: 0xF4E278
	|-NativeArray<int>.GetHashCode
	|
	|-RVA: 0xF4E370 Offset: 0xF4E370 VA: 0xF4E370
	|-NativeArray<Int32Enum>.GetHashCode
	|
	|-RVA: 0xF4E468 Offset: 0xF4E468 VA: 0xF4E468
	|-NativeArray<IntPtr>.GetHashCode
	|
	|-RVA: 0xF4E560 Offset: 0xF4E560 VA: 0xF4E560
	|-NativeArray<float>.GetHashCode
	|
	|-RVA: 0xF4E674 Offset: 0xF4E674 VA: 0xF4E674
	|-NativeArray<LightDataGI>.GetHashCode
	|
	|-RVA: 0xF5C404 Offset: 0xF5C404 VA: 0xF5C404
	|-NativeArray<Plane>.GetHashCode
	|
	|-RVA: 0xF5C4D4 Offset: 0xF5C4D4 VA: 0xF5C4D4
	|-NativeArray<Quaternion>.GetHashCode
	|
	|-RVA: 0xF5C5AC Offset: 0xF5C5AC VA: 0xF5C5AC
	|-NativeArray<BatchVisibility>.GetHashCode
	|
	|-RVA: 0xF5C688 Offset: 0xF5C688 VA: 0xF5C688
	|-NativeArray<ShaderInput.LightData>.GetHashCode
	|
	|-RVA: 0xF5C764 Offset: 0xF5C764 VA: 0xF5C764
	|-NativeArray<ShaderInput.ShadowData>.GetHashCode
	|
	|-RVA: 0xF5C840 Offset: 0xF5C840 VA: 0xF5C840
	|-NativeArray<VisibleLight>.GetHashCode
	|
	|-RVA: 0xF5C908 Offset: 0xF5C908 VA: 0xF5C908
	|-NativeArray<Vector2>.GetHashCode
	|
	|-RVA: 0xF5C9E0 Offset: 0xF5C9E0 VA: 0xF5C9E0
	|-NativeArray<Vector3>.GetHashCode
	|
	|-RVA: 0xF5CAB0 Offset: 0xF5CAB0 VA: 0xF5CAB0
	|-NativeArray<Vector4>.GetHashCode
	*/
}

// Namespace: 
[ExcludeFromDocsAttribute] // RVA: 0xDACC54 Offset: 0xDACC54 VA: 0xDACC54
