// namespace: (global)
// kind: class
// source: dump.cs lines 333561-333620

private sealed class DefaultArrayPool.Bucket<T> // TypeDefIndex: 5522
{
	// Fields
	internal readonly int _bufferLength; // 0x0
	private readonly T[][] _buffers; // 0x0
	private readonly int _poolId; // 0x0
	private SpinLock _lock; // 0x0
	private int _index; // 0x0

	// Properties
	internal int Id { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(int bufferLength, int numberOfBuffers, int poolId) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2795CCC Offset: 0x2795CCC VA: 0x2795CCC
	|-DefaultArrayPool.Bucket<char>..ctor
	|
	|-RVA: 0x2796178 Offset: 0x2796178 VA: 0x2796178
	|-DefaultArrayPool.Bucket<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal int get_Id() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2795DC0 Offset: 0x2795DC0 VA: 0x2795DC0
	|-DefaultArrayPool.Bucket<char>.get_Id
	|
	|-RVA: 0x279626C Offset: 0x279626C VA: 0x279626C
	|-DefaultArrayPool.Bucket<object>.get_Id
	*/

	// RVA: -1 Offset: -1
	internal T[] Rent() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2795DDC Offset: 0x2795DDC VA: 0x2795DDC
	|-DefaultArrayPool.Bucket<char>.Rent
	|
	|-RVA: 0x2796288 Offset: 0x2796288 VA: 0x2796288
	|-DefaultArrayPool.Bucket<object>.Rent
	*/

	// RVA: -1 Offset: -1
	internal void Return(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2795FF8 Offset: 0x2795FF8 VA: 0x2795FF8
	|-DefaultArrayPool.Bucket<char>.Return
	|
	|-RVA: 0x27964A4 Offset: 0x27964A4 VA: 0x27964A4
	|-DefaultArrayPool.Bucket<object>.Return
	*/
}

// Namespace: System.Buffers
