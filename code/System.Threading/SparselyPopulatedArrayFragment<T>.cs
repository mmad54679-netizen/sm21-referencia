// namespace: System.Threading
// kind: class
// source: dump.cs lines 75728-75796

internal class SparselyPopulatedArrayFragment<T> // TypeDefIndex: 777
{
	// Fields
	internal readonly T[] m_elements; // 0x0
	internal int m_freeCount; // 0x0
	internal SparselyPopulatedArrayFragment<T> m_next; // 0x0
	internal SparselyPopulatedArrayFragment<T> m_prev; // 0x0

	// Properties
	internal T Item { get; }
	internal int Length { get; }
	internal SparselyPopulatedArrayFragment<T> Prev { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5B60 Offset: 0x24C5B60 VA: 0x24C5B60
	|-SparselyPopulatedArrayFragment<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(int size, SparselyPopulatedArrayFragment<T> prev) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5B88 Offset: 0x24C5B88 VA: 0x24C5B88
	|-SparselyPopulatedArrayFragment<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5C04 Offset: 0x24C5C04 VA: 0x24C5C04
	|-SparselyPopulatedArrayFragment<object>.get_Item
	|-SparselyPopulatedArrayFragment<CancellationCallbackInfo>.get_Item
	*/

	// RVA: -1 Offset: -1
	internal int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5C50 Offset: 0x24C5C50 VA: 0x24C5C50
	|-SparselyPopulatedArrayFragment<object>.get_Length
	|-SparselyPopulatedArrayFragment<CancellationCallbackInfo>.get_Length
	*/

	// RVA: -1 Offset: -1
	internal SparselyPopulatedArrayFragment<T> get_Prev() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5C6C Offset: 0x24C5C6C VA: 0x24C5C6C
	|-SparselyPopulatedArrayFragment<object>.get_Prev
	|-SparselyPopulatedArrayFragment<CancellationCallbackInfo>.get_Prev
	*/

	// RVA: -1 Offset: -1
	internal T SafeAtomicRemove(int index, T expectedElement) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5C90 Offset: 0x24C5C90 VA: 0x24C5C90
	|-SparselyPopulatedArrayFragment<object>.SafeAtomicRemove
	|-SparselyPopulatedArrayFragment<CancellationCallbackInfo>.SafeAtomicRemove
	*/
}

// Namespace: System.Threading
