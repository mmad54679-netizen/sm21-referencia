// namespace: UnityEngine
// kind: class
// source: dump.cs lines 274244-274387

public sealed class ComputeBuffer : IDisposable // TypeDefIndex: 4019
{
	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public int count { get; }

	// Methods

	// RVA: 0x230DCFC Offset: 0x230DCFC VA: 0x230DCFC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x230DE30 Offset: 0x230DE30 VA: 0x230DE30 Slot: 4
	public void Dispose() { }

	// RVA: 0x230DD68 Offset: 0x230DD68 VA: 0x230DD68
	private void Dispose(bool disposing) { }

	[FreeFunctionAttribute] // RVA: 0xDB96F8 Offset: 0xDB96F8 VA: 0xDB96F8
	// RVA: 0x230DFC4 Offset: 0x230DFC4 VA: 0x230DFC4
	private static IntPtr InitBuffer(int count, int stride, ComputeBufferType type, ComputeBufferMode usage) { }

	[FreeFunctionAttribute] // RVA: 0xDB9730 Offset: 0xDB9730 VA: 0xDB9730
	// RVA: 0x230DEA4 Offset: 0x230DEA4 VA: 0x230DEA4
	private static void DestroyBuffer(ComputeBuffer buf) { }

	// RVA: 0x230E02C Offset: 0x230E02C VA: 0x230E02C
	public void .ctor(int count, int stride) { }

	// RVA: 0x230E038 Offset: 0x230E038 VA: 0x230E038
	internal void .ctor(int count, int stride, ComputeBufferType type, ComputeBufferMode usage, int stackDepth) { }

	// RVA: 0x230E158 Offset: 0x230E158 VA: 0x230E158
	public void Release() { }

	// RVA: 0x230E15C Offset: 0x230E15C VA: 0x230E15C
	public int get_count() { }

	// RVA: -1 Offset: -1
	public void SetData<T>(NativeArray<T> data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193870C Offset: 0x193870C VA: 0x193870C
	|-ComputeBuffer.SetData<ShaderInput.LightData>
	|
	|-RVA: 0x1938794 Offset: 0x1938794 VA: 0x1938794
	|-ComputeBuffer.SetData<ShaderInput.ShadowData>
	*/

	// RVA: -1 Offset: -1
	public void SetData<T>(List<T> data, int managedBufferStartIndex, int computeBufferStartIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1937E10 Offset: 0x1937E10 VA: 0x1937E10
	|-ComputeBuffer.SetData<int>
	*/

	// RVA: -1 Offset: -1
	public void SetData<T>(NativeArray<T> data, int nativeBufferStartIndex, int computeBufferStartIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1936550 Offset: 0x1936550 VA: 0x1936550
	|-ComputeBuffer.SetData<Aabb>
	|
	|-RVA: 0x19366DC Offset: 0x19366DC VA: 0x19366DC
	|-ComputeBuffer.SetData<AffineTransform>
	|
	|-RVA: 0x1936868 Offset: 0x1936868 VA: 0x1936868
	|-ComputeBuffer.SetData<BIHNode>
	|
	|-RVA: 0x19369F4 Offset: 0x19369F4 VA: 0x19369F4
	|-ComputeBuffer.SetData<CellSpan>
	|
	|-RVA: 0x1936B80 Offset: 0x1936B80 VA: 0x1936B80
	|-ComputeBuffer.SetData<ColliderRigidbody>
	|
	|-RVA: 0x1936D0C Offset: 0x1936D0C VA: 0x1936D0C
	|-ComputeBuffer.SetData<ColliderShape>
	|
	|-RVA: 0x1936E98 Offset: 0x1936E98 VA: 0x1936E98
	|-ComputeBuffer.SetData<CollisionMaterial>
	|
	|-RVA: 0x1937024 Offset: 0x1937024 VA: 0x1937024
	|-ComputeBuffer.SetData<DFNode>
	|
	|-RVA: 0x19371B0 Offset: 0x19371B0 VA: 0x19371B0
	|-ComputeBuffer.SetData<DistanceFieldHeader>
	|
	|-RVA: 0x193733C Offset: 0x193733C VA: 0x193733C
	|-ComputeBuffer.SetData<Edge>
	|
	|-RVA: 0x19374C8 Offset: 0x19374C8 VA: 0x19374C8
	|-ComputeBuffer.SetData<EdgeMeshHeader>
	|
	|-RVA: 0x1937654 Offset: 0x1937654 VA: 0x1937654
	|-ComputeBuffer.SetData<HeightFieldHeader>
	|
	|-RVA: 0x19377E0 Offset: 0x19377E0 VA: 0x19377E0
	|-ComputeBuffer.SetData<Triangle>
	|
	|-RVA: 0x193796C Offset: 0x193796C VA: 0x193796C
	|-ComputeBuffer.SetData<TriangleMeshHeader>
	|
	|-RVA: 0x1937AF8 Offset: 0x1937AF8 VA: 0x1937AF8
	|-ComputeBuffer.SetData<VInt4>
	|
	|-RVA: 0x1937C84 Offset: 0x1937C84 VA: 0x1937C84
	|-ComputeBuffer.SetData<Oni.Contact>
	|
	|-RVA: 0x19380DC Offset: 0x19380DC VA: 0x19380DC
	|-ComputeBuffer.SetData<int>
	|
	|-RVA: 0x1938268 Offset: 0x1938268 VA: 0x1938268
	|-ComputeBuffer.SetData<IntPtr>
	|
	|-RVA: 0x19383F4 Offset: 0x19383F4 VA: 0x19383F4
	|-ComputeBuffer.SetData<float>
	|
	|-RVA: 0x1938580 Offset: 0x1938580 VA: 0x1938580
	|-ComputeBuffer.SetData<Quaternion>
	|
	|-RVA: 0x193881C Offset: 0x193881C VA: 0x193881C
	|-ComputeBuffer.SetData<Vector2>
	|
	|-RVA: 0x19389A8 Offset: 0x19389A8 VA: 0x19389A8
	|-ComputeBuffer.SetData<Vector3>
	|
	|-RVA: 0x1938B34 Offset: 0x1938B34 VA: 0x1938B34
	|-ComputeBuffer.SetData<Vector4>
	*/

	[FreeFunctionAttribute] // RVA: 0xDB9768 Offset: 0xDB9768 VA: 0xDB9768
	// RVA: 0x230E19C Offset: 0x230E19C VA: 0x230E19C
	private void InternalSetNativeData(IntPtr data, int nativeBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	[FreeFunctionAttribute] // RVA: 0xDB97AC Offset: 0xDB97AC VA: 0xDB97AC
	// RVA: 0x230E21C Offset: 0x230E21C VA: 0x230E21C
	private void InternalSetData(Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDAFCA0 Offset: 0xDAFCA0 VA: 0xDAFCA0
[NativeHeaderAttribute] // RVA: 0xDAFCA0 Offset: 0xDAFCA0 VA: 0xDAFCA0
