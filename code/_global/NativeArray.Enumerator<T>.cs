// namespace: (global)
// kind: struct
// source: dump.cs lines 262804-263405

public struct NativeArray.Enumerator<T> : IEnumerator<T>, IEnumerator, IDisposable // TypeDefIndex: 3794
{
	// Fields
	private NativeArray<T> m_Array; // 0x0
	private int m_Index; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(ref NativeArray<T> array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4C30C Offset: 0xF4C30C VA: 0xF4C30C
	|-NativeArray.Enumerator<Aabb>..ctor
	|
	|-RVA: 0xF4C370 Offset: 0xF4C370 VA: 0xF4C370
	|-NativeArray.Enumerator<AffineTransform>..ctor
	|
	|-RVA: 0xF4C3E0 Offset: 0xF4C3E0 VA: 0xF4C3E0
	|-NativeArray.Enumerator<BIHNode>..ctor
	|
	|-RVA: 0xF4C450 Offset: 0xF4C450 VA: 0xF4C450
	|-NativeArray.Enumerator<CellSpan>..ctor
	|
	|-RVA: 0xF4C4B4 Offset: 0xF4C4B4 VA: 0xF4C4B4
	|-NativeArray.Enumerator<ColliderRigidbody>..ctor
	|
	|-RVA: 0xF4C518 Offset: 0xF4C518 VA: 0xF4C518
	|-NativeArray.Enumerator<ColliderShape>..ctor
	|
	|-RVA: 0xF4C584 Offset: 0xF4C584 VA: 0xF4C584
	|-NativeArray.Enumerator<CollisionMaterial>..ctor
	|
	|-RVA: 0xF4C5E8 Offset: 0xF4C5E8 VA: 0xF4C5E8
	|-NativeArray.Enumerator<DFNode>..ctor
	|
	|-RVA: 0xF4C654 Offset: 0xF4C654 VA: 0xF4C654
	|-NativeArray.Enumerator<DistanceFieldHeader>..ctor
	|
	|-RVA: 0xF4C6B0 Offset: 0xF4C6B0 VA: 0xF4C6B0
	|-NativeArray.Enumerator<Edge>..ctor
	|
	|-RVA: 0xF4C720 Offset: 0xF4C720 VA: 0xF4C720
	|-NativeArray.Enumerator<EdgeMeshHeader>..ctor
	|
	|-RVA: 0xF4C790 Offset: 0xF4C790 VA: 0xF4C790
	|-NativeArray.Enumerator<HeightFieldHeader>..ctor
	|
	|-RVA: 0xF4C7EC Offset: 0xF4C7EC VA: 0xF4C7EC
	|-NativeArray.Enumerator<Triangle>..ctor
	|
	|-RVA: 0xF4C85C Offset: 0xF4C85C VA: 0xF4C85C
	|-NativeArray.Enumerator<TriangleMeshHeader>..ctor
	|
	|-RVA: 0xF4C8CC Offset: 0xF4C8CC VA: 0xF4C8CC
	|-NativeArray.Enumerator<VInt4>..ctor
	|
	|-RVA: 0xF4C92C Offset: 0xF4C92C VA: 0xF4C92C
	|-NativeArray.Enumerator<Oni.Contact>..ctor
	|
	|-RVA: 0xF4C990 Offset: 0xF4C990 VA: 0xF4C990
	|-NativeArray.Enumerator<byte>..ctor
	|
	|-RVA: 0xF4C9EC Offset: 0xF4C9EC VA: 0xF4C9EC
	|-NativeArray.Enumerator<int>..ctor
	|
	|-RVA: 0xF4CA48 Offset: 0xF4CA48 VA: 0xF4CA48
	|-NativeArray.Enumerator<Int32Enum>..ctor
	|
	|-RVA: 0xF4CAA4 Offset: 0xF4CAA4 VA: 0xF4CAA4
	|-NativeArray.Enumerator<IntPtr>..ctor
	|
	|-RVA: 0xF4CB00 Offset: 0xF4CB00 VA: 0xF4CB00
	|-NativeArray.Enumerator<float>..ctor
	|
	|-RVA: 0xF4CB5C Offset: 0xF4CB5C VA: 0xF4CB5C
	|-NativeArray.Enumerator<LightDataGI>..ctor
	|
	|-RVA: 0xF4CBC4 Offset: 0xF4CBC4 VA: 0xF4CBC4
	|-NativeArray.Enumerator<Plane>..ctor
	|
	|-RVA: 0xF4CC28 Offset: 0xF4CC28 VA: 0xF4CC28
	|-NativeArray.Enumerator<Quaternion>..ctor
	|
	|-RVA: 0xF4CC8C Offset: 0xF4CC8C VA: 0xF4CC8C
	|-NativeArray.Enumerator<BatchVisibility>..ctor
	|
	|-RVA: 0xF4CCF4 Offset: 0xF4CCF4 VA: 0xF4CCF4
	|-NativeArray.Enumerator<ShaderInput.LightData>..ctor
	|
	|-RVA: 0xF4CD5C Offset: 0xF4CD5C VA: 0xF4CD5C
	|-NativeArray.Enumerator<ShaderInput.ShadowData>..ctor
	|
	|-RVA: 0xF4CDC4 Offset: 0xF4CDC4 VA: 0xF4CDC4
	|-NativeArray.Enumerator<VisibleLight>..ctor
	|
	|-RVA: 0xF4CE2C Offset: 0xF4CE2C VA: 0xF4CE2C
	|-NativeArray.Enumerator<Vector2>..ctor
	|
	|-RVA: 0xF4CE8C Offset: 0xF4CE8C VA: 0xF4CE8C
	|-NativeArray.Enumerator<Vector3>..ctor
	|
	|-RVA: 0xF4CEF4 Offset: 0xF4CEF4 VA: 0xF4CEF4
	|-NativeArray.Enumerator<Vector4>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4C320 Offset: 0xF4C320 VA: 0xF4C320
	|-NativeArray.Enumerator<Aabb>.Dispose
	|
	|-RVA: 0xF4C384 Offset: 0xF4C384 VA: 0xF4C384
	|-NativeArray.Enumerator<AffineTransform>.Dispose
	|
	|-RVA: 0xF4C3F4 Offset: 0xF4C3F4 VA: 0xF4C3F4
	|-NativeArray.Enumerator<BIHNode>.Dispose
	|
	|-RVA: 0xF4C464 Offset: 0xF4C464 VA: 0xF4C464
	|-NativeArray.Enumerator<CellSpan>.Dispose
	|
	|-RVA: 0xF4C4C8 Offset: 0xF4C4C8 VA: 0xF4C4C8
	|-NativeArray.Enumerator<ColliderRigidbody>.Dispose
	|
	|-RVA: 0xF4C52C Offset: 0xF4C52C VA: 0xF4C52C
	|-NativeArray.Enumerator<ColliderShape>.Dispose
	|
	|-RVA: 0xF4C598 Offset: 0xF4C598 VA: 0xF4C598
	|-NativeArray.Enumerator<CollisionMaterial>.Dispose
	|
	|-RVA: 0xF4C5FC Offset: 0xF4C5FC VA: 0xF4C5FC
	|-NativeArray.Enumerator<DFNode>.Dispose
	|
	|-RVA: 0xF4C668 Offset: 0xF4C668 VA: 0xF4C668
	|-NativeArray.Enumerator<DistanceFieldHeader>.Dispose
	|
	|-RVA: 0xF4C6C4 Offset: 0xF4C6C4 VA: 0xF4C6C4
	|-NativeArray.Enumerator<Edge>.Dispose
	|
	|-RVA: 0xF4C734 Offset: 0xF4C734 VA: 0xF4C734
	|-NativeArray.Enumerator<EdgeMeshHeader>.Dispose
	|
	|-RVA: 0xF4C7A4 Offset: 0xF4C7A4 VA: 0xF4C7A4
	|-NativeArray.Enumerator<HeightFieldHeader>.Dispose
	|
	|-RVA: 0xF4C800 Offset: 0xF4C800 VA: 0xF4C800
	|-NativeArray.Enumerator<Triangle>.Dispose
	|
	|-RVA: 0xF4C870 Offset: 0xF4C870 VA: 0xF4C870
	|-NativeArray.Enumerator<TriangleMeshHeader>.Dispose
	|
	|-RVA: 0xF4C8E0 Offset: 0xF4C8E0 VA: 0xF4C8E0
	|-NativeArray.Enumerator<VInt4>.Dispose
	|
	|-RVA: 0xF4C940 Offset: 0xF4C940 VA: 0xF4C940
	|-NativeArray.Enumerator<Oni.Contact>.Dispose
	|
	|-RVA: 0xF4C9A4 Offset: 0xF4C9A4 VA: 0xF4C9A4
	|-NativeArray.Enumerator<byte>.Dispose
	|
	|-RVA: 0xF4CA00 Offset: 0xF4CA00 VA: 0xF4CA00
	|-NativeArray.Enumerator<int>.Dispose
	|
	|-RVA: 0xF4CA5C Offset: 0xF4CA5C VA: 0xF4CA5C
	|-NativeArray.Enumerator<Int32Enum>.Dispose
	|
	|-RVA: 0xF4CAB8 Offset: 0xF4CAB8 VA: 0xF4CAB8
	|-NativeArray.Enumerator<IntPtr>.Dispose
	|
	|-RVA: 0xF4CB14 Offset: 0xF4CB14 VA: 0xF4CB14
	|-NativeArray.Enumerator<float>.Dispose
	|
	|-RVA: 0xF4CB70 Offset: 0xF4CB70 VA: 0xF4CB70
	|-NativeArray.Enumerator<LightDataGI>.Dispose
	|
	|-RVA: 0xF4CBD8 Offset: 0xF4CBD8 VA: 0xF4CBD8
	|-NativeArray.Enumerator<Plane>.Dispose
	|
	|-RVA: 0xF4CC3C Offset: 0xF4CC3C VA: 0xF4CC3C
	|-NativeArray.Enumerator<Quaternion>.Dispose
	|
	|-RVA: 0xF4CCA0 Offset: 0xF4CCA0 VA: 0xF4CCA0
	|-NativeArray.Enumerator<BatchVisibility>.Dispose
	|
	|-RVA: 0xF4CD08 Offset: 0xF4CD08 VA: 0xF4CD08
	|-NativeArray.Enumerator<ShaderInput.LightData>.Dispose
	|
	|-RVA: 0xF4CD70 Offset: 0xF4CD70 VA: 0xF4CD70
	|-NativeArray.Enumerator<ShaderInput.ShadowData>.Dispose
	|
	|-RVA: 0xF4CDD8 Offset: 0xF4CDD8 VA: 0xF4CDD8
	|-NativeArray.Enumerator<VisibleLight>.Dispose
	|
	|-RVA: 0xF4CE40 Offset: 0xF4CE40 VA: 0xF4CE40
	|-NativeArray.Enumerator<Vector2>.Dispose
	|
	|-RVA: 0xF4CEA0 Offset: 0xF4CEA0 VA: 0xF4CEA0
	|-NativeArray.Enumerator<Vector3>.Dispose
	|
	|-RVA: 0xF4CF08 Offset: 0xF4CF08 VA: 0xF4CF08
	|-NativeArray.Enumerator<Vector4>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4C324 Offset: 0xF4C324 VA: 0xF4C324
	|-NativeArray.Enumerator<Aabb>.MoveNext
	|
	|-RVA: 0xF4C388 Offset: 0xF4C388 VA: 0xF4C388
	|-NativeArray.Enumerator<AffineTransform>.MoveNext
	|
	|-RVA: 0xF4C3F8 Offset: 0xF4C3F8 VA: 0xF4C3F8
	|-NativeArray.Enumerator<BIHNode>.MoveNext
	|
	|-RVA: 0xF4C468 Offset: 0xF4C468 VA: 0xF4C468
	|-NativeArray.Enumerator<CellSpan>.MoveNext
	|
	|-RVA: 0xF4C4CC Offset: 0xF4C4CC VA: 0xF4C4CC
	|-NativeArray.Enumerator<ColliderRigidbody>.MoveNext
	|
	|-RVA: 0xF4C530 Offset: 0xF4C530 VA: 0xF4C530
	|-NativeArray.Enumerator<ColliderShape>.MoveNext
	|
	|-RVA: 0xF4C59C Offset: 0xF4C59C VA: 0xF4C59C
	|-NativeArray.Enumerator<CollisionMaterial>.MoveNext
	|
	|-RVA: 0xF4C600 Offset: 0xF4C600 VA: 0xF4C600
	|-NativeArray.Enumerator<DFNode>.MoveNext
	|
	|-RVA: 0xF4C66C Offset: 0xF4C66C VA: 0xF4C66C
	|-NativeArray.Enumerator<DistanceFieldHeader>.MoveNext
	|
	|-RVA: 0xF4C6C8 Offset: 0xF4C6C8 VA: 0xF4C6C8
	|-NativeArray.Enumerator<Edge>.MoveNext
	|
	|-RVA: 0xF4C738 Offset: 0xF4C738 VA: 0xF4C738
	|-NativeArray.Enumerator<EdgeMeshHeader>.MoveNext
	|
	|-RVA: 0xF4C7A8 Offset: 0xF4C7A8 VA: 0xF4C7A8
	|-NativeArray.Enumerator<HeightFieldHeader>.MoveNext
	|
	|-RVA: 0xF4C804 Offset: 0xF4C804 VA: 0xF4C804
	|-NativeArray.Enumerator<Triangle>.MoveNext
	|
	|-RVA: 0xF4C874 Offset: 0xF4C874 VA: 0xF4C874
	|-NativeArray.Enumerator<TriangleMeshHeader>.MoveNext
	|
	|-RVA: 0xF4C8E4 Offset: 0xF4C8E4 VA: 0xF4C8E4
	|-NativeArray.Enumerator<VInt4>.MoveNext
	|
	|-RVA: 0xF4C944 Offset: 0xF4C944 VA: 0xF4C944
	|-NativeArray.Enumerator<Oni.Contact>.MoveNext
	|
	|-RVA: 0xF4C9A8 Offset: 0xF4C9A8 VA: 0xF4C9A8
	|-NativeArray.Enumerator<byte>.MoveNext
	|
	|-RVA: 0xF4CA04 Offset: 0xF4CA04 VA: 0xF4CA04
	|-NativeArray.Enumerator<int>.MoveNext
	|
	|-RVA: 0xF4CA60 Offset: 0xF4CA60 VA: 0xF4CA60
	|-NativeArray.Enumerator<Int32Enum>.MoveNext
	|
	|-RVA: 0xF4CABC Offset: 0xF4CABC VA: 0xF4CABC
	|-NativeArray.Enumerator<IntPtr>.MoveNext
	|
	|-RVA: 0xF4CB18 Offset: 0xF4CB18 VA: 0xF4CB18
	|-NativeArray.Enumerator<float>.MoveNext
	|
	|-RVA: 0xF4CB74 Offset: 0xF4CB74 VA: 0xF4CB74
	|-NativeArray.Enumerator<LightDataGI>.MoveNext
	|
	|-RVA: 0xF4CBDC Offset: 0xF4CBDC VA: 0xF4CBDC
	|-NativeArray.Enumerator<Plane>.MoveNext
	|
	|-RVA: 0xF4CC40 Offset: 0xF4CC40 VA: 0xF4CC40
	|-NativeArray.Enumerator<Quaternion>.MoveNext
	|
	|-RVA: 0xF4CCA4 Offset: 0xF4CCA4 VA: 0xF4CCA4
	|-NativeArray.Enumerator<BatchVisibility>.MoveNext
	|
	|-RVA: 0xF4CD0C Offset: 0xF4CD0C VA: 0xF4CD0C
	|-NativeArray.Enumerator<ShaderInput.LightData>.MoveNext
	|
	|-RVA: 0xF4CD74 Offset: 0xF4CD74 VA: 0xF4CD74
	|-NativeArray.Enumerator<ShaderInput.ShadowData>.MoveNext
	|
	|-RVA: 0xF4CDDC Offset: 0xF4CDDC VA: 0xF4CDDC
	|-NativeArray.Enumerator<VisibleLight>.MoveNext
	|
	|-RVA: 0xF4CE44 Offset: 0xF4CE44 VA: 0xF4CE44
	|-NativeArray.Enumerator<Vector2>.MoveNext
	|
	|-RVA: 0xF4CEA4 Offset: 0xF4CEA4 VA: 0xF4CEA4
	|-NativeArray.Enumerator<Vector3>.MoveNext
	|
	|-RVA: 0xF4CF0C Offset: 0xF4CF0C VA: 0xF4CF0C
	|-NativeArray.Enumerator<Vector4>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4C344 Offset: 0xF4C344 VA: 0xF4C344
	|-NativeArray.Enumerator<Aabb>.Reset
	|
	|-RVA: 0xF4C3A8 Offset: 0xF4C3A8 VA: 0xF4C3A8
	|-NativeArray.Enumerator<AffineTransform>.Reset
	|
	|-RVA: 0xF4C418 Offset: 0xF4C418 VA: 0xF4C418
	|-NativeArray.Enumerator<BIHNode>.Reset
	|
	|-RVA: 0xF4C488 Offset: 0xF4C488 VA: 0xF4C488
	|-NativeArray.Enumerator<CellSpan>.Reset
	|
	|-RVA: 0xF4C4EC Offset: 0xF4C4EC VA: 0xF4C4EC
	|-NativeArray.Enumerator<ColliderRigidbody>.Reset
	|
	|-RVA: 0xF4C550 Offset: 0xF4C550 VA: 0xF4C550
	|-NativeArray.Enumerator<ColliderShape>.Reset
	|
	|-RVA: 0xF4C5BC Offset: 0xF4C5BC VA: 0xF4C5BC
	|-NativeArray.Enumerator<CollisionMaterial>.Reset
	|
	|-RVA: 0xF4C620 Offset: 0xF4C620 VA: 0xF4C620
	|-NativeArray.Enumerator<DFNode>.Reset
	|
	|-RVA: 0xF4C68C Offset: 0xF4C68C VA: 0xF4C68C
	|-NativeArray.Enumerator<DistanceFieldHeader>.Reset
	|
	|-RVA: 0xF4C6E8 Offset: 0xF4C6E8 VA: 0xF4C6E8
	|-NativeArray.Enumerator<Edge>.Reset
	|
	|-RVA: 0xF4C758 Offset: 0xF4C758 VA: 0xF4C758
	|-NativeArray.Enumerator<EdgeMeshHeader>.Reset
	|
	|-RVA: 0xF4C7C8 Offset: 0xF4C7C8 VA: 0xF4C7C8
	|-NativeArray.Enumerator<HeightFieldHeader>.Reset
	|
	|-RVA: 0xF4C824 Offset: 0xF4C824 VA: 0xF4C824
	|-NativeArray.Enumerator<Triangle>.Reset
	|
	|-RVA: 0xF4C894 Offset: 0xF4C894 VA: 0xF4C894
	|-NativeArray.Enumerator<TriangleMeshHeader>.Reset
	|
	|-RVA: 0xF4C904 Offset: 0xF4C904 VA: 0xF4C904
	|-NativeArray.Enumerator<VInt4>.Reset
	|
	|-RVA: 0xF4C964 Offset: 0xF4C964 VA: 0xF4C964
	|-NativeArray.Enumerator<Oni.Contact>.Reset
	|
	|-RVA: 0xF4C9C8 Offset: 0xF4C9C8 VA: 0xF4C9C8
	|-NativeArray.Enumerator<byte>.Reset
	|
	|-RVA: 0xF4CA24 Offset: 0xF4CA24 VA: 0xF4CA24
	|-NativeArray.Enumerator<int>.Reset
	|
	|-RVA: 0xF4CA80 Offset: 0xF4CA80 VA: 0xF4CA80
	|-NativeArray.Enumerator<Int32Enum>.Reset
	|
	|-RVA: 0xF4CADC Offset: 0xF4CADC VA: 0xF4CADC
	|-NativeArray.Enumerator<IntPtr>.Reset
	|
	|-RVA: 0xF4CB38 Offset: 0xF4CB38 VA: 0xF4CB38
	|-NativeArray.Enumerator<float>.Reset
	|
	|-RVA: 0xF4CB94 Offset: 0xF4CB94 VA: 0xF4CB94
	|-NativeArray.Enumerator<LightDataGI>.Reset
	|
	|-RVA: 0xF4CBFC Offset: 0xF4CBFC VA: 0xF4CBFC
	|-NativeArray.Enumerator<Plane>.Reset
	|
	|-RVA: 0xF4CC60 Offset: 0xF4CC60 VA: 0xF4CC60
	|-NativeArray.Enumerator<Quaternion>.Reset
	|
	|-RVA: 0xF4CCC4 Offset: 0xF4CCC4 VA: 0xF4CCC4
	|-NativeArray.Enumerator<BatchVisibility>.Reset
	|
	|-RVA: 0xF4CD2C Offset: 0xF4CD2C VA: 0xF4CD2C
	|-NativeArray.Enumerator<ShaderInput.LightData>.Reset
	|
	|-RVA: 0xF4CD94 Offset: 0xF4CD94 VA: 0xF4CD94
	|-NativeArray.Enumerator<ShaderInput.ShadowData>.Reset
	|
	|-RVA: 0xF4CDFC Offset: 0xF4CDFC VA: 0xF4CDFC
	|-NativeArray.Enumerator<VisibleLight>.Reset
	|
	|-RVA: 0xF4CE64 Offset: 0xF4CE64 VA: 0xF4CE64
	|-NativeArray.Enumerator<Vector2>.Reset
	|
	|-RVA: 0xF4CEC4 Offset: 0xF4CEC4 VA: 0xF4CEC4
	|-NativeArray.Enumerator<Vector3>.Reset
	|
	|-RVA: 0xF4CF2C Offset: 0xF4CF2C VA: 0xF4CF2C
	|-NativeArray.Enumerator<Vector4>.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4C350 Offset: 0xF4C350 VA: 0xF4C350
	|-NativeArray.Enumerator<Aabb>.get_Current
	|
	|-RVA: 0xF4C3B4 Offset: 0xF4C3B4 VA: 0xF4C3B4
	|-NativeArray.Enumerator<AffineTransform>.get_Current
	|
	|-RVA: 0xF4C424 Offset: 0xF4C424 VA: 0xF4C424
	|-NativeArray.Enumerator<BIHNode>.get_Current
	|
	|-RVA: 0xF4C494 Offset: 0xF4C494 VA: 0xF4C494
	|-NativeArray.Enumerator<CellSpan>.get_Current
	|
	|-RVA: 0xF4C4F8 Offset: 0xF4C4F8 VA: 0xF4C4F8
	|-NativeArray.Enumerator<ColliderRigidbody>.get_Current
	|
	|-RVA: 0xF4C55C Offset: 0xF4C55C VA: 0xF4C55C
	|-NativeArray.Enumerator<ColliderShape>.get_Current
	|
	|-RVA: 0xF4C5C8 Offset: 0xF4C5C8 VA: 0xF4C5C8
	|-NativeArray.Enumerator<CollisionMaterial>.get_Current
	|
	|-RVA: 0xF4C62C Offset: 0xF4C62C VA: 0xF4C62C
	|-NativeArray.Enumerator<DFNode>.get_Current
	|
	|-RVA: 0xF4C698 Offset: 0xF4C698 VA: 0xF4C698
	|-NativeArray.Enumerator<DistanceFieldHeader>.get_Current
	|
	|-RVA: 0xF4C6F4 Offset: 0xF4C6F4 VA: 0xF4C6F4
	|-NativeArray.Enumerator<Edge>.get_Current
	|
	|-RVA: 0xF4C764 Offset: 0xF4C764 VA: 0xF4C764
	|-NativeArray.Enumerator<EdgeMeshHeader>.get_Current
	|
	|-RVA: 0xF4C7D4 Offset: 0xF4C7D4 VA: 0xF4C7D4
	|-NativeArray.Enumerator<HeightFieldHeader>.get_Current
	|
	|-RVA: 0xF4C830 Offset: 0xF4C830 VA: 0xF4C830
	|-NativeArray.Enumerator<Triangle>.get_Current
	|
	|-RVA: 0xF4C8A0 Offset: 0xF4C8A0 VA: 0xF4C8A0
	|-NativeArray.Enumerator<TriangleMeshHeader>.get_Current
	|
	|-RVA: 0xF4C910 Offset: 0xF4C910 VA: 0xF4C910
	|-NativeArray.Enumerator<VInt4>.get_Current
	|
	|-RVA: 0xF4C970 Offset: 0xF4C970 VA: 0xF4C970
	|-NativeArray.Enumerator<Oni.Contact>.get_Current
	|
	|-RVA: 0xF4C9D4 Offset: 0xF4C9D4 VA: 0xF4C9D4
	|-NativeArray.Enumerator<byte>.get_Current
	|
	|-RVA: 0xF4CA30 Offset: 0xF4CA30 VA: 0xF4CA30
	|-NativeArray.Enumerator<int>.get_Current
	|
	|-RVA: 0xF4CA8C Offset: 0xF4CA8C VA: 0xF4CA8C
	|-NativeArray.Enumerator<Int32Enum>.get_Current
	|
	|-RVA: 0xF4CAE8 Offset: 0xF4CAE8 VA: 0xF4CAE8
	|-NativeArray.Enumerator<IntPtr>.get_Current
	|
	|-RVA: 0xF4CB44 Offset: 0xF4CB44 VA: 0xF4CB44
	|-NativeArray.Enumerator<float>.get_Current
	|
	|-RVA: 0xF4CBA0 Offset: 0xF4CBA0 VA: 0xF4CBA0
	|-NativeArray.Enumerator<LightDataGI>.get_Current
	|
	|-RVA: 0xF4CC08 Offset: 0xF4CC08 VA: 0xF4CC08
	|-NativeArray.Enumerator<Plane>.get_Current
	|
	|-RVA: 0xF4CC6C Offset: 0xF4CC6C VA: 0xF4CC6C
	|-NativeArray.Enumerator<Quaternion>.get_Current
	|
	|-RVA: 0xF4CCD0 Offset: 0xF4CCD0 VA: 0xF4CCD0
	|-NativeArray.Enumerator<BatchVisibility>.get_Current
	|
	|-RVA: 0xF4CD38 Offset: 0xF4CD38 VA: 0xF4CD38
	|-NativeArray.Enumerator<ShaderInput.LightData>.get_Current
	|
	|-RVA: 0xF4CDA0 Offset: 0xF4CDA0 VA: 0xF4CDA0
	|-NativeArray.Enumerator<ShaderInput.ShadowData>.get_Current
	|
	|-RVA: 0xF4CE08 Offset: 0xF4CE08 VA: 0xF4CE08
	|-NativeArray.Enumerator<VisibleLight>.get_Current
	|
	|-RVA: 0xF4CE70 Offset: 0xF4CE70 VA: 0xF4CE70
	|-NativeArray.Enumerator<Vector2>.get_Current
	|
	|-RVA: 0xF4CED0 Offset: 0xF4CED0 VA: 0xF4CED0
	|-NativeArray.Enumerator<Vector3>.get_Current
	|
	|-RVA: 0xF4CF38 Offset: 0xF4CF38 VA: 0xF4CF38
	|-NativeArray.Enumerator<Vector4>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4C368 Offset: 0xF4C368 VA: 0xF4C368
	|-NativeArray.Enumerator<Aabb>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C3D8 Offset: 0xF4C3D8 VA: 0xF4C3D8
	|-NativeArray.Enumerator<AffineTransform>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C448 Offset: 0xF4C448 VA: 0xF4C448
	|-NativeArray.Enumerator<BIHNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C4AC Offset: 0xF4C4AC VA: 0xF4C4AC
	|-NativeArray.Enumerator<CellSpan>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C510 Offset: 0xF4C510 VA: 0xF4C510
	|-NativeArray.Enumerator<ColliderRigidbody>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C57C Offset: 0xF4C57C VA: 0xF4C57C
	|-NativeArray.Enumerator<ColliderShape>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C5E0 Offset: 0xF4C5E0 VA: 0xF4C5E0
	|-NativeArray.Enumerator<CollisionMaterial>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C64C Offset: 0xF4C64C VA: 0xF4C64C
	|-NativeArray.Enumerator<DFNode>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C6A8 Offset: 0xF4C6A8 VA: 0xF4C6A8
	|-NativeArray.Enumerator<DistanceFieldHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C718 Offset: 0xF4C718 VA: 0xF4C718
	|-NativeArray.Enumerator<Edge>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C788 Offset: 0xF4C788 VA: 0xF4C788
	|-NativeArray.Enumerator<EdgeMeshHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C7E4 Offset: 0xF4C7E4 VA: 0xF4C7E4
	|-NativeArray.Enumerator<HeightFieldHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C854 Offset: 0xF4C854 VA: 0xF4C854
	|-NativeArray.Enumerator<Triangle>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C8C4 Offset: 0xF4C8C4 VA: 0xF4C8C4
	|-NativeArray.Enumerator<TriangleMeshHeader>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C924 Offset: 0xF4C924 VA: 0xF4C924
	|-NativeArray.Enumerator<VInt4>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C988 Offset: 0xF4C988 VA: 0xF4C988
	|-NativeArray.Enumerator<Oni.Contact>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4C9E4 Offset: 0xF4C9E4 VA: 0xF4C9E4
	|-NativeArray.Enumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CA40 Offset: 0xF4CA40 VA: 0xF4CA40
	|-NativeArray.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CA9C Offset: 0xF4CA9C VA: 0xF4CA9C
	|-NativeArray.Enumerator<Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CAF8 Offset: 0xF4CAF8 VA: 0xF4CAF8
	|-NativeArray.Enumerator<IntPtr>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CB54 Offset: 0xF4CB54 VA: 0xF4CB54
	|-NativeArray.Enumerator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CBBC Offset: 0xF4CBBC VA: 0xF4CBBC
	|-NativeArray.Enumerator<LightDataGI>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CC20 Offset: 0xF4CC20 VA: 0xF4CC20
	|-NativeArray.Enumerator<Plane>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CC84 Offset: 0xF4CC84 VA: 0xF4CC84
	|-NativeArray.Enumerator<Quaternion>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CCEC Offset: 0xF4CCEC VA: 0xF4CCEC
	|-NativeArray.Enumerator<BatchVisibility>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CD54 Offset: 0xF4CD54 VA: 0xF4CD54
	|-NativeArray.Enumerator<ShaderInput.LightData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CDBC Offset: 0xF4CDBC VA: 0xF4CDBC
	|-NativeArray.Enumerator<ShaderInput.ShadowData>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CE24 Offset: 0xF4CE24 VA: 0xF4CE24
	|-NativeArray.Enumerator<VisibleLight>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CE84 Offset: 0xF4CE84 VA: 0xF4CE84
	|-NativeArray.Enumerator<Vector2>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CEEC Offset: 0xF4CEEC VA: 0xF4CEEC
	|-NativeArray.Enumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF4CF50 Offset: 0xF4CF50 VA: 0xF4CF50
	|-NativeArray.Enumerator<Vector4>.System.Collections.IEnumerator.get_Current
	*/
}

// Namespace: Unity.Collections
