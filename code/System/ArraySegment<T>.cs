// namespace: System
// kind: struct
// source: dump.cs lines 43884-44123

public struct ArraySegment<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T> // TypeDefIndex: 170
{
	// Fields
	private T[] _array; // 0x0
	private int _offset; // 0x0
	private int _count; // 0x0

	// Properties
	public T[] Array { get; }
	public int Offset { get; }
	public int Count { get; }
	private T System.Collections.Generic.IList<T>.Item { get; set; }
	private T System.Collections.Generic.IReadOnlyList<T>.Item { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T[] get_Array() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E55C Offset: 0xF5E55C VA: 0xF5E55C
	|-ArraySegment<byte>.get_Array
	|
	|-RVA: 0xF5E670 Offset: 0xF5E670 VA: 0xF5E670
	|-ArraySegment<object>.get_Array
	*/

	// RVA: -1 Offset: -1
	public int get_Offset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E564 Offset: 0xF5E564 VA: 0xF5E564
	|-ArraySegment<byte>.get_Offset
	|
	|-RVA: 0xF5E678 Offset: 0xF5E678 VA: 0xF5E678
	|-ArraySegment<object>.get_Offset
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E56C Offset: 0xF5E56C VA: 0xF5E56C
	|-ArraySegment<byte>.get_Count
	|
	|-RVA: 0xF5E680 Offset: 0xF5E680 VA: 0xF5E680
	|-ArraySegment<object>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E574 Offset: 0xF5E574 VA: 0xF5E574
	|-ArraySegment<byte>.GetHashCode
	|
	|-RVA: 0xF5E688 Offset: 0xF5E688 VA: 0xF5E688
	|-ArraySegment<object>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E5B0 Offset: 0xF5E5B0 VA: 0xF5E5B0
	|-ArraySegment<byte>.Equals
	|
	|-RVA: 0xF5E6C4 Offset: 0xF5E6C4 VA: 0xF5E6C4
	|-ArraySegment<object>.Equals
	*/

	// RVA: -1 Offset: -1
	public bool Equals(ArraySegment<T> obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E5B8 Offset: 0xF5E5B8 VA: 0xF5E5B8
	|-ArraySegment<byte>.Equals
	|
	|-RVA: 0xF5E6CC Offset: 0xF5E6CC VA: 0xF5E6CC
	|-ArraySegment<object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private T System.Collections.Generic.IList<T>.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E5EC Offset: 0xF5E5EC VA: 0xF5E5EC
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0xF5E700 Offset: 0xF5E700 VA: 0xF5E700
	|-ArraySegment<object>.System.Collections.Generic.IList<T>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E5F4 Offset: 0xF5E5F4 VA: 0xF5E5F4
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0xF5E708 Offset: 0xF5E708 VA: 0xF5E708
	|-ArraySegment<object>.System.Collections.Generic.IList<T>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.Generic.IList<T>.IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E5FC Offset: 0xF5E5FC VA: 0xF5E5FC
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.IndexOf
	|
	|-RVA: 0xF5E710 Offset: 0xF5E710 VA: 0xF5E710
	|-ArraySegment<object>.System.Collections.Generic.IList<T>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.IList<T>.Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E604 Offset: 0xF5E604 VA: 0xF5E604
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0xF5E718 Offset: 0xF5E718 VA: 0xF5E718
	|-ArraySegment<object>.System.Collections.Generic.IList<T>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.Generic.IList<T>.RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E610 Offset: 0xF5E610 VA: 0xF5E610
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0xF5E724 Offset: 0xF5E724 VA: 0xF5E724
	|-ArraySegment<object>.System.Collections.Generic.IList<T>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private T System.Collections.Generic.IReadOnlyList<T>.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E61C Offset: 0xF5E61C VA: 0xF5E61C
	|-ArraySegment<byte>.System.Collections.Generic.IReadOnlyList<T>.get_Item
	|
	|-RVA: 0xF5E730 Offset: 0xF5E730 VA: 0xF5E730
	|-ArraySegment<object>.System.Collections.Generic.IReadOnlyList<T>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E624 Offset: 0xF5E624 VA: 0xF5E624
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0xF5E738 Offset: 0xF5E738 VA: 0xF5E738
	|-ArraySegment<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private void System.Collections.Generic.ICollection<T>.Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E62C Offset: 0xF5E62C VA: 0xF5E62C
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0xF5E740 Offset: 0xF5E740 VA: 0xF5E740
	|-ArraySegment<object>.System.Collections.Generic.ICollection<T>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private void System.Collections.Generic.ICollection<T>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E638 Offset: 0xF5E638 VA: 0xF5E638
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0xF5E74C Offset: 0xF5E74C VA: 0xF5E74C
	|-ArraySegment<object>.System.Collections.Generic.ICollection<T>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private bool System.Collections.Generic.ICollection<T>.Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E644 Offset: 0xF5E644 VA: 0xF5E644
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.Contains
	|
	|-RVA: 0xF5E758 Offset: 0xF5E758 VA: 0xF5E758
	|-ArraySegment<object>.System.Collections.Generic.ICollection<T>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private void System.Collections.Generic.ICollection<T>.CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E64C Offset: 0xF5E64C VA: 0xF5E64C
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.CopyTo
	|
	|-RVA: 0xF5E760 Offset: 0xF5E760 VA: 0xF5E760
	|-ArraySegment<object>.System.Collections.Generic.ICollection<T>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private bool System.Collections.Generic.ICollection<T>.Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E654 Offset: 0xF5E654 VA: 0xF5E654
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0xF5E768 Offset: 0xF5E768 VA: 0xF5E768
	|-ArraySegment<object>.System.Collections.Generic.ICollection<T>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E660 Offset: 0xF5E660 VA: 0xF5E660
	|-ArraySegment<byte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0xF5E774 Offset: 0xF5E774 VA: 0xF5E774
	|-ArraySegment<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E668 Offset: 0xF5E668 VA: 0xF5E668
	|-ArraySegment<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0xF5E77C Offset: 0xF5E77C VA: 0xF5E77C
	|-ArraySegment<object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Namespace: 
[Serializable]
