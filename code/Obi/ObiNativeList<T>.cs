// namespace: Obi
// kind: class
// source: dump.cs lines 408848-410944

public abstract class ObiNativeList<T> : IDisposable, ISerializationCallbackReceiver // TypeDefIndex: 7591
{
	// Fields
	public T[] serializedContents; // 0x0
	protected void* m_AlignedPtr; // 0x0
	protected int m_Stride; // 0x0
	protected int m_Capacity; // 0x0
	protected int m_Count; // 0x0
	protected bool m_AsNativeArray; // 0x0
	protected ComputeBuffer m_ComputeBuffer; // 0x0

	// Properties
	public int count { get; set; }
	public int capacity { get; set; }
	public bool isCreated { get; }
	public T Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void set_count(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E15FC Offset: 0x28E15FC VA: 0x28E15FC
	|-ObiNativeList<Aabb>.set_count
	|
	|-RVA: 0x28E2930 Offset: 0x28E2930 VA: 0x28E2930
	|-ObiNativeList<AffineTransform>.set_count
	|
	|-RVA: 0x28E3CEC Offset: 0x28E3CEC VA: 0x28E3CEC
	|-ObiNativeList<BIHNode>.set_count
	|
	|-RVA: 0x28E5098 Offset: 0x28E5098 VA: 0x28E5098
	|-ObiNativeList<CellSpan>.set_count
	|
	|-RVA: 0x28E63CC Offset: 0x28E63CC VA: 0x28E63CC
	|-ObiNativeList<ColliderRigidbody>.set_count
	|
	|-RVA: 0x28E77F4 Offset: 0x28E77F4 VA: 0x28E77F4
	|-ObiNativeList<ColliderShape>.set_count
	|
	|-RVA: 0x28E8BB0 Offset: 0x28E8BB0 VA: 0x28E8BB0
	|-ObiNativeList<CollisionMaterial>.set_count
	|
	|-RVA: 0x28E9EE4 Offset: 0x28E9EE4 VA: 0x28E9EE4
	|-ObiNativeList<DFNode>.set_count
	|
	|-RVA: 0x28EB2A0 Offset: 0x28EB2A0 VA: 0x28EB2A0
	|-ObiNativeList<DistanceFieldHeader>.set_count
	|
	|-RVA: 0x28EC4E0 Offset: 0x28EC4E0 VA: 0x28EC4E0
	|-ObiNativeList<Edge>.set_count
	|
	|-RVA: 0x28ED8B4 Offset: 0x28ED8B4 VA: 0x28ED8B4
	|-ObiNativeList<EdgeMeshHeader>.set_count
	|
	|-RVA: 0x28EEC60 Offset: 0x28EEC60 VA: 0x28EEC60
	|-ObiNativeList<HeightFieldHeader>.set_count
	|
	|-RVA: 0x28EFEA0 Offset: 0x28EFEA0 VA: 0x28EFEA0
	|-ObiNativeList<Triangle>.set_count
	|
	|-RVA: 0x28F1268 Offset: 0x28F1268 VA: 0x28F1268
	|-ObiNativeList<TriangleMeshHeader>.set_count
	|
	|-RVA: 0x28F2614 Offset: 0x28F2614 VA: 0x28F2614
	|-ObiNativeList<VInt4>.set_count
	|
	|-RVA: 0x28F3888 Offset: 0x28F3888 VA: 0x28F3888
	|-ObiNativeList<Oni.Contact>.set_count
	|
	|-RVA: 0x28F4CB0 Offset: 0x28F4CB0 VA: 0x28F4CB0
	|-ObiNativeList<int>.set_count
	|
	|-RVA: 0x28F5EA4 Offset: 0x28F5EA4 VA: 0x28F5EA4
	|-ObiNativeList<IntPtr>.set_count
	|
	|-RVA: 0x25C94AC Offset: 0x25C94AC VA: 0x25C94AC
	|-ObiNativeList<float>.set_count
	|
	|-RVA: 0x25CA68C Offset: 0x25CA68C VA: 0x25CA68C
	|-ObiNativeList<Quaternion>.set_count
	|
	|-RVA: 0x25CB8D4 Offset: 0x25CB8D4 VA: 0x25CB8D4
	|-ObiNativeList<Vector2>.set_count
	|
	|-RVA: 0x25CCACC Offset: 0x25CCACC VA: 0x25CCACC
	|-ObiNativeList<Vector3>.set_count
	|
	|-RVA: 0x25CDD00 Offset: 0x25CDD00 VA: 0x25CDD00
	|-ObiNativeList<Vector4>.set_count
	*/

	// RVA: -1 Offset: -1
	public int get_count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E16A8 Offset: 0x28E16A8 VA: 0x28E16A8
	|-ObiNativeList<Aabb>.get_count
	|
	|-RVA: 0x28E29DC Offset: 0x28E29DC VA: 0x28E29DC
	|-ObiNativeList<AffineTransform>.get_count
	|
	|-RVA: 0x28E3D98 Offset: 0x28E3D98 VA: 0x28E3D98
	|-ObiNativeList<BIHNode>.get_count
	|
	|-RVA: 0x28E5144 Offset: 0x28E5144 VA: 0x28E5144
	|-ObiNativeList<CellSpan>.get_count
	|
	|-RVA: 0x28E6478 Offset: 0x28E6478 VA: 0x28E6478
	|-ObiNativeList<ColliderRigidbody>.get_count
	|
	|-RVA: 0x28E78A0 Offset: 0x28E78A0 VA: 0x28E78A0
	|-ObiNativeList<ColliderShape>.get_count
	|
	|-RVA: 0x28E8C5C Offset: 0x28E8C5C VA: 0x28E8C5C
	|-ObiNativeList<CollisionMaterial>.get_count
	|
	|-RVA: 0x28E9F90 Offset: 0x28E9F90 VA: 0x28E9F90
	|-ObiNativeList<DFNode>.get_count
	|
	|-RVA: 0x28EB34C Offset: 0x28EB34C VA: 0x28EB34C
	|-ObiNativeList<DistanceFieldHeader>.get_count
	|
	|-RVA: 0x28EC58C Offset: 0x28EC58C VA: 0x28EC58C
	|-ObiNativeList<Edge>.get_count
	|
	|-RVA: 0x28ED960 Offset: 0x28ED960 VA: 0x28ED960
	|-ObiNativeList<EdgeMeshHeader>.get_count
	|
	|-RVA: 0x28EED0C Offset: 0x28EED0C VA: 0x28EED0C
	|-ObiNativeList<HeightFieldHeader>.get_count
	|
	|-RVA: 0x28EFF4C Offset: 0x28EFF4C VA: 0x28EFF4C
	|-ObiNativeList<Triangle>.get_count
	|
	|-RVA: 0x28F1314 Offset: 0x28F1314 VA: 0x28F1314
	|-ObiNativeList<TriangleMeshHeader>.get_count
	|
	|-RVA: 0x28F26C0 Offset: 0x28F26C0 VA: 0x28F26C0
	|-ObiNativeList<VInt4>.get_count
	|
	|-RVA: 0x28F3934 Offset: 0x28F3934 VA: 0x28F3934
	|-ObiNativeList<Oni.Contact>.get_count
	|
	|-RVA: 0x28F4D5C Offset: 0x28F4D5C VA: 0x28F4D5C
	|-ObiNativeList<int>.get_count
	|
	|-RVA: 0x28F5F50 Offset: 0x28F5F50 VA: 0x28F5F50
	|-ObiNativeList<IntPtr>.get_count
	|
	|-RVA: 0x25C9558 Offset: 0x25C9558 VA: 0x25C9558
	|-ObiNativeList<float>.get_count
	|
	|-RVA: 0x25CA738 Offset: 0x25CA738 VA: 0x25CA738
	|-ObiNativeList<Quaternion>.get_count
	|
	|-RVA: 0x25CB980 Offset: 0x25CB980 VA: 0x25CB980
	|-ObiNativeList<Vector2>.get_count
	|
	|-RVA: 0x25CCB78 Offset: 0x25CCB78 VA: 0x25CCB78
	|-ObiNativeList<Vector3>.get_count
	|
	|-RVA: 0x25CDDAC Offset: 0x25CDDAC VA: 0x25CDDAC
	|-ObiNativeList<Vector4>.get_count
	*/

	// RVA: -1 Offset: -1
	public void set_capacity(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E16B0 Offset: 0x28E16B0 VA: 0x28E16B0
	|-ObiNativeList<Aabb>.set_capacity
	|
	|-RVA: 0x28E29E4 Offset: 0x28E29E4 VA: 0x28E29E4
	|-ObiNativeList<AffineTransform>.set_capacity
	|
	|-RVA: 0x28E3DA0 Offset: 0x28E3DA0 VA: 0x28E3DA0
	|-ObiNativeList<BIHNode>.set_capacity
	|
	|-RVA: 0x28E514C Offset: 0x28E514C VA: 0x28E514C
	|-ObiNativeList<CellSpan>.set_capacity
	|
	|-RVA: 0x28E6480 Offset: 0x28E6480 VA: 0x28E6480
	|-ObiNativeList<ColliderRigidbody>.set_capacity
	|
	|-RVA: 0x28E78A8 Offset: 0x28E78A8 VA: 0x28E78A8
	|-ObiNativeList<ColliderShape>.set_capacity
	|
	|-RVA: 0x28E8C64 Offset: 0x28E8C64 VA: 0x28E8C64
	|-ObiNativeList<CollisionMaterial>.set_capacity
	|
	|-RVA: 0x28E9F98 Offset: 0x28E9F98 VA: 0x28E9F98
	|-ObiNativeList<DFNode>.set_capacity
	|
	|-RVA: 0x28EB354 Offset: 0x28EB354 VA: 0x28EB354
	|-ObiNativeList<DistanceFieldHeader>.set_capacity
	|
	|-RVA: 0x28EC594 Offset: 0x28EC594 VA: 0x28EC594
	|-ObiNativeList<Edge>.set_capacity
	|
	|-RVA: 0x28ED968 Offset: 0x28ED968 VA: 0x28ED968
	|-ObiNativeList<EdgeMeshHeader>.set_capacity
	|
	|-RVA: 0x28EED14 Offset: 0x28EED14 VA: 0x28EED14
	|-ObiNativeList<HeightFieldHeader>.set_capacity
	|
	|-RVA: 0x28EFF54 Offset: 0x28EFF54 VA: 0x28EFF54
	|-ObiNativeList<Triangle>.set_capacity
	|
	|-RVA: 0x28F131C Offset: 0x28F131C VA: 0x28F131C
	|-ObiNativeList<TriangleMeshHeader>.set_capacity
	|
	|-RVA: 0x28F26C8 Offset: 0x28F26C8 VA: 0x28F26C8
	|-ObiNativeList<VInt4>.set_capacity
	|
	|-RVA: 0x28F393C Offset: 0x28F393C VA: 0x28F393C
	|-ObiNativeList<Oni.Contact>.set_capacity
	|
	|-RVA: 0x28F4D64 Offset: 0x28F4D64 VA: 0x28F4D64
	|-ObiNativeList<int>.set_capacity
	|
	|-RVA: 0x28F5F58 Offset: 0x28F5F58 VA: 0x28F5F58
	|-ObiNativeList<IntPtr>.set_capacity
	|
	|-RVA: 0x25C9560 Offset: 0x25C9560 VA: 0x25C9560
	|-ObiNativeList<float>.set_capacity
	|
	|-RVA: 0x25CA740 Offset: 0x25CA740 VA: 0x25CA740
	|-ObiNativeList<Quaternion>.set_capacity
	|
	|-RVA: 0x25CB988 Offset: 0x25CB988 VA: 0x25CB988
	|-ObiNativeList<Vector2>.set_capacity
	|
	|-RVA: 0x25CCB80 Offset: 0x25CCB80 VA: 0x25CCB80
	|-ObiNativeList<Vector3>.set_capacity
	|
	|-RVA: 0x25CDDB4 Offset: 0x25CDDB4 VA: 0x25CDDB4
	|-ObiNativeList<Vector4>.set_capacity
	*/

	// RVA: -1 Offset: -1
	public int get_capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E16D8 Offset: 0x28E16D8 VA: 0x28E16D8
	|-ObiNativeList<Aabb>.get_capacity
	|
	|-RVA: 0x28E2A0C Offset: 0x28E2A0C VA: 0x28E2A0C
	|-ObiNativeList<AffineTransform>.get_capacity
	|
	|-RVA: 0x28E3DC8 Offset: 0x28E3DC8 VA: 0x28E3DC8
	|-ObiNativeList<BIHNode>.get_capacity
	|
	|-RVA: 0x28E5174 Offset: 0x28E5174 VA: 0x28E5174
	|-ObiNativeList<CellSpan>.get_capacity
	|
	|-RVA: 0x28E64A8 Offset: 0x28E64A8 VA: 0x28E64A8
	|-ObiNativeList<ColliderRigidbody>.get_capacity
	|
	|-RVA: 0x28E78D0 Offset: 0x28E78D0 VA: 0x28E78D0
	|-ObiNativeList<ColliderShape>.get_capacity
	|
	|-RVA: 0x28E8C8C Offset: 0x28E8C8C VA: 0x28E8C8C
	|-ObiNativeList<CollisionMaterial>.get_capacity
	|
	|-RVA: 0x28E9FC0 Offset: 0x28E9FC0 VA: 0x28E9FC0
	|-ObiNativeList<DFNode>.get_capacity
	|
	|-RVA: 0x28EB37C Offset: 0x28EB37C VA: 0x28EB37C
	|-ObiNativeList<DistanceFieldHeader>.get_capacity
	|
	|-RVA: 0x28EC5BC Offset: 0x28EC5BC VA: 0x28EC5BC
	|-ObiNativeList<Edge>.get_capacity
	|
	|-RVA: 0x28ED990 Offset: 0x28ED990 VA: 0x28ED990
	|-ObiNativeList<EdgeMeshHeader>.get_capacity
	|
	|-RVA: 0x28EED3C Offset: 0x28EED3C VA: 0x28EED3C
	|-ObiNativeList<HeightFieldHeader>.get_capacity
	|
	|-RVA: 0x28EFF7C Offset: 0x28EFF7C VA: 0x28EFF7C
	|-ObiNativeList<Triangle>.get_capacity
	|
	|-RVA: 0x28F1344 Offset: 0x28F1344 VA: 0x28F1344
	|-ObiNativeList<TriangleMeshHeader>.get_capacity
	|
	|-RVA: 0x28F26F0 Offset: 0x28F26F0 VA: 0x28F26F0
	|-ObiNativeList<VInt4>.get_capacity
	|
	|-RVA: 0x28F3964 Offset: 0x28F3964 VA: 0x28F3964
	|-ObiNativeList<Oni.Contact>.get_capacity
	|
	|-RVA: 0x28F4D8C Offset: 0x28F4D8C VA: 0x28F4D8C
	|-ObiNativeList<int>.get_capacity
	|
	|-RVA: 0x28F5F80 Offset: 0x28F5F80 VA: 0x28F5F80
	|-ObiNativeList<IntPtr>.get_capacity
	|
	|-RVA: 0x25C9588 Offset: 0x25C9588 VA: 0x25C9588
	|-ObiNativeList<float>.get_capacity
	|
	|-RVA: 0x25CA768 Offset: 0x25CA768 VA: 0x25CA768
	|-ObiNativeList<Quaternion>.get_capacity
	|
	|-RVA: 0x25CB9B0 Offset: 0x25CB9B0 VA: 0x25CB9B0
	|-ObiNativeList<Vector2>.get_capacity
	|
	|-RVA: 0x25CCBA8 Offset: 0x25CCBA8 VA: 0x25CCBA8
	|-ObiNativeList<Vector3>.get_capacity
	|
	|-RVA: 0x25CDDDC Offset: 0x25CDDDC VA: 0x25CDDDC
	|-ObiNativeList<Vector4>.get_capacity
	*/

	// RVA: -1 Offset: -1
	public bool get_isCreated() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E16E0 Offset: 0x28E16E0 VA: 0x28E16E0
	|-ObiNativeList<Aabb>.get_isCreated
	|
	|-RVA: 0x28E2A14 Offset: 0x28E2A14 VA: 0x28E2A14
	|-ObiNativeList<AffineTransform>.get_isCreated
	|
	|-RVA: 0x28E3DD0 Offset: 0x28E3DD0 VA: 0x28E3DD0
	|-ObiNativeList<BIHNode>.get_isCreated
	|
	|-RVA: 0x28E517C Offset: 0x28E517C VA: 0x28E517C
	|-ObiNativeList<CellSpan>.get_isCreated
	|
	|-RVA: 0x28E64B0 Offset: 0x28E64B0 VA: 0x28E64B0
	|-ObiNativeList<ColliderRigidbody>.get_isCreated
	|
	|-RVA: 0x28E78D8 Offset: 0x28E78D8 VA: 0x28E78D8
	|-ObiNativeList<ColliderShape>.get_isCreated
	|
	|-RVA: 0x28E8C94 Offset: 0x28E8C94 VA: 0x28E8C94
	|-ObiNativeList<CollisionMaterial>.get_isCreated
	|
	|-RVA: 0x28E9FC8 Offset: 0x28E9FC8 VA: 0x28E9FC8
	|-ObiNativeList<DFNode>.get_isCreated
	|
	|-RVA: 0x28EB384 Offset: 0x28EB384 VA: 0x28EB384
	|-ObiNativeList<DistanceFieldHeader>.get_isCreated
	|
	|-RVA: 0x28EC5C4 Offset: 0x28EC5C4 VA: 0x28EC5C4
	|-ObiNativeList<Edge>.get_isCreated
	|
	|-RVA: 0x28ED998 Offset: 0x28ED998 VA: 0x28ED998
	|-ObiNativeList<EdgeMeshHeader>.get_isCreated
	|
	|-RVA: 0x28EED44 Offset: 0x28EED44 VA: 0x28EED44
	|-ObiNativeList<HeightFieldHeader>.get_isCreated
	|
	|-RVA: 0x28EFF84 Offset: 0x28EFF84 VA: 0x28EFF84
	|-ObiNativeList<Triangle>.get_isCreated
	|
	|-RVA: 0x28F134C Offset: 0x28F134C VA: 0x28F134C
	|-ObiNativeList<TriangleMeshHeader>.get_isCreated
	|
	|-RVA: 0x28F26F8 Offset: 0x28F26F8 VA: 0x28F26F8
	|-ObiNativeList<VInt4>.get_isCreated
	|
	|-RVA: 0x28F396C Offset: 0x28F396C VA: 0x28F396C
	|-ObiNativeList<Oni.Contact>.get_isCreated
	|
	|-RVA: 0x28F4D94 Offset: 0x28F4D94 VA: 0x28F4D94
	|-ObiNativeList<int>.get_isCreated
	|
	|-RVA: 0x28F5F88 Offset: 0x28F5F88 VA: 0x28F5F88
	|-ObiNativeList<IntPtr>.get_isCreated
	|
	|-RVA: 0x25C9590 Offset: 0x25C9590 VA: 0x25C9590
	|-ObiNativeList<float>.get_isCreated
	|
	|-RVA: 0x25CA770 Offset: 0x25CA770 VA: 0x25CA770
	|-ObiNativeList<Quaternion>.get_isCreated
	|
	|-RVA: 0x25CB9B8 Offset: 0x25CB9B8 VA: 0x25CB9B8
	|-ObiNativeList<Vector2>.get_isCreated
	|
	|-RVA: 0x25CCBB0 Offset: 0x25CCBB0 VA: 0x25CCBB0
	|-ObiNativeList<Vector3>.get_isCreated
	|
	|-RVA: 0x25CDDE4 Offset: 0x25CDDE4 VA: 0x25CDDE4
	|-ObiNativeList<Vector4>.get_isCreated
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E16F0 Offset: 0x28E16F0 VA: 0x28E16F0
	|-ObiNativeList<Aabb>.get_Item
	|
	|-RVA: 0x28E2A24 Offset: 0x28E2A24 VA: 0x28E2A24
	|-ObiNativeList<AffineTransform>.get_Item
	|
	|-RVA: 0x28E3DE0 Offset: 0x28E3DE0 VA: 0x28E3DE0
	|-ObiNativeList<BIHNode>.get_Item
	|
	|-RVA: 0x28E518C Offset: 0x28E518C VA: 0x28E518C
	|-ObiNativeList<CellSpan>.get_Item
	|
	|-RVA: 0x28E64C0 Offset: 0x28E64C0 VA: 0x28E64C0
	|-ObiNativeList<ColliderRigidbody>.get_Item
	|
	|-RVA: 0x28E78E8 Offset: 0x28E78E8 VA: 0x28E78E8
	|-ObiNativeList<ColliderShape>.get_Item
	|
	|-RVA: 0x28E8CA4 Offset: 0x28E8CA4 VA: 0x28E8CA4
	|-ObiNativeList<CollisionMaterial>.get_Item
	|
	|-RVA: 0x28E9FD8 Offset: 0x28E9FD8 VA: 0x28E9FD8
	|-ObiNativeList<DFNode>.get_Item
	|
	|-RVA: 0x28EB394 Offset: 0x28EB394 VA: 0x28EB394
	|-ObiNativeList<DistanceFieldHeader>.get_Item
	|
	|-RVA: 0x28EC5D4 Offset: 0x28EC5D4 VA: 0x28EC5D4
	|-ObiNativeList<Edge>.get_Item
	|
	|-RVA: 0x28ED9A8 Offset: 0x28ED9A8 VA: 0x28ED9A8
	|-ObiNativeList<EdgeMeshHeader>.get_Item
	|
	|-RVA: 0x28EED54 Offset: 0x28EED54 VA: 0x28EED54
	|-ObiNativeList<HeightFieldHeader>.get_Item
	|
	|-RVA: 0x28EFF94 Offset: 0x28EFF94 VA: 0x28EFF94
	|-ObiNativeList<Triangle>.get_Item
	|
	|-RVA: 0x28F135C Offset: 0x28F135C VA: 0x28F135C
	|-ObiNativeList<TriangleMeshHeader>.get_Item
	|
	|-RVA: 0x28F2708 Offset: 0x28F2708 VA: 0x28F2708
	|-ObiNativeList<VInt4>.get_Item
	|
	|-RVA: 0x28F397C Offset: 0x28F397C VA: 0x28F397C
	|-ObiNativeList<Oni.Contact>.get_Item
	|
	|-RVA: 0x28F4DA4 Offset: 0x28F4DA4 VA: 0x28F4DA4
	|-ObiNativeList<int>.get_Item
	|
	|-RVA: 0x28F5F98 Offset: 0x28F5F98 VA: 0x28F5F98
	|-ObiNativeList<IntPtr>.get_Item
	|
	|-RVA: 0x25C95A0 Offset: 0x25C95A0 VA: 0x25C95A0
	|-ObiNativeList<float>.get_Item
	|
	|-RVA: 0x25CA780 Offset: 0x25CA780 VA: 0x25CA780
	|-ObiNativeList<Quaternion>.get_Item
	|
	|-RVA: 0x25CB9C8 Offset: 0x25CB9C8 VA: 0x25CB9C8
	|-ObiNativeList<Vector2>.get_Item
	|
	|-RVA: 0x25CCBC0 Offset: 0x25CCBC0 VA: 0x25CCBC0
	|-ObiNativeList<Vector3>.get_Item
	|
	|-RVA: 0x25CDDF4 Offset: 0x25CDDF4 VA: 0x25CDDF4
	|-ObiNativeList<Vector4>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1740 Offset: 0x28E1740 VA: 0x28E1740
	|-ObiNativeList<Aabb>.set_Item
	|
	|-RVA: 0x28E2A7C Offset: 0x28E2A7C VA: 0x28E2A7C
	|-ObiNativeList<AffineTransform>.set_Item
	|
	|-RVA: 0x28E3E38 Offset: 0x28E3E38 VA: 0x28E3E38
	|-ObiNativeList<BIHNode>.set_Item
	|
	|-RVA: 0x28E51DC Offset: 0x28E51DC VA: 0x28E51DC
	|-ObiNativeList<CellSpan>.set_Item
	|
	|-RVA: 0x28E6518 Offset: 0x28E6518 VA: 0x28E6518
	|-ObiNativeList<ColliderRigidbody>.set_Item
	|
	|-RVA: 0x28E7940 Offset: 0x28E7940 VA: 0x28E7940
	|-ObiNativeList<ColliderShape>.set_Item
	|
	|-RVA: 0x28E8CF4 Offset: 0x28E8CF4 VA: 0x28E8CF4
	|-ObiNativeList<CollisionMaterial>.set_Item
	|
	|-RVA: 0x28EA030 Offset: 0x28EA030 VA: 0x28EA030
	|-ObiNativeList<DFNode>.set_Item
	|
	|-RVA: 0x28EB3B4 Offset: 0x28EB3B4 VA: 0x28EB3B4
	|-ObiNativeList<DistanceFieldHeader>.set_Item
	|
	|-RVA: 0x28EC630 Offset: 0x28EC630 VA: 0x28EC630
	|-ObiNativeList<Edge>.set_Item
	|
	|-RVA: 0x28EDA00 Offset: 0x28EDA00 VA: 0x28EDA00
	|-ObiNativeList<EdgeMeshHeader>.set_Item
	|
	|-RVA: 0x28EED74 Offset: 0x28EED74 VA: 0x28EED74
	|-ObiNativeList<HeightFieldHeader>.set_Item
	|
	|-RVA: 0x28EFFEC Offset: 0x28EFFEC VA: 0x28EFFEC
	|-ObiNativeList<Triangle>.set_Item
	|
	|-RVA: 0x28F13B4 Offset: 0x28F13B4 VA: 0x28F13B4
	|-ObiNativeList<TriangleMeshHeader>.set_Item
	|
	|-RVA: 0x28F2728 Offset: 0x28F2728 VA: 0x28F2728
	|-ObiNativeList<VInt4>.set_Item
	|
	|-RVA: 0x28F39D4 Offset: 0x28F39D4 VA: 0x28F39D4
	|-ObiNativeList<Oni.Contact>.set_Item
	|
	|-RVA: 0x28F4DC4 Offset: 0x28F4DC4 VA: 0x28F4DC4
	|-ObiNativeList<int>.set_Item
	|
	|-RVA: 0x28F5FB8 Offset: 0x28F5FB8 VA: 0x28F5FB8
	|-ObiNativeList<IntPtr>.set_Item
	|
	|-RVA: 0x25C95C0 Offset: 0x25C95C0 VA: 0x25C95C0
	|-ObiNativeList<float>.set_Item
	|
	|-RVA: 0x25CA7A0 Offset: 0x25CA7A0 VA: 0x25CA7A0
	|-ObiNativeList<Quaternion>.set_Item
	|
	|-RVA: 0x25CB9E8 Offset: 0x25CB9E8 VA: 0x25CB9E8
	|-ObiNativeList<Vector2>.set_Item
	|
	|-RVA: 0x25CCBE0 Offset: 0x25CCBE0 VA: 0x25CCBE0
	|-ObiNativeList<Vector3>.set_Item
	|
	|-RVA: 0x25CDE14 Offset: 0x25CDE14 VA: 0x25CDE14
	|-ObiNativeList<Vector4>.set_Item
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity = 8, int alignment = 16) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E17FC Offset: 0x28E17FC VA: 0x28E17FC
	|-ObiNativeList<Aabb>..ctor
	|
	|-RVA: 0x28E2B48 Offset: 0x28E2B48 VA: 0x28E2B48
	|-ObiNativeList<AffineTransform>..ctor
	|
	|-RVA: 0x28E3F04 Offset: 0x28E3F04 VA: 0x28E3F04
	|-ObiNativeList<BIHNode>..ctor
	|
	|-RVA: 0x28E5298 Offset: 0x28E5298 VA: 0x28E5298
	|-ObiNativeList<CellSpan>..ctor
	|
	|-RVA: 0x28E6604 Offset: 0x28E6604 VA: 0x28E6604
	|-ObiNativeList<ColliderRigidbody>..ctor
	|
	|-RVA: 0x28E7A0C Offset: 0x28E7A0C VA: 0x28E7A0C
	|-ObiNativeList<ColliderShape>..ctor
	|
	|-RVA: 0x28E8DB0 Offset: 0x28E8DB0 VA: 0x28E8DB0
	|-ObiNativeList<CollisionMaterial>..ctor
	|
	|-RVA: 0x28EA0FC Offset: 0x28EA0FC VA: 0x28EA0FC
	|-ObiNativeList<DFNode>..ctor
	|
	|-RVA: 0x28EB460 Offset: 0x28EB460 VA: 0x28EB460
	|-ObiNativeList<DistanceFieldHeader>..ctor
	|
	|-RVA: 0x28EC6FC Offset: 0x28EC6FC VA: 0x28EC6FC
	|-ObiNativeList<Edge>..ctor
	|
	|-RVA: 0x28EDACC Offset: 0x28EDACC VA: 0x28EDACC
	|-ObiNativeList<EdgeMeshHeader>..ctor
	|
	|-RVA: 0x28EEE20 Offset: 0x28EEE20 VA: 0x28EEE20
	|-ObiNativeList<HeightFieldHeader>..ctor
	|
	|-RVA: 0x28F00B8 Offset: 0x28F00B8 VA: 0x28F00B8
	|-ObiNativeList<Triangle>..ctor
	|
	|-RVA: 0x28F1480 Offset: 0x28F1480 VA: 0x28F1480
	|-ObiNativeList<TriangleMeshHeader>..ctor
	|
	|-RVA: 0x28F27D8 Offset: 0x28F27D8 VA: 0x28F27D8
	|-ObiNativeList<VInt4>..ctor
	|
	|-RVA: 0x28F3AC0 Offset: 0x28F3AC0 VA: 0x28F3AC0
	|-ObiNativeList<Oni.Contact>..ctor
	|
	|-RVA: 0x28F4E70 Offset: 0x28F4E70 VA: 0x28F4E70
	|-ObiNativeList<int>..ctor
	|
	|-RVA: 0x28F6064 Offset: 0x28F6064 VA: 0x28F6064
	|-ObiNativeList<IntPtr>..ctor
	|
	|-RVA: 0x25C9668 Offset: 0x25C9668 VA: 0x25C9668
	|-ObiNativeList<float>..ctor
	|
	|-RVA: 0x25CA848 Offset: 0x25CA848 VA: 0x25CA848
	|-ObiNativeList<Quaternion>..ctor
	|
	|-RVA: 0x25CBA90 Offset: 0x25CBA90 VA: 0x25CBA90
	|-ObiNativeList<Vector2>..ctor
	|
	|-RVA: 0x25CCC88 Offset: 0x25CCC88 VA: 0x25CCC88
	|-ObiNativeList<Vector3>..ctor
	|
	|-RVA: 0x25CDEBC Offset: 0x25CDEBC VA: 0x25CDEBC
	|-ObiNativeList<Vector4>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 1
	protected override void Finalize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1858 Offset: 0x28E1858 VA: 0x28E1858
	|-ObiNativeList<Aabb>.Finalize
	|
	|-RVA: 0x28E2BA4 Offset: 0x28E2BA4 VA: 0x28E2BA4
	|-ObiNativeList<AffineTransform>.Finalize
	|
	|-RVA: 0x28E3F60 Offset: 0x28E3F60 VA: 0x28E3F60
	|-ObiNativeList<BIHNode>.Finalize
	|
	|-RVA: 0x28E52F4 Offset: 0x28E52F4 VA: 0x28E52F4
	|-ObiNativeList<CellSpan>.Finalize
	|
	|-RVA: 0x28E6660 Offset: 0x28E6660 VA: 0x28E6660
	|-ObiNativeList<ColliderRigidbody>.Finalize
	|
	|-RVA: 0x28E7A68 Offset: 0x28E7A68 VA: 0x28E7A68
	|-ObiNativeList<ColliderShape>.Finalize
	|
	|-RVA: 0x28E8E0C Offset: 0x28E8E0C VA: 0x28E8E0C
	|-ObiNativeList<CollisionMaterial>.Finalize
	|
	|-RVA: 0x28EA158 Offset: 0x28EA158 VA: 0x28EA158
	|-ObiNativeList<DFNode>.Finalize
	|
	|-RVA: 0x28EB4BC Offset: 0x28EB4BC VA: 0x28EB4BC
	|-ObiNativeList<DistanceFieldHeader>.Finalize
	|
	|-RVA: 0x28EC758 Offset: 0x28EC758 VA: 0x28EC758
	|-ObiNativeList<Edge>.Finalize
	|
	|-RVA: 0x28EDB28 Offset: 0x28EDB28 VA: 0x28EDB28
	|-ObiNativeList<EdgeMeshHeader>.Finalize
	|
	|-RVA: 0x28EEE7C Offset: 0x28EEE7C VA: 0x28EEE7C
	|-ObiNativeList<HeightFieldHeader>.Finalize
	|
	|-RVA: 0x28F0114 Offset: 0x28F0114 VA: 0x28F0114
	|-ObiNativeList<Triangle>.Finalize
	|
	|-RVA: 0x28F14DC Offset: 0x28F14DC VA: 0x28F14DC
	|-ObiNativeList<TriangleMeshHeader>.Finalize
	|
	|-RVA: 0x28F2834 Offset: 0x28F2834 VA: 0x28F2834
	|-ObiNativeList<VInt4>.Finalize
	|
	|-RVA: 0x28F3B1C Offset: 0x28F3B1C VA: 0x28F3B1C
	|-ObiNativeList<Oni.Contact>.Finalize
	|
	|-RVA: 0x28F4ECC Offset: 0x28F4ECC VA: 0x28F4ECC
	|-ObiNativeList<int>.Finalize
	|
	|-RVA: 0x28F60C0 Offset: 0x28F60C0 VA: 0x28F60C0
	|-ObiNativeList<IntPtr>.Finalize
	|
	|-RVA: 0x25C96C4 Offset: 0x25C96C4 VA: 0x25C96C4
	|-ObiNativeList<float>.Finalize
	|
	|-RVA: 0x25CA8A4 Offset: 0x25CA8A4 VA: 0x25CA8A4
	|-ObiNativeList<Quaternion>.Finalize
	|
	|-RVA: 0x25CBAEC Offset: 0x25CBAEC VA: 0x25CBAEC
	|-ObiNativeList<Vector2>.Finalize
	|
	|-RVA: 0x25CCCE4 Offset: 0x25CCCE4 VA: 0x25CCCE4
	|-ObiNativeList<Vector3>.Finalize
	|
	|-RVA: 0x25CDF18 Offset: 0x25CDF18 VA: 0x25CDF18
	|-ObiNativeList<Vector4>.Finalize
	*/

	// RVA: -1 Offset: -1
	protected void Dispose(bool disposing) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E18E8 Offset: 0x28E18E8 VA: 0x28E18E8
	|-ObiNativeList<Aabb>.Dispose
	|
	|-RVA: 0x28E2C34 Offset: 0x28E2C34 VA: 0x28E2C34
	|-ObiNativeList<AffineTransform>.Dispose
	|
	|-RVA: 0x28E3FF0 Offset: 0x28E3FF0 VA: 0x28E3FF0
	|-ObiNativeList<BIHNode>.Dispose
	|
	|-RVA: 0x28E5384 Offset: 0x28E5384 VA: 0x28E5384
	|-ObiNativeList<CellSpan>.Dispose
	|
	|-RVA: 0x28E66F0 Offset: 0x28E66F0 VA: 0x28E66F0
	|-ObiNativeList<ColliderRigidbody>.Dispose
	|
	|-RVA: 0x28E7AF8 Offset: 0x28E7AF8 VA: 0x28E7AF8
	|-ObiNativeList<ColliderShape>.Dispose
	|
	|-RVA: 0x28E8E9C Offset: 0x28E8E9C VA: 0x28E8E9C
	|-ObiNativeList<CollisionMaterial>.Dispose
	|
	|-RVA: 0x28EA1E8 Offset: 0x28EA1E8 VA: 0x28EA1E8
	|-ObiNativeList<DFNode>.Dispose
	|
	|-RVA: 0x28EB54C Offset: 0x28EB54C VA: 0x28EB54C
	|-ObiNativeList<DistanceFieldHeader>.Dispose
	|
	|-RVA: 0x28EC7E8 Offset: 0x28EC7E8 VA: 0x28EC7E8
	|-ObiNativeList<Edge>.Dispose
	|
	|-RVA: 0x28EDBB8 Offset: 0x28EDBB8 VA: 0x28EDBB8
	|-ObiNativeList<EdgeMeshHeader>.Dispose
	|
	|-RVA: 0x28EEF0C Offset: 0x28EEF0C VA: 0x28EEF0C
	|-ObiNativeList<HeightFieldHeader>.Dispose
	|
	|-RVA: 0x28F01A4 Offset: 0x28F01A4 VA: 0x28F01A4
	|-ObiNativeList<Triangle>.Dispose
	|
	|-RVA: 0x28F156C Offset: 0x28F156C VA: 0x28F156C
	|-ObiNativeList<TriangleMeshHeader>.Dispose
	|
	|-RVA: 0x28F28C4 Offset: 0x28F28C4 VA: 0x28F28C4
	|-ObiNativeList<VInt4>.Dispose
	|
	|-RVA: 0x28F3BAC Offset: 0x28F3BAC VA: 0x28F3BAC
	|-ObiNativeList<Oni.Contact>.Dispose
	|
	|-RVA: 0x28F4F5C Offset: 0x28F4F5C VA: 0x28F4F5C
	|-ObiNativeList<int>.Dispose
	|
	|-RVA: 0x28F6150 Offset: 0x28F6150 VA: 0x28F6150
	|-ObiNativeList<IntPtr>.Dispose
	|
	|-RVA: 0x25C9754 Offset: 0x25C9754 VA: 0x25C9754
	|-ObiNativeList<float>.Dispose
	|
	|-RVA: 0x25CA934 Offset: 0x25CA934 VA: 0x25CA934
	|-ObiNativeList<Quaternion>.Dispose
	|
	|-RVA: 0x25CBB7C Offset: 0x25CBB7C VA: 0x25CBB7C
	|-ObiNativeList<Vector2>.Dispose
	|
	|-RVA: 0x25CCD74 Offset: 0x25CCD74 VA: 0x25CCD74
	|-ObiNativeList<Vector3>.Dispose
	|
	|-RVA: 0x25CDFA8 Offset: 0x25CDFA8 VA: 0x25CDFA8
	|-ObiNativeList<Vector4>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1948 Offset: 0x28E1948 VA: 0x28E1948
	|-ObiNativeList<Aabb>.Dispose
	|
	|-RVA: 0x28E2C94 Offset: 0x28E2C94 VA: 0x28E2C94
	|-ObiNativeList<AffineTransform>.Dispose
	|
	|-RVA: 0x28E4050 Offset: 0x28E4050 VA: 0x28E4050
	|-ObiNativeList<BIHNode>.Dispose
	|
	|-RVA: 0x28E53E4 Offset: 0x28E53E4 VA: 0x28E53E4
	|-ObiNativeList<CellSpan>.Dispose
	|
	|-RVA: 0x28E6750 Offset: 0x28E6750 VA: 0x28E6750
	|-ObiNativeList<ColliderRigidbody>.Dispose
	|
	|-RVA: 0x28E7B58 Offset: 0x28E7B58 VA: 0x28E7B58
	|-ObiNativeList<ColliderShape>.Dispose
	|
	|-RVA: 0x28E8EFC Offset: 0x28E8EFC VA: 0x28E8EFC
	|-ObiNativeList<CollisionMaterial>.Dispose
	|
	|-RVA: 0x28EA248 Offset: 0x28EA248 VA: 0x28EA248
	|-ObiNativeList<DFNode>.Dispose
	|
	|-RVA: 0x28EB5AC Offset: 0x28EB5AC VA: 0x28EB5AC
	|-ObiNativeList<DistanceFieldHeader>.Dispose
	|
	|-RVA: 0x28EC848 Offset: 0x28EC848 VA: 0x28EC848
	|-ObiNativeList<Edge>.Dispose
	|
	|-RVA: 0x28EDC18 Offset: 0x28EDC18 VA: 0x28EDC18
	|-ObiNativeList<EdgeMeshHeader>.Dispose
	|
	|-RVA: 0x28EEF6C Offset: 0x28EEF6C VA: 0x28EEF6C
	|-ObiNativeList<HeightFieldHeader>.Dispose
	|
	|-RVA: 0x28F0204 Offset: 0x28F0204 VA: 0x28F0204
	|-ObiNativeList<Triangle>.Dispose
	|
	|-RVA: 0x28F15CC Offset: 0x28F15CC VA: 0x28F15CC
	|-ObiNativeList<TriangleMeshHeader>.Dispose
	|
	|-RVA: 0x28F2924 Offset: 0x28F2924 VA: 0x28F2924
	|-ObiNativeList<VInt4>.Dispose
	|
	|-RVA: 0x28F3C0C Offset: 0x28F3C0C VA: 0x28F3C0C
	|-ObiNativeList<Oni.Contact>.Dispose
	|
	|-RVA: 0x28F4FBC Offset: 0x28F4FBC VA: 0x28F4FBC
	|-ObiNativeList<int>.Dispose
	|
	|-RVA: 0x28F61B0 Offset: 0x28F61B0 VA: 0x28F61B0
	|-ObiNativeList<IntPtr>.Dispose
	|
	|-RVA: 0x25C97B4 Offset: 0x25C97B4 VA: 0x25C97B4
	|-ObiNativeList<float>.Dispose
	|
	|-RVA: 0x25CA994 Offset: 0x25CA994 VA: 0x25CA994
	|-ObiNativeList<Quaternion>.Dispose
	|
	|-RVA: 0x25CBBDC Offset: 0x25CBBDC VA: 0x25CBBDC
	|-ObiNativeList<Vector2>.Dispose
	|
	|-RVA: 0x25CCDD4 Offset: 0x25CCDD4 VA: 0x25CCDD4
	|-ObiNativeList<Vector3>.Dispose
	|
	|-RVA: 0x25CE008 Offset: 0x25CE008 VA: 0x25CE008
	|-ObiNativeList<Vector4>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void OnBeforeSerialize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1970 Offset: 0x28E1970 VA: 0x28E1970
	|-ObiNativeList<Aabb>.OnBeforeSerialize
	|
	|-RVA: 0x28E2CBC Offset: 0x28E2CBC VA: 0x28E2CBC
	|-ObiNativeList<AffineTransform>.OnBeforeSerialize
	|
	|-RVA: 0x28E4078 Offset: 0x28E4078 VA: 0x28E4078
	|-ObiNativeList<BIHNode>.OnBeforeSerialize
	|
	|-RVA: 0x28E540C Offset: 0x28E540C VA: 0x28E540C
	|-ObiNativeList<CellSpan>.OnBeforeSerialize
	|
	|-RVA: 0x28E6778 Offset: 0x28E6778 VA: 0x28E6778
	|-ObiNativeList<ColliderRigidbody>.OnBeforeSerialize
	|
	|-RVA: 0x28E7B80 Offset: 0x28E7B80 VA: 0x28E7B80
	|-ObiNativeList<ColliderShape>.OnBeforeSerialize
	|
	|-RVA: 0x28E8F24 Offset: 0x28E8F24 VA: 0x28E8F24
	|-ObiNativeList<CollisionMaterial>.OnBeforeSerialize
	|
	|-RVA: 0x28EA270 Offset: 0x28EA270 VA: 0x28EA270
	|-ObiNativeList<DFNode>.OnBeforeSerialize
	|
	|-RVA: 0x28EB5D4 Offset: 0x28EB5D4 VA: 0x28EB5D4
	|-ObiNativeList<DistanceFieldHeader>.OnBeforeSerialize
	|
	|-RVA: 0x28EC870 Offset: 0x28EC870 VA: 0x28EC870
	|-ObiNativeList<Edge>.OnBeforeSerialize
	|
	|-RVA: 0x28EDC40 Offset: 0x28EDC40 VA: 0x28EDC40
	|-ObiNativeList<EdgeMeshHeader>.OnBeforeSerialize
	|
	|-RVA: 0x28EEF94 Offset: 0x28EEF94 VA: 0x28EEF94
	|-ObiNativeList<HeightFieldHeader>.OnBeforeSerialize
	|
	|-RVA: 0x28F022C Offset: 0x28F022C VA: 0x28F022C
	|-ObiNativeList<Triangle>.OnBeforeSerialize
	|
	|-RVA: 0x28F15F4 Offset: 0x28F15F4 VA: 0x28F15F4
	|-ObiNativeList<TriangleMeshHeader>.OnBeforeSerialize
	|
	|-RVA: 0x28F294C Offset: 0x28F294C VA: 0x28F294C
	|-ObiNativeList<VInt4>.OnBeforeSerialize
	|
	|-RVA: 0x28F3C34 Offset: 0x28F3C34 VA: 0x28F3C34
	|-ObiNativeList<Oni.Contact>.OnBeforeSerialize
	|
	|-RVA: 0x28F4FE4 Offset: 0x28F4FE4 VA: 0x28F4FE4
	|-ObiNativeList<int>.OnBeforeSerialize
	|
	|-RVA: 0x28F61D8 Offset: 0x28F61D8 VA: 0x28F61D8
	|-ObiNativeList<IntPtr>.OnBeforeSerialize
	|
	|-RVA: 0x25C97DC Offset: 0x25C97DC VA: 0x25C97DC
	|-ObiNativeList<float>.OnBeforeSerialize
	|
	|-RVA: 0x25CA9BC Offset: 0x25CA9BC VA: 0x25CA9BC
	|-ObiNativeList<Quaternion>.OnBeforeSerialize
	|
	|-RVA: 0x25CBC04 Offset: 0x25CBC04 VA: 0x25CBC04
	|-ObiNativeList<Vector2>.OnBeforeSerialize
	|
	|-RVA: 0x25CCDFC Offset: 0x25CCDFC VA: 0x25CCDFC
	|-ObiNativeList<Vector3>.OnBeforeSerialize
	|
	|-RVA: 0x25CE030 Offset: 0x25CE030 VA: 0x25CE030
	|-ObiNativeList<Vector4>.OnBeforeSerialize
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public void OnAfterDeserialize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1A48 Offset: 0x28E1A48 VA: 0x28E1A48
	|-ObiNativeList<Aabb>.OnAfterDeserialize
	|
	|-RVA: 0x28E2D94 Offset: 0x28E2D94 VA: 0x28E2D94
	|-ObiNativeList<AffineTransform>.OnAfterDeserialize
	|
	|-RVA: 0x28E4150 Offset: 0x28E4150 VA: 0x28E4150
	|-ObiNativeList<BIHNode>.OnAfterDeserialize
	|
	|-RVA: 0x28E54E4 Offset: 0x28E54E4 VA: 0x28E54E4
	|-ObiNativeList<CellSpan>.OnAfterDeserialize
	|
	|-RVA: 0x28E6850 Offset: 0x28E6850 VA: 0x28E6850
	|-ObiNativeList<ColliderRigidbody>.OnAfterDeserialize
	|
	|-RVA: 0x28E7C58 Offset: 0x28E7C58 VA: 0x28E7C58
	|-ObiNativeList<ColliderShape>.OnAfterDeserialize
	|
	|-RVA: 0x28E8FFC Offset: 0x28E8FFC VA: 0x28E8FFC
	|-ObiNativeList<CollisionMaterial>.OnAfterDeserialize
	|
	|-RVA: 0x28EA348 Offset: 0x28EA348 VA: 0x28EA348
	|-ObiNativeList<DFNode>.OnAfterDeserialize
	|
	|-RVA: 0x28EB6AC Offset: 0x28EB6AC VA: 0x28EB6AC
	|-ObiNativeList<DistanceFieldHeader>.OnAfterDeserialize
	|
	|-RVA: 0x28EC948 Offset: 0x28EC948 VA: 0x28EC948
	|-ObiNativeList<Edge>.OnAfterDeserialize
	|
	|-RVA: 0x28EDD18 Offset: 0x28EDD18 VA: 0x28EDD18
	|-ObiNativeList<EdgeMeshHeader>.OnAfterDeserialize
	|
	|-RVA: 0x28EF06C Offset: 0x28EF06C VA: 0x28EF06C
	|-ObiNativeList<HeightFieldHeader>.OnAfterDeserialize
	|
	|-RVA: 0x28F0304 Offset: 0x28F0304 VA: 0x28F0304
	|-ObiNativeList<Triangle>.OnAfterDeserialize
	|
	|-RVA: 0x28F16CC Offset: 0x28F16CC VA: 0x28F16CC
	|-ObiNativeList<TriangleMeshHeader>.OnAfterDeserialize
	|
	|-RVA: 0x28F2A24 Offset: 0x28F2A24 VA: 0x28F2A24
	|-ObiNativeList<VInt4>.OnAfterDeserialize
	|
	|-RVA: 0x28F3D0C Offset: 0x28F3D0C VA: 0x28F3D0C
	|-ObiNativeList<Oni.Contact>.OnAfterDeserialize
	|
	|-RVA: 0x28F50BC Offset: 0x28F50BC VA: 0x28F50BC
	|-ObiNativeList<int>.OnAfterDeserialize
	|
	|-RVA: 0x28F62B0 Offset: 0x28F62B0 VA: 0x28F62B0
	|-ObiNativeList<IntPtr>.OnAfterDeserialize
	|
	|-RVA: 0x25C98B4 Offset: 0x25C98B4 VA: 0x25C98B4
	|-ObiNativeList<float>.OnAfterDeserialize
	|
	|-RVA: 0x25CAA94 Offset: 0x25CAA94 VA: 0x25CAA94
	|-ObiNativeList<Quaternion>.OnAfterDeserialize
	|
	|-RVA: 0x25CBCDC Offset: 0x25CBCDC VA: 0x25CBCDC
	|-ObiNativeList<Vector2>.OnAfterDeserialize
	|
	|-RVA: 0x25CCED4 Offset: 0x25CCED4 VA: 0x25CCED4
	|-ObiNativeList<Vector3>.OnAfterDeserialize
	|
	|-RVA: 0x25CE108 Offset: 0x25CE108 VA: 0x25CE108
	|-ObiNativeList<Vector4>.OnAfterDeserialize
	*/

	// RVA: -1 Offset: -1
	public NativeArray<U> AsNativeArray<U>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5CCCC Offset: 0x1F5CCCC VA: 0x1F5CCCC
	|-ObiNativeList<Aabb>.AsNativeArray<Aabb>
	|
	|-RVA: 0x1F5CCEC Offset: 0x1F5CCEC VA: 0x1F5CCEC
	|-ObiNativeList<AffineTransform>.AsNativeArray<AffineTransform>
	|
	|-RVA: 0x1F5CD0C Offset: 0x1F5CD0C VA: 0x1F5CD0C
	|-ObiNativeList<BIHNode>.AsNativeArray<BIHNode>
	|
	|-RVA: 0x1F5CD2C Offset: 0x1F5CD2C VA: 0x1F5CD2C
	|-ObiNativeList<CellSpan>.AsNativeArray<CellSpan>
	|
	|-RVA: 0x1F5CD4C Offset: 0x1F5CD4C VA: 0x1F5CD4C
	|-ObiNativeList<ColliderRigidbody>.AsNativeArray<ColliderRigidbody>
	|
	|-RVA: 0x1F5CD6C Offset: 0x1F5CD6C VA: 0x1F5CD6C
	|-ObiNativeList<ColliderShape>.AsNativeArray<ColliderShape>
	|
	|-RVA: 0x1F5CD8C Offset: 0x1F5CD8C VA: 0x1F5CD8C
	|-ObiNativeList<CollisionMaterial>.AsNativeArray<CollisionMaterial>
	|
	|-RVA: 0x1F5CDAC Offset: 0x1F5CDAC VA: 0x1F5CDAC
	|-ObiNativeList<DFNode>.AsNativeArray<DFNode>
	|
	|-RVA: 0x1F5CDCC Offset: 0x1F5CDCC VA: 0x1F5CDCC
	|-ObiNativeList<DistanceFieldHeader>.AsNativeArray<DistanceFieldHeader>
	|
	|-RVA: 0x1F5CDEC Offset: 0x1F5CDEC VA: 0x1F5CDEC
	|-ObiNativeList<Edge>.AsNativeArray<Edge>
	|
	|-RVA: 0x1F5CE0C Offset: 0x1F5CE0C VA: 0x1F5CE0C
	|-ObiNativeList<EdgeMeshHeader>.AsNativeArray<EdgeMeshHeader>
	|
	|-RVA: 0x1F5CE2C Offset: 0x1F5CE2C VA: 0x1F5CE2C
	|-ObiNativeList<HeightFieldHeader>.AsNativeArray<HeightFieldHeader>
	|
	|-RVA: 0x1F5CE4C Offset: 0x1F5CE4C VA: 0x1F5CE4C
	|-ObiNativeList<Triangle>.AsNativeArray<Triangle>
	|
	|-RVA: 0x1F5CE6C Offset: 0x1F5CE6C VA: 0x1F5CE6C
	|-ObiNativeList<TriangleMeshHeader>.AsNativeArray<TriangleMeshHeader>
	|
	|-RVA: 0x1F5CE8C Offset: 0x1F5CE8C VA: 0x1F5CE8C
	|-ObiNativeList<VInt4>.AsNativeArray<VInt4>
	|
	|-RVA: 0x1F5CEAC Offset: 0x1F5CEAC VA: 0x1F5CEAC
	|-ObiNativeList<Oni.Contact>.AsNativeArray<Oni.Contact>
	|
	|-RVA: 0x1F5CECC Offset: 0x1F5CECC VA: 0x1F5CECC
	|-ObiNativeList<int>.AsNativeArray<int>
	|
	|-RVA: 0x1F5CEEC Offset: 0x1F5CEEC VA: 0x1F5CEEC
	|-ObiNativeList<IntPtr>.AsNativeArray<IntPtr>
	|
	|-RVA: 0x1F5CF0C Offset: 0x1F5CF0C VA: 0x1F5CF0C
	|-ObiNativeList<float>.AsNativeArray<float>
	|
	|-RVA: 0x1F5CF2C Offset: 0x1F5CF2C VA: 0x1F5CF2C
	|-ObiNativeList<Quaternion>.AsNativeArray<Quaternion>
	|
	|-RVA: 0x1F5CF4C Offset: 0x1F5CF4C VA: 0x1F5CF4C
	|-ObiNativeList<Vector2>.AsNativeArray<Vector2>
	|
	|-RVA: 0x1F5CF6C Offset: 0x1F5CF6C VA: 0x1F5CF6C
	|-ObiNativeList<Vector3>.AsNativeArray<Vector3>
	|
	|-RVA: 0x1F5CF8C Offset: 0x1F5CF8C VA: 0x1F5CF8C
	|-ObiNativeList<Vector4>.AsNativeArray<Vector4>
	*/

	// RVA: -1 Offset: -1
	public ComputeBuffer AsComputeBuffer<U>() { }

	// RVA: -1 Offset: -1
	protected void ChangeCapacity(int newCapacity, int byteAlignment = 16) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1AF0 Offset: 0x28E1AF0 VA: 0x28E1AF0
	|-ObiNativeList<Aabb>.ChangeCapacity
	|
	|-RVA: 0x28E2E3C Offset: 0x28E2E3C VA: 0x28E2E3C
	|-ObiNativeList<AffineTransform>.ChangeCapacity
	|
	|-RVA: 0x28E41F8 Offset: 0x28E41F8 VA: 0x28E41F8
	|-ObiNativeList<BIHNode>.ChangeCapacity
	|
	|-RVA: 0x28E558C Offset: 0x28E558C VA: 0x28E558C
	|-ObiNativeList<CellSpan>.ChangeCapacity
	|
	|-RVA: 0x28E68F8 Offset: 0x28E68F8 VA: 0x28E68F8
	|-ObiNativeList<ColliderRigidbody>.ChangeCapacity
	|
	|-RVA: 0x28E7D00 Offset: 0x28E7D00 VA: 0x28E7D00
	|-ObiNativeList<ColliderShape>.ChangeCapacity
	|
	|-RVA: 0x28E90A4 Offset: 0x28E90A4 VA: 0x28E90A4
	|-ObiNativeList<CollisionMaterial>.ChangeCapacity
	|
	|-RVA: 0x28EA3F0 Offset: 0x28EA3F0 VA: 0x28EA3F0
	|-ObiNativeList<DFNode>.ChangeCapacity
	|
	|-RVA: 0x28EB754 Offset: 0x28EB754 VA: 0x28EB754
	|-ObiNativeList<DistanceFieldHeader>.ChangeCapacity
	|
	|-RVA: 0x28EC9F0 Offset: 0x28EC9F0 VA: 0x28EC9F0
	|-ObiNativeList<Edge>.ChangeCapacity
	|
	|-RVA: 0x28EDDC0 Offset: 0x28EDDC0 VA: 0x28EDDC0
	|-ObiNativeList<EdgeMeshHeader>.ChangeCapacity
	|
	|-RVA: 0x28EF114 Offset: 0x28EF114 VA: 0x28EF114
	|-ObiNativeList<HeightFieldHeader>.ChangeCapacity
	|
	|-RVA: 0x28F03AC Offset: 0x28F03AC VA: 0x28F03AC
	|-ObiNativeList<Triangle>.ChangeCapacity
	|
	|-RVA: 0x28F1774 Offset: 0x28F1774 VA: 0x28F1774
	|-ObiNativeList<TriangleMeshHeader>.ChangeCapacity
	|
	|-RVA: 0x28F2ACC Offset: 0x28F2ACC VA: 0x28F2ACC
	|-ObiNativeList<VInt4>.ChangeCapacity
	|
	|-RVA: 0x28F3DB4 Offset: 0x28F3DB4 VA: 0x28F3DB4
	|-ObiNativeList<Oni.Contact>.ChangeCapacity
	|
	|-RVA: 0x28F5164 Offset: 0x28F5164 VA: 0x28F5164
	|-ObiNativeList<int>.ChangeCapacity
	|
	|-RVA: 0x28F6358 Offset: 0x28F6358 VA: 0x28F6358
	|-ObiNativeList<IntPtr>.ChangeCapacity
	|
	|-RVA: 0x25C995C Offset: 0x25C995C VA: 0x25C995C
	|-ObiNativeList<float>.ChangeCapacity
	|
	|-RVA: 0x25CAB3C Offset: 0x25CAB3C VA: 0x25CAB3C
	|-ObiNativeList<Quaternion>.ChangeCapacity
	|
	|-RVA: 0x25CBD84 Offset: 0x25CBD84 VA: 0x25CBD84
	|-ObiNativeList<Vector2>.ChangeCapacity
	|
	|-RVA: 0x25CCF7C Offset: 0x25CCF7C VA: 0x25CCF7C
	|-ObiNativeList<Vector3>.ChangeCapacity
	|
	|-RVA: 0x25CE1B0 Offset: 0x25CE1B0 VA: 0x25CE1B0
	|-ObiNativeList<Vector4>.ChangeCapacity
	*/

	// RVA: -1 Offset: -1
	public void CopyFrom(ObiNativeList<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1C0C Offset: 0x28E1C0C VA: 0x28E1C0C
	|-ObiNativeList<Aabb>.CopyFrom
	|
	|-RVA: 0x28E2F58 Offset: 0x28E2F58 VA: 0x28E2F58
	|-ObiNativeList<AffineTransform>.CopyFrom
	|
	|-RVA: 0x28E4314 Offset: 0x28E4314 VA: 0x28E4314
	|-ObiNativeList<BIHNode>.CopyFrom
	|
	|-RVA: 0x28E56A8 Offset: 0x28E56A8 VA: 0x28E56A8
	|-ObiNativeList<CellSpan>.CopyFrom
	|
	|-RVA: 0x28E6A14 Offset: 0x28E6A14 VA: 0x28E6A14
	|-ObiNativeList<ColliderRigidbody>.CopyFrom
	|
	|-RVA: 0x28E7E1C Offset: 0x28E7E1C VA: 0x28E7E1C
	|-ObiNativeList<ColliderShape>.CopyFrom
	|
	|-RVA: 0x28E91C0 Offset: 0x28E91C0 VA: 0x28E91C0
	|-ObiNativeList<CollisionMaterial>.CopyFrom
	|
	|-RVA: 0x28EA50C Offset: 0x28EA50C VA: 0x28EA50C
	|-ObiNativeList<DFNode>.CopyFrom
	|
	|-RVA: 0x28EB870 Offset: 0x28EB870 VA: 0x28EB870
	|-ObiNativeList<DistanceFieldHeader>.CopyFrom
	|
	|-RVA: 0x28ECB0C Offset: 0x28ECB0C VA: 0x28ECB0C
	|-ObiNativeList<Edge>.CopyFrom
	|
	|-RVA: 0x28EDEDC Offset: 0x28EDEDC VA: 0x28EDEDC
	|-ObiNativeList<EdgeMeshHeader>.CopyFrom
	|
	|-RVA: 0x28EF230 Offset: 0x28EF230 VA: 0x28EF230
	|-ObiNativeList<HeightFieldHeader>.CopyFrom
	|
	|-RVA: 0x28F04C8 Offset: 0x28F04C8 VA: 0x28F04C8
	|-ObiNativeList<Triangle>.CopyFrom
	|
	|-RVA: 0x28F1890 Offset: 0x28F1890 VA: 0x28F1890
	|-ObiNativeList<TriangleMeshHeader>.CopyFrom
	|
	|-RVA: 0x28F2BE8 Offset: 0x28F2BE8 VA: 0x28F2BE8
	|-ObiNativeList<VInt4>.CopyFrom
	|
	|-RVA: 0x28F3ED0 Offset: 0x28F3ED0 VA: 0x28F3ED0
	|-ObiNativeList<Oni.Contact>.CopyFrom
	|
	|-RVA: 0x28F5280 Offset: 0x28F5280 VA: 0x28F5280
	|-ObiNativeList<int>.CopyFrom
	|
	|-RVA: 0x28F6474 Offset: 0x28F6474 VA: 0x28F6474
	|-ObiNativeList<IntPtr>.CopyFrom
	|
	|-RVA: 0x25C9A78 Offset: 0x25C9A78 VA: 0x25C9A78
	|-ObiNativeList<float>.CopyFrom
	|
	|-RVA: 0x25CAC58 Offset: 0x25CAC58 VA: 0x25CAC58
	|-ObiNativeList<Quaternion>.CopyFrom
	|
	|-RVA: 0x25CBEA0 Offset: 0x25CBEA0 VA: 0x25CBEA0
	|-ObiNativeList<Vector2>.CopyFrom
	|
	|-RVA: 0x25CD098 Offset: 0x25CD098 VA: 0x25CD098
	|-ObiNativeList<Vector3>.CopyFrom
	|
	|-RVA: 0x25CE2CC Offset: 0x25CE2CC VA: 0x25CE2CC
	|-ObiNativeList<Vector4>.CopyFrom
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1CF8 Offset: 0x28E1CF8 VA: 0x28E1CF8
	|-ObiNativeList<Aabb>.Clear
	|
	|-RVA: 0x28E3044 Offset: 0x28E3044 VA: 0x28E3044
	|-ObiNativeList<AffineTransform>.Clear
	|
	|-RVA: 0x28E4400 Offset: 0x28E4400 VA: 0x28E4400
	|-ObiNativeList<BIHNode>.Clear
	|
	|-RVA: 0x28E5794 Offset: 0x28E5794 VA: 0x28E5794
	|-ObiNativeList<CellSpan>.Clear
	|
	|-RVA: 0x28E6B00 Offset: 0x28E6B00 VA: 0x28E6B00
	|-ObiNativeList<ColliderRigidbody>.Clear
	|
	|-RVA: 0x28E7F08 Offset: 0x28E7F08 VA: 0x28E7F08
	|-ObiNativeList<ColliderShape>.Clear
	|
	|-RVA: 0x28E92AC Offset: 0x28E92AC VA: 0x28E92AC
	|-ObiNativeList<CollisionMaterial>.Clear
	|
	|-RVA: 0x28EA5F8 Offset: 0x28EA5F8 VA: 0x28EA5F8
	|-ObiNativeList<DFNode>.Clear
	|
	|-RVA: 0x28EB95C Offset: 0x28EB95C VA: 0x28EB95C
	|-ObiNativeList<DistanceFieldHeader>.Clear
	|
	|-RVA: 0x28ECBF8 Offset: 0x28ECBF8 VA: 0x28ECBF8
	|-ObiNativeList<Edge>.Clear
	|
	|-RVA: 0x28EDFC8 Offset: 0x28EDFC8 VA: 0x28EDFC8
	|-ObiNativeList<EdgeMeshHeader>.Clear
	|
	|-RVA: 0x28EF31C Offset: 0x28EF31C VA: 0x28EF31C
	|-ObiNativeList<HeightFieldHeader>.Clear
	|
	|-RVA: 0x28F05B4 Offset: 0x28F05B4 VA: 0x28F05B4
	|-ObiNativeList<Triangle>.Clear
	|
	|-RVA: 0x28F197C Offset: 0x28F197C VA: 0x28F197C
	|-ObiNativeList<TriangleMeshHeader>.Clear
	|
	|-RVA: 0x28F2CD4 Offset: 0x28F2CD4 VA: 0x28F2CD4
	|-ObiNativeList<VInt4>.Clear
	|
	|-RVA: 0x28F3FBC Offset: 0x28F3FBC VA: 0x28F3FBC
	|-ObiNativeList<Oni.Contact>.Clear
	|
	|-RVA: 0x28F536C Offset: 0x28F536C VA: 0x28F536C
	|-ObiNativeList<int>.Clear
	|
	|-RVA: 0x28F6560 Offset: 0x28F6560 VA: 0x28F6560
	|-ObiNativeList<IntPtr>.Clear
	|
	|-RVA: 0x25C9B64 Offset: 0x25C9B64 VA: 0x25C9B64
	|-ObiNativeList<float>.Clear
	|
	|-RVA: 0x25CAD44 Offset: 0x25CAD44 VA: 0x25CAD44
	|-ObiNativeList<Quaternion>.Clear
	|
	|-RVA: 0x25CBF8C Offset: 0x25CBF8C VA: 0x25CBF8C
	|-ObiNativeList<Vector2>.Clear
	|
	|-RVA: 0x25CD184 Offset: 0x25CD184 VA: 0x25CD184
	|-ObiNativeList<Vector3>.Clear
	|
	|-RVA: 0x25CE3B8 Offset: 0x25CE3B8 VA: 0x25CE3B8
	|-ObiNativeList<Vector4>.Clear
	*/

	// RVA: -1 Offset: -1
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1D00 Offset: 0x28E1D00 VA: 0x28E1D00
	|-ObiNativeList<Aabb>.Add
	|
	|-RVA: 0x28E304C Offset: 0x28E304C VA: 0x28E304C
	|-ObiNativeList<AffineTransform>.Add
	|
	|-RVA: 0x28E4408 Offset: 0x28E4408 VA: 0x28E4408
	|-ObiNativeList<BIHNode>.Add
	|
	|-RVA: 0x28E579C Offset: 0x28E579C VA: 0x28E579C
	|-ObiNativeList<CellSpan>.Add
	|
	|-RVA: 0x28E6B08 Offset: 0x28E6B08 VA: 0x28E6B08
	|-ObiNativeList<ColliderRigidbody>.Add
	|
	|-RVA: 0x28E7F10 Offset: 0x28E7F10 VA: 0x28E7F10
	|-ObiNativeList<ColliderShape>.Add
	|
	|-RVA: 0x28E92B4 Offset: 0x28E92B4 VA: 0x28E92B4
	|-ObiNativeList<CollisionMaterial>.Add
	|
	|-RVA: 0x28EA600 Offset: 0x28EA600 VA: 0x28EA600
	|-ObiNativeList<DFNode>.Add
	|
	|-RVA: 0x28EB964 Offset: 0x28EB964 VA: 0x28EB964
	|-ObiNativeList<DistanceFieldHeader>.Add
	|
	|-RVA: 0x28ECC00 Offset: 0x28ECC00 VA: 0x28ECC00
	|-ObiNativeList<Edge>.Add
	|
	|-RVA: 0x28EDFD0 Offset: 0x28EDFD0 VA: 0x28EDFD0
	|-ObiNativeList<EdgeMeshHeader>.Add
	|
	|-RVA: 0x28EF324 Offset: 0x28EF324 VA: 0x28EF324
	|-ObiNativeList<HeightFieldHeader>.Add
	|
	|-RVA: 0x28F05BC Offset: 0x28F05BC VA: 0x28F05BC
	|-ObiNativeList<Triangle>.Add
	|
	|-RVA: 0x28F1984 Offset: 0x28F1984 VA: 0x28F1984
	|-ObiNativeList<TriangleMeshHeader>.Add
	|
	|-RVA: 0x28F2CDC Offset: 0x28F2CDC VA: 0x28F2CDC
	|-ObiNativeList<VInt4>.Add
	|
	|-RVA: 0x28F3FC4 Offset: 0x28F3FC4 VA: 0x28F3FC4
	|-ObiNativeList<Oni.Contact>.Add
	|
	|-RVA: 0x28F5374 Offset: 0x28F5374 VA: 0x28F5374
	|-ObiNativeList<int>.Add
	|
	|-RVA: 0x28F6568 Offset: 0x28F6568 VA: 0x28F6568
	|-ObiNativeList<IntPtr>.Add
	|
	|-RVA: 0x25C9B6C Offset: 0x25C9B6C VA: 0x25C9B6C
	|-ObiNativeList<float>.Add
	|
	|-RVA: 0x25CAD4C Offset: 0x25CAD4C VA: 0x25CAD4C
	|-ObiNativeList<Quaternion>.Add
	|
	|-RVA: 0x25CBF94 Offset: 0x25CBF94 VA: 0x25CBF94
	|-ObiNativeList<Vector2>.Add
	|
	|-RVA: 0x25CD18C Offset: 0x25CD18C VA: 0x25CD18C
	|-ObiNativeList<Vector3>.Add
	|
	|-RVA: 0x25CE3C0 Offset: 0x25CE3C0 VA: 0x25CE3C0
	|-ObiNativeList<Vector4>.Add
	*/

	// RVA: -1 Offset: -1
	public void AddRange(IEnumerable<T> enumerable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E1D94 Offset: 0x28E1D94 VA: 0x28E1D94
	|-ObiNativeList<Aabb>.AddRange
	|
	|-RVA: 0x28E30F0 Offset: 0x28E30F0 VA: 0x28E30F0
	|-ObiNativeList<AffineTransform>.AddRange
	|
	|-RVA: 0x28E44AC Offset: 0x28E44AC VA: 0x28E44AC
	|-ObiNativeList<BIHNode>.AddRange
	|
	|-RVA: 0x28E5830 Offset: 0x28E5830 VA: 0x28E5830
	|-ObiNativeList<CellSpan>.AddRange
	|
	|-RVA: 0x28E6BB8 Offset: 0x28E6BB8 VA: 0x28E6BB8
	|-ObiNativeList<ColliderRigidbody>.AddRange
	|
	|-RVA: 0x28E7FB4 Offset: 0x28E7FB4 VA: 0x28E7FB4
	|-ObiNativeList<ColliderShape>.AddRange
	|
	|-RVA: 0x28E9348 Offset: 0x28E9348 VA: 0x28E9348
	|-ObiNativeList<CollisionMaterial>.AddRange
	|
	|-RVA: 0x28EA6A4 Offset: 0x28EA6A4 VA: 0x28EA6A4
	|-ObiNativeList<DFNode>.AddRange
	|
	|-RVA: 0x28EB9D8 Offset: 0x28EB9D8 VA: 0x28EB9D8
	|-ObiNativeList<DistanceFieldHeader>.AddRange
	|
	|-RVA: 0x28ECCA4 Offset: 0x28ECCA4 VA: 0x28ECCA4
	|-ObiNativeList<Edge>.AddRange
	|
	|-RVA: 0x28EE074 Offset: 0x28EE074 VA: 0x28EE074
	|-ObiNativeList<EdgeMeshHeader>.AddRange
	|
	|-RVA: 0x28EF398 Offset: 0x28EF398 VA: 0x28EF398
	|-ObiNativeList<HeightFieldHeader>.AddRange
	|
	|-RVA: 0x28F0660 Offset: 0x28F0660 VA: 0x28F0660
	|-ObiNativeList<Triangle>.AddRange
	|
	|-RVA: 0x28F1A28 Offset: 0x28F1A28 VA: 0x28F1A28
	|-ObiNativeList<TriangleMeshHeader>.AddRange
	|
	|-RVA: 0x28F2D58 Offset: 0x28F2D58 VA: 0x28F2D58
	|-ObiNativeList<VInt4>.AddRange
	|
	|-RVA: 0x28F4074 Offset: 0x28F4074 VA: 0x28F4074
	|-ObiNativeList<Oni.Contact>.AddRange
	|
	|-RVA: 0x28F53E8 Offset: 0x28F53E8 VA: 0x28F53E8
	|-ObiNativeList<int>.AddRange
	|
	|-RVA: 0x28F65DC Offset: 0x28F65DC VA: 0x28F65DC
	|-ObiNativeList<IntPtr>.AddRange
	|
	|-RVA: 0x25C9BE0 Offset: 0x25C9BE0 VA: 0x25C9BE0
	|-ObiNativeList<float>.AddRange
	|
	|-RVA: 0x25CADE0 Offset: 0x25CADE0 VA: 0x25CADE0
	|-ObiNativeList<Quaternion>.AddRange
	|
	|-RVA: 0x25CC010 Offset: 0x25CC010 VA: 0x25CC010
	|-ObiNativeList<Vector2>.AddRange
	|
	|-RVA: 0x25CD218 Offset: 0x25CD218 VA: 0x25CD218
	|-ObiNativeList<Vector3>.AddRange
	|
	|-RVA: 0x25CE454 Offset: 0x25CE454 VA: 0x25CE454
	|-ObiNativeList<Vector4>.AddRange
	*/

	// RVA: -1 Offset: -1
	public void RemoveRange(int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E21AC Offset: 0x28E21AC VA: 0x28E21AC
	|-ObiNativeList<Aabb>.RemoveRange
	|
	|-RVA: 0x28E3510 Offset: 0x28E3510 VA: 0x28E3510
	|-ObiNativeList<AffineTransform>.RemoveRange
	|
	|-RVA: 0x28E48CC Offset: 0x28E48CC VA: 0x28E48CC
	|-ObiNativeList<BIHNode>.RemoveRange
	|
	|-RVA: 0x28E5C48 Offset: 0x28E5C48 VA: 0x28E5C48
	|-ObiNativeList<CellSpan>.RemoveRange
	|
	|-RVA: 0x28E6FE0 Offset: 0x28E6FE0 VA: 0x28E6FE0
	|-ObiNativeList<ColliderRigidbody>.RemoveRange
	|
	|-RVA: 0x28E83D4 Offset: 0x28E83D4 VA: 0x28E83D4
	|-ObiNativeList<ColliderShape>.RemoveRange
	|
	|-RVA: 0x28E9760 Offset: 0x28E9760 VA: 0x28E9760
	|-ObiNativeList<CollisionMaterial>.RemoveRange
	|
	|-RVA: 0x28EAAC4 Offset: 0x28EAAC4 VA: 0x28EAAC4
	|-ObiNativeList<DFNode>.RemoveRange
	|
	|-RVA: 0x28EBDD0 Offset: 0x28EBDD0 VA: 0x28EBDD0
	|-ObiNativeList<DistanceFieldHeader>.RemoveRange
	|
	|-RVA: 0x28ED0C8 Offset: 0x28ED0C8 VA: 0x28ED0C8
	|-ObiNativeList<Edge>.RemoveRange
	|
	|-RVA: 0x28EE494 Offset: 0x28EE494 VA: 0x28EE494
	|-ObiNativeList<EdgeMeshHeader>.RemoveRange
	|
	|-RVA: 0x28EF790 Offset: 0x28EF790 VA: 0x28EF790
	|-ObiNativeList<HeightFieldHeader>.RemoveRange
	|
	|-RVA: 0x28F0A80 Offset: 0x28F0A80 VA: 0x28F0A80
	|-ObiNativeList<Triangle>.RemoveRange
	|
	|-RVA: 0x28F1E48 Offset: 0x28F1E48 VA: 0x28F1E48
	|-ObiNativeList<TriangleMeshHeader>.RemoveRange
	|
	|-RVA: 0x28F315C Offset: 0x28F315C VA: 0x28F315C
	|-ObiNativeList<VInt4>.RemoveRange
	|
	|-RVA: 0x28F449C Offset: 0x28F449C VA: 0x28F449C
	|-ObiNativeList<Oni.Contact>.RemoveRange
	|
	|-RVA: 0x28F57E0 Offset: 0x28F57E0 VA: 0x28F57E0
	|-ObiNativeList<int>.RemoveRange
	|
	|-RVA: 0x28F69D4 Offset: 0x28F69D4 VA: 0x28F69D4
	|-ObiNativeList<IntPtr>.RemoveRange
	|
	|-RVA: 0x25C9FD4 Offset: 0x25C9FD4 VA: 0x25C9FD4
	|-ObiNativeList<float>.RemoveRange
	|
	|-RVA: 0x25CB1D4 Offset: 0x25CB1D4 VA: 0x25CB1D4
	|-ObiNativeList<Quaternion>.RemoveRange
	|
	|-RVA: 0x25CC404 Offset: 0x25CC404 VA: 0x25CC404
	|-ObiNativeList<Vector2>.RemoveRange
	|
	|-RVA: 0x25CD60C Offset: 0x25CD60C VA: 0x25CD60C
	|-ObiNativeList<Vector3>.RemoveRange
	|
	|-RVA: 0x25CE848 Offset: 0x25CE848 VA: 0x25CE848
	|-ObiNativeList<Vector4>.RemoveRange
	*/

	// RVA: -1 Offset: -1
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E22E8 Offset: 0x28E22E8 VA: 0x28E22E8
	|-ObiNativeList<Aabb>.RemoveAt
	|
	|-RVA: 0x28E3654 Offset: 0x28E3654 VA: 0x28E3654
	|-ObiNativeList<AffineTransform>.RemoveAt
	|
	|-RVA: 0x28E4A10 Offset: 0x28E4A10 VA: 0x28E4A10
	|-ObiNativeList<BIHNode>.RemoveAt
	|
	|-RVA: 0x28E5D84 Offset: 0x28E5D84 VA: 0x28E5D84
	|-ObiNativeList<CellSpan>.RemoveAt
	|
	|-RVA: 0x28E712C Offset: 0x28E712C VA: 0x28E712C
	|-ObiNativeList<ColliderRigidbody>.RemoveAt
	|
	|-RVA: 0x28E8518 Offset: 0x28E8518 VA: 0x28E8518
	|-ObiNativeList<ColliderShape>.RemoveAt
	|
	|-RVA: 0x28E989C Offset: 0x28E989C VA: 0x28E989C
	|-ObiNativeList<CollisionMaterial>.RemoveAt
	|
	|-RVA: 0x28EAC08 Offset: 0x28EAC08 VA: 0x28EAC08
	|-ObiNativeList<DFNode>.RemoveAt
	|
	|-RVA: 0x28EBEF4 Offset: 0x28EBEF4 VA: 0x28EBEF4
	|-ObiNativeList<DistanceFieldHeader>.RemoveAt
	|
	|-RVA: 0x28ED210 Offset: 0x28ED210 VA: 0x28ED210
	|-ObiNativeList<Edge>.RemoveAt
	|
	|-RVA: 0x28EE5D8 Offset: 0x28EE5D8 VA: 0x28EE5D8
	|-ObiNativeList<EdgeMeshHeader>.RemoveAt
	|
	|-RVA: 0x28EF8B4 Offset: 0x28EF8B4 VA: 0x28EF8B4
	|-ObiNativeList<HeightFieldHeader>.RemoveAt
	|
	|-RVA: 0x28F0BC4 Offset: 0x28F0BC4 VA: 0x28F0BC4
	|-ObiNativeList<Triangle>.RemoveAt
	|
	|-RVA: 0x28F1F8C Offset: 0x28F1F8C VA: 0x28F1F8C
	|-ObiNativeList<TriangleMeshHeader>.RemoveAt
	|
	|-RVA: 0x28F3284 Offset: 0x28F3284 VA: 0x28F3284
	|-ObiNativeList<VInt4>.RemoveAt
	|
	|-RVA: 0x28F45E8 Offset: 0x28F45E8 VA: 0x28F45E8
	|-ObiNativeList<Oni.Contact>.RemoveAt
	|
	|-RVA: 0x28F5904 Offset: 0x28F5904 VA: 0x28F5904
	|-ObiNativeList<int>.RemoveAt
	|
	|-RVA: 0x28F6AF8 Offset: 0x28F6AF8 VA: 0x28F6AF8
	|-ObiNativeList<IntPtr>.RemoveAt
	|
	|-RVA: 0x25CA0F4 Offset: 0x25CA0F4 VA: 0x25CA0F4
	|-ObiNativeList<float>.RemoveAt
	|
	|-RVA: 0x25CB2F4 Offset: 0x25CB2F4 VA: 0x25CB2F4
	|-ObiNativeList<Quaternion>.RemoveAt
	|
	|-RVA: 0x25CC524 Offset: 0x25CC524 VA: 0x25CC524
	|-ObiNativeList<Vector2>.RemoveAt
	|
	|-RVA: 0x25CD72C Offset: 0x25CD72C VA: 0x25CD72C
	|-ObiNativeList<Vector3>.RemoveAt
	|
	|-RVA: 0x25CE968 Offset: 0x25CE968 VA: 0x25CE968
	|-ObiNativeList<Vector4>.RemoveAt
	*/

	// RVA: -1 Offset: -1
	public bool ResizeUninitialized(int newCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E2414 Offset: 0x28E2414 VA: 0x28E2414
	|-ObiNativeList<Aabb>.ResizeUninitialized
	|
	|-RVA: 0x28E3788 Offset: 0x28E3788 VA: 0x28E3788
	|-ObiNativeList<AffineTransform>.ResizeUninitialized
	|
	|-RVA: 0x28E4B44 Offset: 0x28E4B44 VA: 0x28E4B44
	|-ObiNativeList<BIHNode>.ResizeUninitialized
	|
	|-RVA: 0x28E5EB0 Offset: 0x28E5EB0 VA: 0x28E5EB0
	|-ObiNativeList<CellSpan>.ResizeUninitialized
	|
	|-RVA: 0x28E7270 Offset: 0x28E7270 VA: 0x28E7270
	|-ObiNativeList<ColliderRigidbody>.ResizeUninitialized
	|
	|-RVA: 0x28E864C Offset: 0x28E864C VA: 0x28E864C
	|-ObiNativeList<ColliderShape>.ResizeUninitialized
	|
	|-RVA: 0x28E99C8 Offset: 0x28E99C8 VA: 0x28E99C8
	|-ObiNativeList<CollisionMaterial>.ResizeUninitialized
	|
	|-RVA: 0x28EAD3C Offset: 0x28EAD3C VA: 0x28EAD3C
	|-ObiNativeList<DFNode>.ResizeUninitialized
	|
	|-RVA: 0x28EC008 Offset: 0x28EC008 VA: 0x28EC008
	|-ObiNativeList<DistanceFieldHeader>.ResizeUninitialized
	|
	|-RVA: 0x28ED348 Offset: 0x28ED348 VA: 0x28ED348
	|-ObiNativeList<Edge>.ResizeUninitialized
	|
	|-RVA: 0x28EE70C Offset: 0x28EE70C VA: 0x28EE70C
	|-ObiNativeList<EdgeMeshHeader>.ResizeUninitialized
	|
	|-RVA: 0x28EF9C8 Offset: 0x28EF9C8 VA: 0x28EF9C8
	|-ObiNativeList<HeightFieldHeader>.ResizeUninitialized
	|
	|-RVA: 0x28F0CF8 Offset: 0x28F0CF8 VA: 0x28F0CF8
	|-ObiNativeList<Triangle>.ResizeUninitialized
	|
	|-RVA: 0x28F20C0 Offset: 0x28F20C0 VA: 0x28F20C0
	|-ObiNativeList<TriangleMeshHeader>.ResizeUninitialized
	|
	|-RVA: 0x28F339C Offset: 0x28F339C VA: 0x28F339C
	|-ObiNativeList<VInt4>.ResizeUninitialized
	|
	|-RVA: 0x28F472C Offset: 0x28F472C VA: 0x28F472C
	|-ObiNativeList<Oni.Contact>.ResizeUninitialized
	|
	|-RVA: 0x28F5A18 Offset: 0x28F5A18 VA: 0x28F5A18
	|-ObiNativeList<int>.ResizeUninitialized
	|
	|-RVA: 0x28F6C0C Offset: 0x28F6C0C VA: 0x28F6C0C
	|-ObiNativeList<IntPtr>.ResizeUninitialized
	|
	|-RVA: 0x25CA204 Offset: 0x25CA204 VA: 0x25CA204
	|-ObiNativeList<float>.ResizeUninitialized
	|
	|-RVA: 0x25CB404 Offset: 0x25CB404 VA: 0x25CB404
	|-ObiNativeList<Quaternion>.ResizeUninitialized
	|
	|-RVA: 0x25CC634 Offset: 0x25CC634 VA: 0x25CC634
	|-ObiNativeList<Vector2>.ResizeUninitialized
	|
	|-RVA: 0x25CD83C Offset: 0x25CD83C VA: 0x25CD83C
	|-ObiNativeList<Vector3>.ResizeUninitialized
	|
	|-RVA: 0x25CEA78 Offset: 0x25CEA78 VA: 0x25CEA78
	|-ObiNativeList<Vector4>.ResizeUninitialized
	*/

	// RVA: -1 Offset: -1
	public bool ResizeInitialized(int newCount, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E24C4 Offset: 0x28E24C4 VA: 0x28E24C4
	|-ObiNativeList<Aabb>.ResizeInitialized
	|
	|-RVA: 0x28E3838 Offset: 0x28E3838 VA: 0x28E3838
	|-ObiNativeList<AffineTransform>.ResizeInitialized
	|
	|-RVA: 0x28E4BF4 Offset: 0x28E4BF4 VA: 0x28E4BF4
	|-ObiNativeList<BIHNode>.ResizeInitialized
	|
	|-RVA: 0x28E5F60 Offset: 0x28E5F60 VA: 0x28E5F60
	|-ObiNativeList<CellSpan>.ResizeInitialized
	|
	|-RVA: 0x28E7320 Offset: 0x28E7320 VA: 0x28E7320
	|-ObiNativeList<ColliderRigidbody>.ResizeInitialized
	|
	|-RVA: 0x28E86FC Offset: 0x28E86FC VA: 0x28E86FC
	|-ObiNativeList<ColliderShape>.ResizeInitialized
	|
	|-RVA: 0x28E9A78 Offset: 0x28E9A78 VA: 0x28E9A78
	|-ObiNativeList<CollisionMaterial>.ResizeInitialized
	|
	|-RVA: 0x28EADEC Offset: 0x28EADEC VA: 0x28EADEC
	|-ObiNativeList<DFNode>.ResizeInitialized
	|
	|-RVA: 0x28EC0B8 Offset: 0x28EC0B8 VA: 0x28EC0B8
	|-ObiNativeList<DistanceFieldHeader>.ResizeInitialized
	|
	|-RVA: 0x28ED3F8 Offset: 0x28ED3F8 VA: 0x28ED3F8
	|-ObiNativeList<Edge>.ResizeInitialized
	|
	|-RVA: 0x28EE7BC Offset: 0x28EE7BC VA: 0x28EE7BC
	|-ObiNativeList<EdgeMeshHeader>.ResizeInitialized
	|
	|-RVA: 0x28EFA78 Offset: 0x28EFA78 VA: 0x28EFA78
	|-ObiNativeList<HeightFieldHeader>.ResizeInitialized
	|
	|-RVA: 0x28F0DA8 Offset: 0x28F0DA8 VA: 0x28F0DA8
	|-ObiNativeList<Triangle>.ResizeInitialized
	|
	|-RVA: 0x28F2170 Offset: 0x28F2170 VA: 0x28F2170
	|-ObiNativeList<TriangleMeshHeader>.ResizeInitialized
	|
	|-RVA: 0x28F344C Offset: 0x28F344C VA: 0x28F344C
	|-ObiNativeList<VInt4>.ResizeInitialized
	|
	|-RVA: 0x28F47DC Offset: 0x28F47DC VA: 0x28F47DC
	|-ObiNativeList<Oni.Contact>.ResizeInitialized
	|
	|-RVA: 0x28F5AC8 Offset: 0x28F5AC8 VA: 0x28F5AC8
	|-ObiNativeList<int>.ResizeInitialized
	|
	|-RVA: 0x28F6CBC Offset: 0x28F6CBC VA: 0x28F6CBC
	|-ObiNativeList<IntPtr>.ResizeInitialized
	|
	|-RVA: 0x25CA2B4 Offset: 0x25CA2B4 VA: 0x25CA2B4
	|-ObiNativeList<float>.ResizeInitialized
	|
	|-RVA: 0x25CB4B4 Offset: 0x25CB4B4 VA: 0x25CB4B4
	|-ObiNativeList<Quaternion>.ResizeInitialized
	|
	|-RVA: 0x25CC6E4 Offset: 0x25CC6E4 VA: 0x25CC6E4
	|-ObiNativeList<Vector2>.ResizeInitialized
	|
	|-RVA: 0x25CD8EC Offset: 0x25CD8EC VA: 0x25CD8EC
	|-ObiNativeList<Vector3>.ResizeInitialized
	|
	|-RVA: 0x25CEB28 Offset: 0x25CEB28 VA: 0x25CEB28
	|-ObiNativeList<Vector4>.ResizeInitialized
	*/

	// RVA: -1 Offset: -1
	protected bool EnsureCapacity(int min) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E25A8 Offset: 0x28E25A8 VA: 0x28E25A8
	|-ObiNativeList<Aabb>.EnsureCapacity
	|
	|-RVA: 0x28E392C Offset: 0x28E392C VA: 0x28E392C
	|-ObiNativeList<AffineTransform>.EnsureCapacity
	|
	|-RVA: 0x28E4CE8 Offset: 0x28E4CE8 VA: 0x28E4CE8
	|-ObiNativeList<BIHNode>.EnsureCapacity
	|
	|-RVA: 0x28E6044 Offset: 0x28E6044 VA: 0x28E6044
	|-ObiNativeList<CellSpan>.EnsureCapacity
	|
	|-RVA: 0x28E741C Offset: 0x28E741C VA: 0x28E741C
	|-ObiNativeList<ColliderRigidbody>.EnsureCapacity
	|
	|-RVA: 0x28E87F0 Offset: 0x28E87F0 VA: 0x28E87F0
	|-ObiNativeList<ColliderShape>.EnsureCapacity
	|
	|-RVA: 0x28E9B5C Offset: 0x28E9B5C VA: 0x28E9B5C
	|-ObiNativeList<CollisionMaterial>.EnsureCapacity
	|
	|-RVA: 0x28EAEE0 Offset: 0x28EAEE0 VA: 0x28EAEE0
	|-ObiNativeList<DFNode>.EnsureCapacity
	|
	|-RVA: 0x28EC180 Offset: 0x28EC180 VA: 0x28EC180
	|-ObiNativeList<DistanceFieldHeader>.EnsureCapacity
	|
	|-RVA: 0x28ED4EC Offset: 0x28ED4EC VA: 0x28ED4EC
	|-ObiNativeList<Edge>.EnsureCapacity
	|
	|-RVA: 0x28EE8B0 Offset: 0x28EE8B0 VA: 0x28EE8B0
	|-ObiNativeList<EdgeMeshHeader>.EnsureCapacity
	|
	|-RVA: 0x28EFB40 Offset: 0x28EFB40 VA: 0x28EFB40
	|-ObiNativeList<HeightFieldHeader>.EnsureCapacity
	|
	|-RVA: 0x28F0E9C Offset: 0x28F0E9C VA: 0x28F0E9C
	|-ObiNativeList<Triangle>.EnsureCapacity
	|
	|-RVA: 0x28F2264 Offset: 0x28F2264 VA: 0x28F2264
	|-ObiNativeList<TriangleMeshHeader>.EnsureCapacity
	|
	|-RVA: 0x28F351C Offset: 0x28F351C VA: 0x28F351C
	|-ObiNativeList<VInt4>.EnsureCapacity
	|
	|-RVA: 0x28F48D8 Offset: 0x28F48D8 VA: 0x28F48D8
	|-ObiNativeList<Oni.Contact>.EnsureCapacity
	|
	|-RVA: 0x28F5B90 Offset: 0x28F5B90 VA: 0x28F5B90
	|-ObiNativeList<int>.EnsureCapacity
	|
	|-RVA: 0x28F6D84 Offset: 0x28F6D84 VA: 0x28F6D84
	|-ObiNativeList<IntPtr>.EnsureCapacity
	|
	|-RVA: 0x25CA37C Offset: 0x25CA37C VA: 0x25CA37C
	|-ObiNativeList<float>.EnsureCapacity
	|
	|-RVA: 0x25CB59C Offset: 0x25CB59C VA: 0x25CB59C
	|-ObiNativeList<Quaternion>.EnsureCapacity
	|
	|-RVA: 0x25CC7B4 Offset: 0x25CC7B4 VA: 0x25CC7B4
	|-ObiNativeList<Vector2>.EnsureCapacity
	|
	|-RVA: 0x25CD9CC Offset: 0x25CD9CC VA: 0x25CD9CC
	|-ObiNativeList<Vector3>.EnsureCapacity
	|
	|-RVA: 0x25CEC10 Offset: 0x25CEC10 VA: 0x25CEC10
	|-ObiNativeList<Vector4>.EnsureCapacity
	*/

	// RVA: -1 Offset: -1
	public void WipeToZero() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E2628 Offset: 0x28E2628 VA: 0x28E2628
	|-ObiNativeList<Aabb>.WipeToZero
	|
	|-RVA: 0x28E39AC Offset: 0x28E39AC VA: 0x28E39AC
	|-ObiNativeList<AffineTransform>.WipeToZero
	|
	|-RVA: 0x28E4D68 Offset: 0x28E4D68 VA: 0x28E4D68
	|-ObiNativeList<BIHNode>.WipeToZero
	|
	|-RVA: 0x28E60C4 Offset: 0x28E60C4 VA: 0x28E60C4
	|-ObiNativeList<CellSpan>.WipeToZero
	|
	|-RVA: 0x28E749C Offset: 0x28E749C VA: 0x28E749C
	|-ObiNativeList<ColliderRigidbody>.WipeToZero
	|
	|-RVA: 0x28E8870 Offset: 0x28E8870 VA: 0x28E8870
	|-ObiNativeList<ColliderShape>.WipeToZero
	|
	|-RVA: 0x28E9BDC Offset: 0x28E9BDC VA: 0x28E9BDC
	|-ObiNativeList<CollisionMaterial>.WipeToZero
	|
	|-RVA: 0x28EAF60 Offset: 0x28EAF60 VA: 0x28EAF60
	|-ObiNativeList<DFNode>.WipeToZero
	|
	|-RVA: 0x28EC200 Offset: 0x28EC200 VA: 0x28EC200
	|-ObiNativeList<DistanceFieldHeader>.WipeToZero
	|
	|-RVA: 0x28ED56C Offset: 0x28ED56C VA: 0x28ED56C
	|-ObiNativeList<Edge>.WipeToZero
	|
	|-RVA: 0x28EE930 Offset: 0x28EE930 VA: 0x28EE930
	|-ObiNativeList<EdgeMeshHeader>.WipeToZero
	|
	|-RVA: 0x28EFBC0 Offset: 0x28EFBC0 VA: 0x28EFBC0
	|-ObiNativeList<HeightFieldHeader>.WipeToZero
	|
	|-RVA: 0x28F0F1C Offset: 0x28F0F1C VA: 0x28F0F1C
	|-ObiNativeList<Triangle>.WipeToZero
	|
	|-RVA: 0x28F22E4 Offset: 0x28F22E4 VA: 0x28F22E4
	|-ObiNativeList<TriangleMeshHeader>.WipeToZero
	|
	|-RVA: 0x28F359C Offset: 0x28F359C VA: 0x28F359C
	|-ObiNativeList<VInt4>.WipeToZero
	|
	|-RVA: 0x28F4958 Offset: 0x28F4958 VA: 0x28F4958
	|-ObiNativeList<Oni.Contact>.WipeToZero
	|
	|-RVA: 0x28F5C10 Offset: 0x28F5C10 VA: 0x28F5C10
	|-ObiNativeList<int>.WipeToZero
	|
	|-RVA: 0x28F6E04 Offset: 0x28F6E04 VA: 0x28F6E04
	|-ObiNativeList<IntPtr>.WipeToZero
	|
	|-RVA: 0x25CA3FC Offset: 0x25CA3FC VA: 0x25CA3FC
	|-ObiNativeList<float>.WipeToZero
	|
	|-RVA: 0x25CB61C Offset: 0x25CB61C VA: 0x25CB61C
	|-ObiNativeList<Quaternion>.WipeToZero
	|
	|-RVA: 0x25CC834 Offset: 0x25CC834 VA: 0x25CC834
	|-ObiNativeList<Vector2>.WipeToZero
	|
	|-RVA: 0x25CDA4C Offset: 0x25CDA4C VA: 0x25CDA4C
	|-ObiNativeList<Vector3>.WipeToZero
	|
	|-RVA: 0x25CEC90 Offset: 0x25CEC90 VA: 0x25CEC90
	|-ObiNativeList<Vector4>.WipeToZero
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E2678 Offset: 0x28E2678 VA: 0x28E2678
	|-ObiNativeList<Aabb>.ToString
	|
	|-RVA: 0x28E39FC Offset: 0x28E39FC VA: 0x28E39FC
	|-ObiNativeList<AffineTransform>.ToString
	|
	|-RVA: 0x28E4DB8 Offset: 0x28E4DB8 VA: 0x28E4DB8
	|-ObiNativeList<BIHNode>.ToString
	|
	|-RVA: 0x28E6114 Offset: 0x28E6114 VA: 0x28E6114
	|-ObiNativeList<CellSpan>.ToString
	|
	|-RVA: 0x28E74EC Offset: 0x28E74EC VA: 0x28E74EC
	|-ObiNativeList<ColliderRigidbody>.ToString
	|
	|-RVA: 0x28E88C0 Offset: 0x28E88C0 VA: 0x28E88C0
	|-ObiNativeList<ColliderShape>.ToString
	|
	|-RVA: 0x28E9C2C Offset: 0x28E9C2C VA: 0x28E9C2C
	|-ObiNativeList<CollisionMaterial>.ToString
	|
	|-RVA: 0x28EAFB0 Offset: 0x28EAFB0 VA: 0x28EAFB0
	|-ObiNativeList<DFNode>.ToString
	|
	|-RVA: 0x28EC250 Offset: 0x28EC250 VA: 0x28EC250
	|-ObiNativeList<DistanceFieldHeader>.ToString
	|
	|-RVA: 0x28ED5BC Offset: 0x28ED5BC VA: 0x28ED5BC
	|-ObiNativeList<Edge>.ToString
	|
	|-RVA: 0x28EE980 Offset: 0x28EE980 VA: 0x28EE980
	|-ObiNativeList<EdgeMeshHeader>.ToString
	|
	|-RVA: 0x28EFC10 Offset: 0x28EFC10 VA: 0x28EFC10
	|-ObiNativeList<HeightFieldHeader>.ToString
	|
	|-RVA: 0x28F0F6C Offset: 0x28F0F6C VA: 0x28F0F6C
	|-ObiNativeList<Triangle>.ToString
	|
	|-RVA: 0x28F2334 Offset: 0x28F2334 VA: 0x28F2334
	|-ObiNativeList<TriangleMeshHeader>.ToString
	|
	|-RVA: 0x28F35EC Offset: 0x28F35EC VA: 0x28F35EC
	|-ObiNativeList<VInt4>.ToString
	|
	|-RVA: 0x28F49A8 Offset: 0x28F49A8 VA: 0x28F49A8
	|-ObiNativeList<Oni.Contact>.ToString
	|
	|-RVA: 0x28F5C60 Offset: 0x28F5C60 VA: 0x28F5C60
	|-ObiNativeList<int>.ToString
	|
	|-RVA: 0x28F6E54 Offset: 0x28F6E54 VA: 0x28F6E54
	|-ObiNativeList<IntPtr>.ToString
	|
	|-RVA: 0x25CA44C Offset: 0x25CA44C VA: 0x25CA44C
	|-ObiNativeList<float>.ToString
	|
	|-RVA: 0x25CB66C Offset: 0x25CB66C VA: 0x25CB66C
	|-ObiNativeList<Quaternion>.ToString
	|
	|-RVA: 0x25CC884 Offset: 0x25CC884 VA: 0x25CC884
	|-ObiNativeList<Vector2>.ToString
	|
	|-RVA: 0x25CDA9C Offset: 0x25CDA9C VA: 0x25CDA9C
	|-ObiNativeList<Vector3>.ToString
	|
	|-RVA: 0x25CECE0 Offset: 0x25CECE0 VA: 0x25CECE0
	|-ObiNativeList<Vector4>.ToString
	*/

	// RVA: -1 Offset: -1
	public IntPtr GetIntPtr() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E27F8 Offset: 0x28E27F8 VA: 0x28E27F8
	|-ObiNativeList<Aabb>.GetIntPtr
	|
	|-RVA: 0x28E3B90 Offset: 0x28E3B90 VA: 0x28E3B90
	|-ObiNativeList<AffineTransform>.GetIntPtr
	|
	|-RVA: 0x28E4F48 Offset: 0x28E4F48 VA: 0x28E4F48
	|-ObiNativeList<BIHNode>.GetIntPtr
	|
	|-RVA: 0x28E6294 Offset: 0x28E6294 VA: 0x28E6294
	|-ObiNativeList<CellSpan>.GetIntPtr
	|
	|-RVA: 0x28E768C Offset: 0x28E768C VA: 0x28E768C
	|-ObiNativeList<ColliderRigidbody>.GetIntPtr
	|
	|-RVA: 0x28E8A54 Offset: 0x28E8A54 VA: 0x28E8A54
	|-ObiNativeList<ColliderShape>.GetIntPtr
	|
	|-RVA: 0x28E9DAC Offset: 0x28E9DAC VA: 0x28E9DAC
	|-ObiNativeList<CollisionMaterial>.GetIntPtr
	|
	|-RVA: 0x28EB144 Offset: 0x28EB144 VA: 0x28EB144
	|-ObiNativeList<DFNode>.GetIntPtr
	|
	|-RVA: 0x28EC3C4 Offset: 0x28EC3C4 VA: 0x28EC3C4
	|-ObiNativeList<DistanceFieldHeader>.GetIntPtr
	|
	|-RVA: 0x28ED754 Offset: 0x28ED754 VA: 0x28ED754
	|-ObiNativeList<Edge>.GetIntPtr
	|
	|-RVA: 0x28EEB10 Offset: 0x28EEB10 VA: 0x28EEB10
	|-ObiNativeList<EdgeMeshHeader>.GetIntPtr
	|
	|-RVA: 0x28EFD84 Offset: 0x28EFD84 VA: 0x28EFD84
	|-ObiNativeList<HeightFieldHeader>.GetIntPtr
	|
	|-RVA: 0x28F1104 Offset: 0x28F1104 VA: 0x28F1104
	|-ObiNativeList<Triangle>.GetIntPtr
	|
	|-RVA: 0x28F24C4 Offset: 0x28F24C4 VA: 0x28F24C4
	|-ObiNativeList<TriangleMeshHeader>.GetIntPtr
	|
	|-RVA: 0x28F3760 Offset: 0x28F3760 VA: 0x28F3760
	|-ObiNativeList<VInt4>.GetIntPtr
	|
	|-RVA: 0x28F4B48 Offset: 0x28F4B48 VA: 0x28F4B48
	|-ObiNativeList<Oni.Contact>.GetIntPtr
	|
	|-RVA: 0x28F5D88 Offset: 0x28F5D88 VA: 0x28F5D88
	|-ObiNativeList<int>.GetIntPtr
	|
	|-RVA: 0x28F6F7C Offset: 0x28F6F7C VA: 0x28F6F7C
	|-ObiNativeList<IntPtr>.GetIntPtr
	|
	|-RVA: 0x25CA574 Offset: 0x25CA574 VA: 0x25CA574
	|-ObiNativeList<float>.GetIntPtr
	|
	|-RVA: 0x25CB798 Offset: 0x25CB798 VA: 0x25CB798
	|-ObiNativeList<Quaternion>.GetIntPtr
	|
	|-RVA: 0x25CC9AC Offset: 0x25CC9AC VA: 0x25CC9AC
	|-ObiNativeList<Vector2>.GetIntPtr
	|
	|-RVA: 0x25CDBCC Offset: 0x25CDBCC VA: 0x25CDBCC
	|-ObiNativeList<Vector3>.GetIntPtr
	|
	|-RVA: 0x25CEE0C Offset: 0x25CEE0C VA: 0x25CEE0C
	|-ObiNativeList<Vector4>.GetIntPtr
	*/

	// RVA: -1 Offset: -1
	public void Swap(int index1, int index2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E2800 Offset: 0x28E2800 VA: 0x28E2800
	|-ObiNativeList<Aabb>.Swap
	|
	|-RVA: 0x28E3B98 Offset: 0x28E3B98 VA: 0x28E3B98
	|-ObiNativeList<AffineTransform>.Swap
	|
	|-RVA: 0x28E4F50 Offset: 0x28E4F50 VA: 0x28E4F50
	|-ObiNativeList<BIHNode>.Swap
	|
	|-RVA: 0x28E629C Offset: 0x28E629C VA: 0x28E629C
	|-ObiNativeList<CellSpan>.Swap
	|
	|-RVA: 0x28E7694 Offset: 0x28E7694 VA: 0x28E7694
	|-ObiNativeList<ColliderRigidbody>.Swap
	|
	|-RVA: 0x28E8A5C Offset: 0x28E8A5C VA: 0x28E8A5C
	|-ObiNativeList<ColliderShape>.Swap
	|
	|-RVA: 0x28E9DB4 Offset: 0x28E9DB4 VA: 0x28E9DB4
	|-ObiNativeList<CollisionMaterial>.Swap
	|
	|-RVA: 0x28EB14C Offset: 0x28EB14C VA: 0x28EB14C
	|-ObiNativeList<DFNode>.Swap
	|
	|-RVA: 0x28EC3CC Offset: 0x28EC3CC VA: 0x28EC3CC
	|-ObiNativeList<DistanceFieldHeader>.Swap
	|
	|-RVA: 0x28ED75C Offset: 0x28ED75C VA: 0x28ED75C
	|-ObiNativeList<Edge>.Swap
	|
	|-RVA: 0x28EEB18 Offset: 0x28EEB18 VA: 0x28EEB18
	|-ObiNativeList<EdgeMeshHeader>.Swap
	|
	|-RVA: 0x28EFD8C Offset: 0x28EFD8C VA: 0x28EFD8C
	|-ObiNativeList<HeightFieldHeader>.Swap
	|
	|-RVA: 0x28F110C Offset: 0x28F110C VA: 0x28F110C
	|-ObiNativeList<Triangle>.Swap
	|
	|-RVA: 0x28F24CC Offset: 0x28F24CC VA: 0x28F24CC
	|-ObiNativeList<TriangleMeshHeader>.Swap
	|
	|-RVA: 0x28F3768 Offset: 0x28F3768 VA: 0x28F3768
	|-ObiNativeList<VInt4>.Swap
	|
	|-RVA: 0x28F4B50 Offset: 0x28F4B50 VA: 0x28F4B50
	|-ObiNativeList<Oni.Contact>.Swap
	|
	|-RVA: 0x28F5D90 Offset: 0x28F5D90 VA: 0x28F5D90
	|-ObiNativeList<int>.Swap
	|
	|-RVA: 0x28F6F84 Offset: 0x28F6F84 VA: 0x28F6F84
	|-ObiNativeList<IntPtr>.Swap
	|
	|-RVA: 0x25CA57C Offset: 0x25CA57C VA: 0x25CA57C
	|-ObiNativeList<float>.Swap
	|
	|-RVA: 0x25CB7A0 Offset: 0x25CB7A0 VA: 0x25CB7A0
	|-ObiNativeList<Quaternion>.Swap
	|
	|-RVA: 0x25CC9B4 Offset: 0x25CC9B4 VA: 0x25CC9B4
	|-ObiNativeList<Vector2>.Swap
	|
	|-RVA: 0x25CDBD4 Offset: 0x25CDBD4 VA: 0x25CDBD4
	|-ObiNativeList<Vector3>.Swap
	|
	|-RVA: 0x25CEE14 Offset: 0x25CEE14 VA: 0x25CEE14
	|-ObiNativeList<Vector4>.Swap
	*/
}

// Namespace: Obi
[Serializable]
