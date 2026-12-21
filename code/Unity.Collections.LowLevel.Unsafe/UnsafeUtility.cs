// namespace: Unity.Collections.LowLevel.Unsafe
// kind: class
// source: dump.cs lines 263700-264423

public static class UnsafeUtility // TypeDefIndex: 3809
{
	// Methods

	// RVA: 0x2304F74 Offset: 0x2304F74 VA: 0x2304F74
	public static void* PinGCArrayAndGetDataAddress(Array target, out ulong gcHandle) { }

	[ThreadSafeAttribute] // RVA: 0xDB4954 Offset: 0xDB4954 VA: 0xDB4954
	// RVA: 0x2304FC4 Offset: 0x2304FC4 VA: 0x2304FC4
	private static void* PinSystemArrayAndGetAddress(object target, out ulong gcHandle) { }

	[ThreadSafeAttribute] // RVA: 0xDB4964 Offset: 0xDB4964 VA: 0xDB4964
	// RVA: 0x2305014 Offset: 0x2305014 VA: 0x2305014
	public static void ReleaseGCObject(ulong gcHandle) { }

	// RVA: -1 Offset: -1
	public static bool IsBlittable<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AAA90 Offset: 0x16AAA90 VA: 0x16AAA90
	|-UnsafeUtility.IsBlittable<int>
	*/

	[ThreadSafeAttribute] // RVA: 0xDB4974 Offset: 0xDB4974 VA: 0xDB4974
	// RVA: 0x2305054 Offset: 0x2305054 VA: 0x2305054
	public static void* Malloc(long size, int alignment, Allocator allocator) { }

	[ThreadSafeAttribute] // RVA: 0xDB4984 Offset: 0xDB4984 VA: 0xDB4984
	// RVA: 0x23050AC Offset: 0x23050AC VA: 0x23050AC
	public static void Free(void* memory, Allocator allocator) { }

	[ThreadSafeAttribute] // RVA: 0xDB4994 Offset: 0xDB4994 VA: 0xDB4994
	// RVA: 0x23050FC Offset: 0x23050FC VA: 0x23050FC
	public static void MemCpy(void* destination, void* source, long size) { }

	[ThreadSafeAttribute] // RVA: 0xDB49A4 Offset: 0xDB49A4 VA: 0xDB49A4
	// RVA: 0x2305154 Offset: 0x2305154 VA: 0x2305154
	public static void MemSet(void* destination, byte value, long size) { }

	// RVA: 0x23051AC Offset: 0x23051AC VA: 0x23051AC
	public static void MemClear(void* destination, long size) { }

	[ThreadSafeAttribute] // RVA: 0xDB49B4 Offset: 0xDB49B4 VA: 0xDB49B4
	// RVA: 0x2305200 Offset: 0x2305200 VA: 0x2305200
	public static bool IsBlittable(Type type) { }

	// RVA: 0x2305240 Offset: 0x2305240 VA: 0x2305240
	private static bool IsBlittableValueType(Type t) { }

	// RVA: 0x23052A4 Offset: 0x23052A4 VA: 0x23052A4
	private static string GetReasonForTypeNonBlittableImpl(Type t, string name) { }

	// RVA: -1 Offset: -1
	internal static bool IsGenericListBlittable<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AAB08 Offset: 0x16AAB08 VA: 0x16AAB08
	|-UnsafeUtility.IsGenericListBlittable<int>
	*/

	// RVA: -1 Offset: -1
	internal static string GetReasonForGenericListNonBlittable<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1920744 Offset: 0x1920744 VA: 0x1920744
	|-UnsafeUtility.GetReasonForGenericListNonBlittable<int>
	*/

	// RVA: -1 Offset: -1
	public static int AlignOf<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB56D0 Offset: 0x1FB56D0 VA: 0x1FB56D0
	|-UnsafeUtility.AlignOf<Aabb>
	|
	|-RVA: 0x1FB5718 Offset: 0x1FB5718 VA: 0x1FB5718
	|-UnsafeUtility.AlignOf<AffineTransform>
	|
	|-RVA: 0x1FB5760 Offset: 0x1FB5760 VA: 0x1FB5760
	|-UnsafeUtility.AlignOf<BIHNode>
	|
	|-RVA: 0x1FB57A8 Offset: 0x1FB57A8 VA: 0x1FB57A8
	|-UnsafeUtility.AlignOf<CellSpan>
	|
	|-RVA: 0x1FB57F0 Offset: 0x1FB57F0 VA: 0x1FB57F0
	|-UnsafeUtility.AlignOf<ColliderRigidbody>
	|
	|-RVA: 0x1FB5838 Offset: 0x1FB5838 VA: 0x1FB5838
	|-UnsafeUtility.AlignOf<ColliderShape>
	|
	|-RVA: 0x1FB5880 Offset: 0x1FB5880 VA: 0x1FB5880
	|-UnsafeUtility.AlignOf<CollisionMaterial>
	|
	|-RVA: 0x1FB58C8 Offset: 0x1FB58C8 VA: 0x1FB58C8
	|-UnsafeUtility.AlignOf<DFNode>
	|
	|-RVA: 0x1FB5910 Offset: 0x1FB5910 VA: 0x1FB5910
	|-UnsafeUtility.AlignOf<DistanceFieldHeader>
	|
	|-RVA: 0x1FB5958 Offset: 0x1FB5958 VA: 0x1FB5958
	|-UnsafeUtility.AlignOf<Edge>
	|
	|-RVA: 0x1FB59A0 Offset: 0x1FB59A0 VA: 0x1FB59A0
	|-UnsafeUtility.AlignOf<EdgeMeshHeader>
	|
	|-RVA: 0x1FB59E8 Offset: 0x1FB59E8 VA: 0x1FB59E8
	|-UnsafeUtility.AlignOf<HeightFieldHeader>
	|
	|-RVA: 0x1FB5A30 Offset: 0x1FB5A30 VA: 0x1FB5A30
	|-UnsafeUtility.AlignOf<Triangle>
	|
	|-RVA: 0x1FB5A78 Offset: 0x1FB5A78 VA: 0x1FB5A78
	|-UnsafeUtility.AlignOf<TriangleMeshHeader>
	|
	|-RVA: 0x1FB5AC0 Offset: 0x1FB5AC0 VA: 0x1FB5AC0
	|-UnsafeUtility.AlignOf<VInt4>
	|
	|-RVA: 0x1FB5B08 Offset: 0x1FB5B08 VA: 0x1FB5B08
	|-UnsafeUtility.AlignOf<Oni.Contact>
	|
	|-RVA: 0x1FB5B50 Offset: 0x1FB5B50 VA: 0x1FB5B50
	|-UnsafeUtility.AlignOf<byte>
	|
	|-RVA: 0x1FB5B98 Offset: 0x1FB5B98 VA: 0x1FB5B98
	|-UnsafeUtility.AlignOf<int>
	|
	|-RVA: 0x1FB5BE0 Offset: 0x1FB5BE0 VA: 0x1FB5BE0
	|-UnsafeUtility.AlignOf<Int32Enum>
	|
	|-RVA: 0x1FB5C28 Offset: 0x1FB5C28 VA: 0x1FB5C28
	|-UnsafeUtility.AlignOf<IntPtr>
	|
	|-RVA: 0x1FB5C70 Offset: 0x1FB5C70 VA: 0x1FB5C70
	|-UnsafeUtility.AlignOf<float>
	|
	|-RVA: 0x1FB5CB8 Offset: 0x1FB5CB8 VA: 0x1FB5CB8
	|-UnsafeUtility.AlignOf<LightDataGI>
	|
	|-RVA: 0x1FB5D00 Offset: 0x1FB5D00 VA: 0x1FB5D00
	|-UnsafeUtility.AlignOf<Plane>
	|
	|-RVA: 0x1FB5D48 Offset: 0x1FB5D48 VA: 0x1FB5D48
	|-UnsafeUtility.AlignOf<Quaternion>
	|
	|-RVA: 0x1FB5D90 Offset: 0x1FB5D90 VA: 0x1FB5D90
	|-UnsafeUtility.AlignOf<BatchVisibility>
	|
	|-RVA: 0x1FB5DD8 Offset: 0x1FB5DD8 VA: 0x1FB5DD8
	|-UnsafeUtility.AlignOf<ShaderInput.LightData>
	|
	|-RVA: 0x1FB5E20 Offset: 0x1FB5E20 VA: 0x1FB5E20
	|-UnsafeUtility.AlignOf<ShaderInput.ShadowData>
	|
	|-RVA: 0x1FB5E68 Offset: 0x1FB5E68 VA: 0x1FB5E68
	|-UnsafeUtility.AlignOf<VisibleLight>
	|
	|-RVA: 0x1FB5EB0 Offset: 0x1FB5EB0 VA: 0x1FB5EB0
	|-UnsafeUtility.AlignOf<Vector2>
	|
	|-RVA: 0x1FB5EF8 Offset: 0x1FB5EF8 VA: 0x1FB5EF8
	|-UnsafeUtility.AlignOf<Vector3>
	|
	|-RVA: 0x1FB5F40 Offset: 0x1FB5F40 VA: 0x1FB5F40
	|-UnsafeUtility.AlignOf<Vector4>
	*/

	// RVA: -1 Offset: -1
	public static T ReadArrayElement<T>(void* source, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723884 Offset: 0x1723884 VA: 0x1723884
	|-UnsafeUtility.ReadArrayElement<int>
	|
	|-RVA: 0x17236F4 Offset: 0x17236F4 VA: 0x17236F4
	|-UnsafeUtility.ReadArrayElement<Aabb>
	|
	|-RVA: 0x1723708 Offset: 0x1723708 VA: 0x1723708
	|-UnsafeUtility.ReadArrayElement<AffineTransform>
	|
	|-RVA: 0x1723724 Offset: 0x1723724 VA: 0x1723724
	|-UnsafeUtility.ReadArrayElement<BIHNode>
	|
	|-RVA: 0x1723740 Offset: 0x1723740 VA: 0x1723740
	|-UnsafeUtility.ReadArrayElement<CellSpan>
	|
	|-RVA: 0x1723754 Offset: 0x1723754 VA: 0x1723754
	|-UnsafeUtility.ReadArrayElement<ColliderRigidbody>
	|
	|-RVA: 0x1723778 Offset: 0x1723778 VA: 0x1723778
	|-UnsafeUtility.ReadArrayElement<ColliderShape>
	|
	|-RVA: 0x1723794 Offset: 0x1723794 VA: 0x1723794
	|-UnsafeUtility.ReadArrayElement<CollisionMaterial>
	|
	|-RVA: 0x17237A8 Offset: 0x17237A8 VA: 0x17237A8
	|-UnsafeUtility.ReadArrayElement<DFNode>
	|
	|-RVA: 0x17237C4 Offset: 0x17237C4 VA: 0x17237C4
	|-UnsafeUtility.ReadArrayElement<DistanceFieldHeader>
	|
	|-RVA: 0x17237CC Offset: 0x17237CC VA: 0x17237CC
	|-UnsafeUtility.ReadArrayElement<Edge>
	|
	|-RVA: 0x17237E8 Offset: 0x17237E8 VA: 0x17237E8
	|-UnsafeUtility.ReadArrayElement<EdgeMeshHeader>
	|
	|-RVA: 0x1723804 Offset: 0x1723804 VA: 0x1723804
	|-UnsafeUtility.ReadArrayElement<HeightFieldHeader>
	|
	|-RVA: 0x172380C Offset: 0x172380C VA: 0x172380C
	|-UnsafeUtility.ReadArrayElement<Triangle>
	|
	|-RVA: 0x1723830 Offset: 0x1723830 VA: 0x1723830
	|-UnsafeUtility.ReadArrayElement<TriangleMeshHeader>
	|
	|-RVA: 0x172384C Offset: 0x172384C VA: 0x172384C
	|-UnsafeUtility.ReadArrayElement<VInt4>
	|
	|-RVA: 0x1723858 Offset: 0x1723858 VA: 0x1723858
	|-UnsafeUtility.ReadArrayElement<Oni.Contact>
	|
	|-RVA: 0x172387C Offset: 0x172387C VA: 0x172387C
	|-UnsafeUtility.ReadArrayElement<byte>
	|
	|-RVA: 0x172388C Offset: 0x172388C VA: 0x172388C
	|-UnsafeUtility.ReadArrayElement<Int32Enum>
	|
	|-RVA: 0x1723894 Offset: 0x1723894 VA: 0x1723894
	|-UnsafeUtility.ReadArrayElement<IntPtr>
	|
	|-RVA: 0x172389C Offset: 0x172389C VA: 0x172389C
	|-UnsafeUtility.ReadArrayElement<object>
	|
	|-RVA: 0x17238A4 Offset: 0x17238A4 VA: 0x17238A4
	|-UnsafeUtility.ReadArrayElement<float>
	|
	|-RVA: 0x17238AC Offset: 0x17238AC VA: 0x17238AC
	|-UnsafeUtility.ReadArrayElement<uint>
	|
	|-RVA: 0x17238B4 Offset: 0x17238B4 VA: 0x17238B4
	|-UnsafeUtility.ReadArrayElement<LightDataGI>
	|
	|-RVA: 0x17238D8 Offset: 0x17238D8 VA: 0x17238D8
	|-UnsafeUtility.ReadArrayElement<Hash128>
	|
	|-RVA: 0x17238E4 Offset: 0x17238E4 VA: 0x17238E4
	|-UnsafeUtility.ReadArrayElement<Plane>
	|
	|-RVA: 0x17238F4 Offset: 0x17238F4 VA: 0x17238F4
	|-UnsafeUtility.ReadArrayElement<Quaternion>
	|
	|-RVA: 0x1723904 Offset: 0x1723904 VA: 0x1723904
	|-UnsafeUtility.ReadArrayElement<BatchVisibility>
	|
	|-RVA: 0x1723918 Offset: 0x1723918 VA: 0x1723918
	|-UnsafeUtility.ReadArrayElement<ShaderInput.LightData>
	|
	|-RVA: 0x172393C Offset: 0x172393C VA: 0x172393C
	|-UnsafeUtility.ReadArrayElement<ShaderInput.ShadowData>
	|
	|-RVA: 0x1723960 Offset: 0x1723960 VA: 0x1723960
	|-UnsafeUtility.ReadArrayElement<VisibleLight>
	|
	|-RVA: 0x1723984 Offset: 0x1723984 VA: 0x1723984
	|-UnsafeUtility.ReadArrayElement<Vector2>
	|
	|-RVA: 0x1723990 Offset: 0x1723990 VA: 0x1723990
	|-UnsafeUtility.ReadArrayElement<Vector3>
	|
	|-RVA: 0x17239A4 Offset: 0x17239A4 VA: 0x17239A4
	|-UnsafeUtility.ReadArrayElement<Vector4>
	*/

	// RVA: -1 Offset: -1
	public static T ReadArrayElementWithStride<T>(void* source, int index, int stride) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17239B4 Offset: 0x17239B4 VA: 0x17239B4
	|-UnsafeUtility.ReadArrayElementWithStride<Aabb>
	|
	|-RVA: 0x17239C4 Offset: 0x17239C4 VA: 0x17239C4
	|-UnsafeUtility.ReadArrayElementWithStride<AffineTransform>
	|
	|-RVA: 0x17239DC Offset: 0x17239DC VA: 0x17239DC
	|-UnsafeUtility.ReadArrayElementWithStride<BIHNode>
	|
	|-RVA: 0x17239F4 Offset: 0x17239F4 VA: 0x17239F4
	|-UnsafeUtility.ReadArrayElementWithStride<CellSpan>
	|
	|-RVA: 0x1723A04 Offset: 0x1723A04 VA: 0x1723A04
	|-UnsafeUtility.ReadArrayElementWithStride<ColliderRigidbody>
	|
	|-RVA: 0x1723A24 Offset: 0x1723A24 VA: 0x1723A24
	|-UnsafeUtility.ReadArrayElementWithStride<ColliderShape>
	|
	|-RVA: 0x1723A3C Offset: 0x1723A3C VA: 0x1723A3C
	|-UnsafeUtility.ReadArrayElementWithStride<CollisionMaterial>
	|
	|-RVA: 0x1723A4C Offset: 0x1723A4C VA: 0x1723A4C
	|-UnsafeUtility.ReadArrayElementWithStride<DFNode>
	|
	|-RVA: 0x1723A64 Offset: 0x1723A64 VA: 0x1723A64
	|-UnsafeUtility.ReadArrayElementWithStride<DistanceFieldHeader>
	|
	|-RVA: 0x1723A70 Offset: 0x1723A70 VA: 0x1723A70
	|-UnsafeUtility.ReadArrayElementWithStride<Edge>
	|
	|-RVA: 0x1723A88 Offset: 0x1723A88 VA: 0x1723A88
	|-UnsafeUtility.ReadArrayElementWithStride<EdgeMeshHeader>
	|
	|-RVA: 0x1723AA0 Offset: 0x1723AA0 VA: 0x1723AA0
	|-UnsafeUtility.ReadArrayElementWithStride<HeightFieldHeader>
	|
	|-RVA: 0x1723AAC Offset: 0x1723AAC VA: 0x1723AAC
	|-UnsafeUtility.ReadArrayElementWithStride<Triangle>
	|
	|-RVA: 0x1723ACC Offset: 0x1723ACC VA: 0x1723ACC
	|-UnsafeUtility.ReadArrayElementWithStride<TriangleMeshHeader>
	|
	|-RVA: 0x1723AE4 Offset: 0x1723AE4 VA: 0x1723AE4
	|-UnsafeUtility.ReadArrayElementWithStride<VInt4>
	|
	|-RVA: 0x1723AF0 Offset: 0x1723AF0 VA: 0x1723AF0
	|-UnsafeUtility.ReadArrayElementWithStride<Oni.Contact>
	|
	|-RVA: 0x1723B10 Offset: 0x1723B10 VA: 0x1723B10
	|-UnsafeUtility.ReadArrayElementWithStride<int>
	|
	|-RVA: 0x1723B1C Offset: 0x1723B1C VA: 0x1723B1C
	|-UnsafeUtility.ReadArrayElementWithStride<IntPtr>
	|
	|-RVA: 0x1723B28 Offset: 0x1723B28 VA: 0x1723B28
	|-UnsafeUtility.ReadArrayElementWithStride<object>
	|
	|-RVA: 0x1723B34 Offset: 0x1723B34 VA: 0x1723B34
	|-UnsafeUtility.ReadArrayElementWithStride<float>
	|
	|-RVA: 0x1723B40 Offset: 0x1723B40 VA: 0x1723B40
	|-UnsafeUtility.ReadArrayElementWithStride<Quaternion>
	|
	|-RVA: 0x1723B50 Offset: 0x1723B50 VA: 0x1723B50
	|-UnsafeUtility.ReadArrayElementWithStride<Vector2>
	|
	|-RVA: 0x1723B5C Offset: 0x1723B5C VA: 0x1723B5C
	|-UnsafeUtility.ReadArrayElementWithStride<Vector3>
	|
	|-RVA: 0x1723B6C Offset: 0x1723B6C VA: 0x1723B6C
	|-UnsafeUtility.ReadArrayElementWithStride<Vector4>
	*/

	// RVA: -1 Offset: -1
	public static void WriteArrayElement<T>(void* destination, int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1934154 Offset: 0x1934154 VA: 0x1934154
	|-UnsafeUtility.WriteArrayElement<Aabb>
	|
	|-RVA: 0x1934168 Offset: 0x1934168 VA: 0x1934168
	|-UnsafeUtility.WriteArrayElement<AffineTransform>
	|
	|-RVA: 0x1934184 Offset: 0x1934184 VA: 0x1934184
	|-UnsafeUtility.WriteArrayElement<BIHNode>
	|
	|-RVA: 0x19341A0 Offset: 0x19341A0 VA: 0x19341A0
	|-UnsafeUtility.WriteArrayElement<CellSpan>
	|
	|-RVA: 0x19341B4 Offset: 0x19341B4 VA: 0x19341B4
	|-UnsafeUtility.WriteArrayElement<ColliderRigidbody>
	|
	|-RVA: 0x19341DC Offset: 0x19341DC VA: 0x19341DC
	|-UnsafeUtility.WriteArrayElement<ColliderShape>
	|
	|-RVA: 0x19341F8 Offset: 0x19341F8 VA: 0x19341F8
	|-UnsafeUtility.WriteArrayElement<CollisionMaterial>
	|
	|-RVA: 0x193420C Offset: 0x193420C VA: 0x193420C
	|-UnsafeUtility.WriteArrayElement<DFNode>
	|
	|-RVA: 0x1934228 Offset: 0x1934228 VA: 0x1934228
	|-UnsafeUtility.WriteArrayElement<DistanceFieldHeader>
	|
	|-RVA: 0x1934230 Offset: 0x1934230 VA: 0x1934230
	|-UnsafeUtility.WriteArrayElement<Edge>
	|
	|-RVA: 0x193424C Offset: 0x193424C VA: 0x193424C
	|-UnsafeUtility.WriteArrayElement<EdgeMeshHeader>
	|
	|-RVA: 0x1934268 Offset: 0x1934268 VA: 0x1934268
	|-UnsafeUtility.WriteArrayElement<HeightFieldHeader>
	|
	|-RVA: 0x1934270 Offset: 0x1934270 VA: 0x1934270
	|-UnsafeUtility.WriteArrayElement<Triangle>
	|
	|-RVA: 0x1934294 Offset: 0x1934294 VA: 0x1934294
	|-UnsafeUtility.WriteArrayElement<TriangleMeshHeader>
	|
	|-RVA: 0x19342B0 Offset: 0x19342B0 VA: 0x19342B0
	|-UnsafeUtility.WriteArrayElement<VInt4>
	|
	|-RVA: 0x19342BC Offset: 0x19342BC VA: 0x19342BC
	|-UnsafeUtility.WriteArrayElement<Oni.Contact>
	|
	|-RVA: 0x19342E4 Offset: 0x19342E4 VA: 0x19342E4
	|-UnsafeUtility.WriteArrayElement<byte>
	|
	|-RVA: 0x19342EC Offset: 0x19342EC VA: 0x19342EC
	|-UnsafeUtility.WriteArrayElement<int>
	|
	|-RVA: 0x19342F4 Offset: 0x19342F4 VA: 0x19342F4
	|-UnsafeUtility.WriteArrayElement<Int32Enum>
	|
	|-RVA: 0x19342FC Offset: 0x19342FC VA: 0x19342FC
	|-UnsafeUtility.WriteArrayElement<IntPtr>
	|
	|-RVA: 0x1934304 Offset: 0x1934304 VA: 0x1934304
	|-UnsafeUtility.WriteArrayElement<object>
	|
	|-RVA: 0x193430C Offset: 0x193430C VA: 0x193430C
	|-UnsafeUtility.WriteArrayElement<float>
	|
	|-RVA: 0x1934314 Offset: 0x1934314 VA: 0x1934314
	|-UnsafeUtility.WriteArrayElement<uint>
	|
	|-RVA: 0x193431C Offset: 0x193431C VA: 0x193431C
	|-UnsafeUtility.WriteArrayElement<LightDataGI>
	|
	|-RVA: 0x1934344 Offset: 0x1934344 VA: 0x1934344
	|-UnsafeUtility.WriteArrayElement<Plane>
	|
	|-RVA: 0x1934354 Offset: 0x1934354 VA: 0x1934354
	|-UnsafeUtility.WriteArrayElement<Quaternion>
	|
	|-RVA: 0x1934364 Offset: 0x1934364 VA: 0x1934364
	|-UnsafeUtility.WriteArrayElement<BatchVisibility>
	|
	|-RVA: 0x1934378 Offset: 0x1934378 VA: 0x1934378
	|-UnsafeUtility.WriteArrayElement<ShaderInput.LightData>
	|
	|-RVA: 0x19343A0 Offset: 0x19343A0 VA: 0x19343A0
	|-UnsafeUtility.WriteArrayElement<ShaderInput.ShadowData>
	|
	|-RVA: 0x19343C8 Offset: 0x19343C8 VA: 0x19343C8
	|-UnsafeUtility.WriteArrayElement<VisibleLight>
	|
	|-RVA: 0x19343F0 Offset: 0x19343F0 VA: 0x19343F0
	|-UnsafeUtility.WriteArrayElement<Vector2>
	|
	|-RVA: 0x19343FC Offset: 0x19343FC VA: 0x19343FC
	|-UnsafeUtility.WriteArrayElement<Vector3>
	|
	|-RVA: 0x1934410 Offset: 0x1934410 VA: 0x1934410
	|-UnsafeUtility.WriteArrayElement<Vector4>
	*/

	// RVA: -1 Offset: -1
	public static void WriteArrayElementWithStride<T>(void* destination, int index, int stride, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1934420 Offset: 0x1934420 VA: 0x1934420
	|-UnsafeUtility.WriteArrayElementWithStride<Aabb>
	|
	|-RVA: 0x1934434 Offset: 0x1934434 VA: 0x1934434
	|-UnsafeUtility.WriteArrayElementWithStride<AffineTransform>
	|
	|-RVA: 0x1934450 Offset: 0x1934450 VA: 0x1934450
	|-UnsafeUtility.WriteArrayElementWithStride<BIHNode>
	|
	|-RVA: 0x193446C Offset: 0x193446C VA: 0x193446C
	|-UnsafeUtility.WriteArrayElementWithStride<CellSpan>
	|
	|-RVA: 0x1934480 Offset: 0x1934480 VA: 0x1934480
	|-UnsafeUtility.WriteArrayElementWithStride<ColliderRigidbody>
	|
	|-RVA: 0x19344A0 Offset: 0x19344A0 VA: 0x19344A0
	|-UnsafeUtility.WriteArrayElementWithStride<ColliderShape>
	|
	|-RVA: 0x19344BC Offset: 0x19344BC VA: 0x19344BC
	|-UnsafeUtility.WriteArrayElementWithStride<CollisionMaterial>
	|
	|-RVA: 0x19344D0 Offset: 0x19344D0 VA: 0x19344D0
	|-UnsafeUtility.WriteArrayElementWithStride<DFNode>
	|
	|-RVA: 0x19344EC Offset: 0x19344EC VA: 0x19344EC
	|-UnsafeUtility.WriteArrayElementWithStride<DistanceFieldHeader>
	|
	|-RVA: 0x19344F8 Offset: 0x19344F8 VA: 0x19344F8
	|-UnsafeUtility.WriteArrayElementWithStride<Edge>
	|
	|-RVA: 0x1934514 Offset: 0x1934514 VA: 0x1934514
	|-UnsafeUtility.WriteArrayElementWithStride<EdgeMeshHeader>
	|
	|-RVA: 0x1934530 Offset: 0x1934530 VA: 0x1934530
	|-UnsafeUtility.WriteArrayElementWithStride<HeightFieldHeader>
	|
	|-RVA: 0x193453C Offset: 0x193453C VA: 0x193453C
	|-UnsafeUtility.WriteArrayElementWithStride<Triangle>
	|
	|-RVA: 0x1934560 Offset: 0x1934560 VA: 0x1934560
	|-UnsafeUtility.WriteArrayElementWithStride<TriangleMeshHeader>
	|
	|-RVA: 0x193457C Offset: 0x193457C VA: 0x193457C
	|-UnsafeUtility.WriteArrayElementWithStride<VInt4>
	|
	|-RVA: 0x1934588 Offset: 0x1934588 VA: 0x1934588
	|-UnsafeUtility.WriteArrayElementWithStride<Oni.Contact>
	|
	|-RVA: 0x19345A8 Offset: 0x19345A8 VA: 0x19345A8
	|-UnsafeUtility.WriteArrayElementWithStride<int>
	|
	|-RVA: 0x19345B4 Offset: 0x19345B4 VA: 0x19345B4
	|-UnsafeUtility.WriteArrayElementWithStride<IntPtr>
	|
	|-RVA: 0x19345C0 Offset: 0x19345C0 VA: 0x19345C0
	|-UnsafeUtility.WriteArrayElementWithStride<object>
	|
	|-RVA: 0x19345CC Offset: 0x19345CC VA: 0x19345CC
	|-UnsafeUtility.WriteArrayElementWithStride<float>
	|
	|-RVA: 0x19345D8 Offset: 0x19345D8 VA: 0x19345D8
	|-UnsafeUtility.WriteArrayElementWithStride<Quaternion>
	|
	|-RVA: 0x19345E8 Offset: 0x19345E8 VA: 0x19345E8
	|-UnsafeUtility.WriteArrayElementWithStride<Vector2>
	|
	|-RVA: 0x19345F4 Offset: 0x19345F4 VA: 0x19345F4
	|-UnsafeUtility.WriteArrayElementWithStride<Vector3>
	|
	|-RVA: 0x1934604 Offset: 0x1934604 VA: 0x1934604
	|-UnsafeUtility.WriteArrayElementWithStride<Vector4>
	*/

	// RVA: -1 Offset: -1
	public static int SizeOf<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB5F88 Offset: 0x1FB5F88 VA: 0x1FB5F88
	|-UnsafeUtility.SizeOf<Aabb>
	|
	|-RVA: 0x1FB5F90 Offset: 0x1FB5F90 VA: 0x1FB5F90
	|-UnsafeUtility.SizeOf<AffineTransform>
	|
	|-RVA: 0x1FB5F98 Offset: 0x1FB5F98 VA: 0x1FB5F98
	|-UnsafeUtility.SizeOf<BIHNode>
	|
	|-RVA: 0x1FB5FA0 Offset: 0x1FB5FA0 VA: 0x1FB5FA0
	|-UnsafeUtility.SizeOf<CellSpan>
	|
	|-RVA: 0x1FB5FA8 Offset: 0x1FB5FA8 VA: 0x1FB5FA8
	|-UnsafeUtility.SizeOf<ColliderRigidbody>
	|
	|-RVA: 0x1FB5FB0 Offset: 0x1FB5FB0 VA: 0x1FB5FB0
	|-UnsafeUtility.SizeOf<ColliderShape>
	|
	|-RVA: 0x1FB5FB8 Offset: 0x1FB5FB8 VA: 0x1FB5FB8
	|-UnsafeUtility.SizeOf<CollisionMaterial>
	|
	|-RVA: 0x1FB5FC0 Offset: 0x1FB5FC0 VA: 0x1FB5FC0
	|-UnsafeUtility.SizeOf<DFNode>
	|
	|-RVA: 0x1FB5FC8 Offset: 0x1FB5FC8 VA: 0x1FB5FC8
	|-UnsafeUtility.SizeOf<DistanceFieldHeader>
	|
	|-RVA: 0x1FB5FD0 Offset: 0x1FB5FD0 VA: 0x1FB5FD0
	|-UnsafeUtility.SizeOf<Edge>
	|
	|-RVA: 0x1FB5FD8 Offset: 0x1FB5FD8 VA: 0x1FB5FD8
	|-UnsafeUtility.SizeOf<EdgeMeshHeader>
	|
	|-RVA: 0x1FB5FE0 Offset: 0x1FB5FE0 VA: 0x1FB5FE0
	|-UnsafeUtility.SizeOf<HeightFieldHeader>
	|
	|-RVA: 0x1FB5FE8 Offset: 0x1FB5FE8 VA: 0x1FB5FE8
	|-UnsafeUtility.SizeOf<Triangle>
	|
	|-RVA: 0x1FB5FF0 Offset: 0x1FB5FF0 VA: 0x1FB5FF0
	|-UnsafeUtility.SizeOf<TriangleMeshHeader>
	|
	|-RVA: 0x1FB5FF8 Offset: 0x1FB5FF8 VA: 0x1FB5FF8
	|-UnsafeUtility.SizeOf<VInt4>
	|
	|-RVA: 0x1FB6000 Offset: 0x1FB6000 VA: 0x1FB6000
	|-UnsafeUtility.SizeOf<Oni.Contact>
	|
	|-RVA: 0x1FB6008 Offset: 0x1FB6008 VA: 0x1FB6008
	|-UnsafeUtility.SizeOf<byte>
	|
	|-RVA: 0x1FB6010 Offset: 0x1FB6010 VA: 0x1FB6010
	|-UnsafeUtility.SizeOf<int>
	|
	|-RVA: 0x1FB6018 Offset: 0x1FB6018 VA: 0x1FB6018
	|-UnsafeUtility.SizeOf<Int32Enum>
	|
	|-RVA: 0x1FB6020 Offset: 0x1FB6020 VA: 0x1FB6020
	|-UnsafeUtility.SizeOf<IntPtr>
	|
	|-RVA: 0x1FB6028 Offset: 0x1FB6028 VA: 0x1FB6028
	|-UnsafeUtility.SizeOf<float>
	|
	|-RVA: 0x1FB6030 Offset: 0x1FB6030 VA: 0x1FB6030
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Aabb>>
	|
	|-RVA: 0x1FB6038 Offset: 0x1FB6038 VA: 0x1FB6038
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<AffineTransform>>
	|
	|-RVA: 0x1FB6040 Offset: 0x1FB6040 VA: 0x1FB6040
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<BIHNode>>
	|
	|-RVA: 0x1FB6048 Offset: 0x1FB6048 VA: 0x1FB6048
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<CellSpan>>
	|
	|-RVA: 0x1FB6050 Offset: 0x1FB6050 VA: 0x1FB6050
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<ColliderRigidbody>>
	|
	|-RVA: 0x1FB6058 Offset: 0x1FB6058 VA: 0x1FB6058
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<ColliderShape>>
	|
	|-RVA: 0x1FB6060 Offset: 0x1FB6060 VA: 0x1FB6060
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<CollisionMaterial>>
	|
	|-RVA: 0x1FB6068 Offset: 0x1FB6068 VA: 0x1FB6068
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<DFNode>>
	|
	|-RVA: 0x1FB6070 Offset: 0x1FB6070 VA: 0x1FB6070
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<DistanceFieldHeader>>
	|
	|-RVA: 0x1FB6078 Offset: 0x1FB6078 VA: 0x1FB6078
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Edge>>
	|
	|-RVA: 0x1FB6080 Offset: 0x1FB6080 VA: 0x1FB6080
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<EdgeMeshHeader>>
	|
	|-RVA: 0x1FB6088 Offset: 0x1FB6088 VA: 0x1FB6088
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<HeightFieldHeader>>
	|
	|-RVA: 0x1FB6090 Offset: 0x1FB6090 VA: 0x1FB6090
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Triangle>>
	|
	|-RVA: 0x1FB6098 Offset: 0x1FB6098 VA: 0x1FB6098
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<TriangleMeshHeader>>
	|
	|-RVA: 0x1FB60A0 Offset: 0x1FB60A0 VA: 0x1FB60A0
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<VInt4>>
	|
	|-RVA: 0x1FB60A8 Offset: 0x1FB60A8 VA: 0x1FB60A8
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Oni.Contact>>
	|
	|-RVA: 0x1FB60B0 Offset: 0x1FB60B0 VA: 0x1FB60B0
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<byte>>
	|
	|-RVA: 0x1FB60B8 Offset: 0x1FB60B8 VA: 0x1FB60B8
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<int>>
	|
	|-RVA: 0x1FB60C0 Offset: 0x1FB60C0 VA: 0x1FB60C0
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Int32Enum>>
	|
	|-RVA: 0x1FB60C8 Offset: 0x1FB60C8 VA: 0x1FB60C8
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<IntPtr>>
	|
	|-RVA: 0x1FB60D0 Offset: 0x1FB60D0 VA: 0x1FB60D0
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<float>>
	|
	|-RVA: 0x1FB60D8 Offset: 0x1FB60D8 VA: 0x1FB60D8
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<LightDataGI>>
	|
	|-RVA: 0x1FB60E0 Offset: 0x1FB60E0 VA: 0x1FB60E0
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Plane>>
	|
	|-RVA: 0x1FB60E8 Offset: 0x1FB60E8 VA: 0x1FB60E8
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Quaternion>>
	|
	|-RVA: 0x1FB60F0 Offset: 0x1FB60F0 VA: 0x1FB60F0
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<BatchVisibility>>
	|
	|-RVA: 0x1FB60F8 Offset: 0x1FB60F8 VA: 0x1FB60F8
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<ShaderInput.LightData>>
	|
	|-RVA: 0x1FB6100 Offset: 0x1FB6100 VA: 0x1FB6100
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<ShaderInput.ShadowData>>
	|
	|-RVA: 0x1FB6108 Offset: 0x1FB6108 VA: 0x1FB6108
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<VisibleLight>>
	|
	|-RVA: 0x1FB6110 Offset: 0x1FB6110 VA: 0x1FB6110
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Vector2>>
	|
	|-RVA: 0x1FB6118 Offset: 0x1FB6118 VA: 0x1FB6118
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Vector3>>
	|
	|-RVA: 0x1FB6120 Offset: 0x1FB6120 VA: 0x1FB6120
	|-UnsafeUtility.SizeOf<UnsafeUtility.AlignOfHelper<Vector4>>
	|
	|-RVA: 0x1FB6128 Offset: 0x1FB6128 VA: 0x1FB6128
	|-UnsafeUtility.SizeOf<LightDataGI>
	|
	|-RVA: 0x1FB6130 Offset: 0x1FB6130 VA: 0x1FB6130
	|-UnsafeUtility.SizeOf<Plane>
	|
	|-RVA: 0x1FB6138 Offset: 0x1FB6138 VA: 0x1FB6138
	|-UnsafeUtility.SizeOf<Quaternion>
	|
	|-RVA: 0x1FB6140 Offset: 0x1FB6140 VA: 0x1FB6140
	|-UnsafeUtility.SizeOf<BatchVisibility>
	|
	|-RVA: 0x1FB6148 Offset: 0x1FB6148 VA: 0x1FB6148
	|-UnsafeUtility.SizeOf<ShaderInput.LightData>
	|
	|-RVA: 0x1FB6150 Offset: 0x1FB6150 VA: 0x1FB6150
	|-UnsafeUtility.SizeOf<ShaderInput.ShadowData>
	|
	|-RVA: 0x1FB6158 Offset: 0x1FB6158 VA: 0x1FB6158
	|-UnsafeUtility.SizeOf<VisibleLight>
	|
	|-RVA: 0x1FB6160 Offset: 0x1FB6160 VA: 0x1FB6160
	|-UnsafeUtility.SizeOf<Vector2>
	|
	|-RVA: 0x1FB6168 Offset: 0x1FB6168 VA: 0x1FB6168
	|-UnsafeUtility.SizeOf<Vector3>
	|
	|-RVA: 0x1FB6170 Offset: 0x1FB6170 VA: 0x1FB6170
	|-UnsafeUtility.SizeOf<Vector4>
	*/
}

// Namespace: 
