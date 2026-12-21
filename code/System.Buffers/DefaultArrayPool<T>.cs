// namespace: System.Buffers
// kind: class
// source: dump.cs lines 333493-333560

internal sealed class DefaultArrayPool<T> : ArrayPool<T> // TypeDefIndex: 5521
{
	// Fields
	private static T[] s_emptyArray; // 0x0
	private readonly DefaultArrayPool.Bucket<T>[] _buckets; // 0x0

	// Properties
	private int Id { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2796624 Offset: 0x2796624 VA: 0x2796624
	|-DefaultArrayPool<char>..ctor
	|
	|-RVA: 0x2796F1C Offset: 0x2796F1C VA: 0x2796F1C
	|-DefaultArrayPool<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(int maxArrayLength, int maxArraysPerBucket) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2796650 Offset: 0x2796650 VA: 0x2796650
	|-DefaultArrayPool<char>..ctor
	|
	|-RVA: 0x2796F48 Offset: 0x2796F48 VA: 0x2796F48
	|-DefaultArrayPool<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private int get_Id() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27968DC Offset: 0x27968DC VA: 0x27968DC
	|-DefaultArrayPool<char>.get_Id
	|
	|-RVA: 0x27971D4 Offset: 0x27971D4 VA: 0x27971D4
	|-DefaultArrayPool<object>.get_Id
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override T[] Rent(int minimumLength) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27968F8 Offset: 0x27968F8 VA: 0x27968F8
	|-DefaultArrayPool<char>.Rent
	|
	|-RVA: 0x27971F0 Offset: 0x27971F0 VA: 0x27971F0
	|-DefaultArrayPool<object>.Rent
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public override void Return(T[] array, bool clearArray = False) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2796CFC Offset: 0x2796CFC VA: 0x2796CFC
	|-DefaultArrayPool<char>.Return
	|
	|-RVA: 0x27975F4 Offset: 0x27975F4 VA: 0x27975F4
	|-DefaultArrayPool<object>.Return
	*/
}

// Namespace: 
