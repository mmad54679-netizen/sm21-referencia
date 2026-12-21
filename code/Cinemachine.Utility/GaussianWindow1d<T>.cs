// namespace: Cinemachine.Utility
// kind: class
// source: dump.cs lines 360957-361205

internal abstract class GaussianWindow1d<T> // TypeDefIndex: 6287
{
	// Fields
	protected T[] mData; // 0x0
	protected float[] mKernel; // 0x0
	protected int mCurrentPos; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE0B94C Offset: 0xE0B94C VA: 0xE0B94C
	private float <Sigma>k__BackingField; // 0x0

	// Properties
	public float Sigma { get; set; }
	public int KernelSize { get; }
	public int BufferLength { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE0D0F8 Offset: 0xE0D0F8 VA: 0xE0D0F8
	// RVA: -1 Offset: -1
	public float get_Sigma() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20425D4 Offset: 0x20425D4 VA: 0x20425D4
	|-GaussianWindow1d<object>.get_Sigma
	|
	|-RVA: 0x2042BF4 Offset: 0x2042BF4 VA: 0x2042BF4
	|-GaussianWindow1d<Quaternion>.get_Sigma
	|
	|-RVA: 0x2043284 Offset: 0x2043284 VA: 0x2043284
	|-GaussianWindow1d<Vector2>.get_Sigma
	|
	|-RVA: 0x20438CC Offset: 0x20438CC VA: 0x20438CC
	|-GaussianWindow1d<Vector3>.get_Sigma
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE0D108 Offset: 0xE0D108 VA: 0xE0D108
	// RVA: -1 Offset: -1
	private void set_Sigma(float value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20425DC Offset: 0x20425DC VA: 0x20425DC
	|-GaussianWindow1d<object>.set_Sigma
	|
	|-RVA: 0x2042BFC Offset: 0x2042BFC VA: 0x2042BFC
	|-GaussianWindow1d<Quaternion>.set_Sigma
	|
	|-RVA: 0x204328C Offset: 0x204328C VA: 0x204328C
	|-GaussianWindow1d<Vector2>.set_Sigma
	|
	|-RVA: 0x20438D4 Offset: 0x20438D4 VA: 0x20438D4
	|-GaussianWindow1d<Vector3>.set_Sigma
	*/

	// RVA: -1 Offset: -1
	public int get_KernelSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20425E4 Offset: 0x20425E4 VA: 0x20425E4
	|-GaussianWindow1d<object>.get_KernelSize
	|
	|-RVA: 0x2042C04 Offset: 0x2042C04 VA: 0x2042C04
	|-GaussianWindow1d<Quaternion>.get_KernelSize
	|
	|-RVA: 0x2043294 Offset: 0x2043294 VA: 0x2043294
	|-GaussianWindow1d<Vector2>.get_KernelSize
	|
	|-RVA: 0x20438DC Offset: 0x20438DC VA: 0x20438DC
	|-GaussianWindow1d<Vector3>.get_KernelSize
	*/

	// RVA: -1 Offset: -1
	private void GenerateKernel(float sigma, int maxKernelRadius) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2042600 Offset: 0x2042600 VA: 0x2042600
	|-GaussianWindow1d<object>.GenerateKernel
	|
	|-RVA: 0x2042C20 Offset: 0x2042C20 VA: 0x2042C20
	|-GaussianWindow1d<Quaternion>.GenerateKernel
	|
	|-RVA: 0x20432B0 Offset: 0x20432B0 VA: 0x20432B0
	|-GaussianWindow1d<Vector2>.GenerateKernel
	|
	|-RVA: 0x20438F8 Offset: 0x20438F8 VA: 0x20438F8
	|-GaussianWindow1d<Vector3>.GenerateKernel
	*/

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract T Compute(int windowPos);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-GaussianWindow1d<object>.Compute
	*/

	// RVA: -1 Offset: -1
	public void .ctor(float sigma, int maxKernelRadius = 10) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2042854 Offset: 0x2042854 VA: 0x2042854
	|-GaussianWindow1d<object>..ctor
	|
	|-RVA: 0x2042E74 Offset: 0x2042E74 VA: 0x2042E74
	|-GaussianWindow1d<Quaternion>..ctor
	|
	|-RVA: 0x2043504 Offset: 0x2043504 VA: 0x2043504
	|-GaussianWindow1d<Vector2>..ctor
	|
	|-RVA: 0x2043B4C Offset: 0x2043B4C VA: 0x2043B4C
	|-GaussianWindow1d<Vector3>..ctor
	*/

	// RVA: -1 Offset: -1
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2042914 Offset: 0x2042914 VA: 0x2042914
	|-GaussianWindow1d<object>.Reset
	|
	|-RVA: 0x2042F34 Offset: 0x2042F34 VA: 0x2042F34
	|-GaussianWindow1d<Quaternion>.Reset
	|
	|-RVA: 0x20435C4 Offset: 0x20435C4 VA: 0x20435C4
	|-GaussianWindow1d<Vector2>.Reset
	|
	|-RVA: 0x2043C0C Offset: 0x2043C0C VA: 0x2043C0C
	|-GaussianWindow1d<Vector3>.Reset
	*/

	// RVA: -1 Offset: -1
	public bool IsEmpty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2042920 Offset: 0x2042920 VA: 0x2042920
	|-GaussianWindow1d<object>.IsEmpty
	|
	|-RVA: 0x2042F40 Offset: 0x2042F40 VA: 0x2042F40
	|-GaussianWindow1d<Quaternion>.IsEmpty
	|
	|-RVA: 0x20435D0 Offset: 0x20435D0 VA: 0x20435D0
	|-GaussianWindow1d<Vector2>.IsEmpty
	|
	|-RVA: 0x2043C18 Offset: 0x2043C18 VA: 0x2043C18
	|-GaussianWindow1d<Vector3>.IsEmpty
	*/

	// RVA: -1 Offset: -1
	public void AddValue(T v) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204292C Offset: 0x204292C VA: 0x204292C
	|-GaussianWindow1d<object>.AddValue
	|
	|-RVA: 0x2042F4C Offset: 0x2042F4C VA: 0x2042F4C
	|-GaussianWindow1d<Quaternion>.AddValue
	|
	|-RVA: 0x20435DC Offset: 0x20435DC VA: 0x20435DC
	|-GaussianWindow1d<Vector2>.AddValue
	|
	|-RVA: 0x2043C24 Offset: 0x2043C24 VA: 0x2043C24
	|-GaussianWindow1d<Vector3>.AddValue
	*/

	// RVA: -1 Offset: -1
	public T Filter(T v) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2042AAC Offset: 0x2042AAC VA: 0x2042AAC
	|-GaussianWindow1d<object>.Filter
	|
	|-RVA: 0x20430FC Offset: 0x20430FC VA: 0x20430FC
	|-GaussianWindow1d<Quaternion>.Filter
	|
	|-RVA: 0x2043774 Offset: 0x2043774 VA: 0x2043774
	|-GaussianWindow1d<Vector2>.Filter
	|
	|-RVA: 0x2043DD4 Offset: 0x2043DD4 VA: 0x2043DD4
	|-GaussianWindow1d<Vector3>.Filter
	*/

	// RVA: -1 Offset: -1
	public T Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2042B40 Offset: 0x2042B40 VA: 0x2042B40
	|-GaussianWindow1d<object>.Value
	|
	|-RVA: 0x20431C0 Offset: 0x20431C0 VA: 0x20431C0
	|-GaussianWindow1d<Quaternion>.Value
	|
	|-RVA: 0x2043810 Offset: 0x2043810 VA: 0x2043810
	|-GaussianWindow1d<Vector2>.Value
	|
	|-RVA: 0x2043E88 Offset: 0x2043E88 VA: 0x2043E88
	|-GaussianWindow1d<Vector3>.Value
	*/

	// RVA: -1 Offset: -1
	public int get_BufferLength() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2042B60 Offset: 0x2042B60 VA: 0x2042B60
	|-GaussianWindow1d<object>.get_BufferLength
	|
	|-RVA: 0x20431E0 Offset: 0x20431E0 VA: 0x20431E0
	|-GaussianWindow1d<Quaternion>.get_BufferLength
	|
	|-RVA: 0x2043830 Offset: 0x2043830 VA: 0x2043830
	|-GaussianWindow1d<Vector2>.get_BufferLength
	|
	|-RVA: 0x2043EA8 Offset: 0x2043EA8 VA: 0x2043EA8
	|-GaussianWindow1d<Vector3>.get_BufferLength
	*/

	// RVA: -1 Offset: -1
	public void SetBufferValue(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2042B7C Offset: 0x2042B7C VA: 0x2042B7C
	|-GaussianWindow1d<object>.SetBufferValue
	|
	|-RVA: 0x20431FC Offset: 0x20431FC VA: 0x20431FC
	|-GaussianWindow1d<Quaternion>.SetBufferValue
	|
	|-RVA: 0x204384C Offset: 0x204384C VA: 0x204384C
	|-GaussianWindow1d<Vector2>.SetBufferValue
	|
	|-RVA: 0x2043EC4 Offset: 0x2043EC4 VA: 0x2043EC4
	|-GaussianWindow1d<Vector3>.SetBufferValue
	*/

	// RVA: -1 Offset: -1
	public T GetBufferValue(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2042BB8 Offset: 0x2042BB8 VA: 0x2042BB8
	|-GaussianWindow1d<object>.GetBufferValue
	|
	|-RVA: 0x2043240 Offset: 0x2043240 VA: 0x2043240
	|-GaussianWindow1d<Quaternion>.GetBufferValue
	|
	|-RVA: 0x204388C Offset: 0x204388C VA: 0x204388C
	|-GaussianWindow1d<Vector2>.GetBufferValue
	|
	|-RVA: 0x2043F0C Offset: 0x2043F0C VA: 0x2043F0C
	|-GaussianWindow1d<Vector3>.GetBufferValue
	*/
}

// Namespace: Cinemachine.Utility
