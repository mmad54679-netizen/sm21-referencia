// namespace: Obi
// kind: class
// source: dump.cs lines 411024-411239

public class ObiList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 7599
{
	// Fields
	private T[] data; // 0x0
	private int count; // 0x0

	// Properties
	public int Count { get; }
	public bool IsReadOnly { get; }
	public T Item { get; set; }
	public T[] Data { get; }

	// Methods

	[IteratorStateMachineAttribute] // RVA: 0xE28A08 Offset: 0xE28A08 VA: 0xE28A08
	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0594 Offset: 0x28E0594 VA: 0x28E0594
	|-ObiList<Oni.Contact>.GetEnumerator
	|
	|-RVA: 0x28E0F58 Offset: 0x28E0F58 VA: 0x28E0F58
	|-ObiList<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E060C Offset: 0x28E060C VA: 0x28E060C
	|-ObiList<Oni.Contact>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x28E0FD0 Offset: 0x28E0FD0 VA: 0x28E0FD0
	|-ObiList<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0630 Offset: 0x28E0630 VA: 0x28E0630
	|-ObiList<Oni.Contact>.Add
	|
	|-RVA: 0x28E0FF4 Offset: 0x28E0FF4 VA: 0x28E0FF4
	|-ObiList<object>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E06EC Offset: 0x28E06EC VA: 0x28E06EC
	|-ObiList<Oni.Contact>.Clear
	|
	|-RVA: 0x28E106C Offset: 0x28E106C VA: 0x28E106C
	|-ObiList<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E06F4 Offset: 0x28E06F4 VA: 0x28E06F4
	|-ObiList<Oni.Contact>.Contains
	|
	|-RVA: 0x28E1074 Offset: 0x28E1074 VA: 0x28E1074
	|-ObiList<object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0844 Offset: 0x28E0844 VA: 0x28E0844
	|-ObiList<Oni.Contact>.CopyTo
	|
	|-RVA: 0x28E110C Offset: 0x28E110C VA: 0x28E110C
	|-ObiList<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0910 Offset: 0x28E0910 VA: 0x28E0910
	|-ObiList<Oni.Contact>.Remove
	|
	|-RVA: 0x28E11D8 Offset: 0x28E11D8 VA: 0x28E11D8
	|-ObiList<object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0AD0 Offset: 0x28E0AD0 VA: 0x28E0AD0
	|-ObiList<Oni.Contact>.get_Count
	|
	|-RVA: 0x28E12C4 Offset: 0x28E12C4 VA: 0x28E12C4
	|-ObiList<object>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0AD8 Offset: 0x28E0AD8 VA: 0x28E0AD8
	|-ObiList<Oni.Contact>.get_IsReadOnly
	|
	|-RVA: 0x28E12CC Offset: 0x28E12CC VA: 0x28E12CC
	|-ObiList<object>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0AE0 Offset: 0x28E0AE0 VA: 0x28E0AE0
	|-ObiList<Oni.Contact>.IndexOf
	|
	|-RVA: 0x28E12D4 Offset: 0x28E12D4 VA: 0x28E12D4
	|-ObiList<object>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0B4C Offset: 0x28E0B4C VA: 0x28E0B4C
	|-ObiList<Oni.Contact>.Insert
	|
	|-RVA: 0x28E12EC Offset: 0x28E12EC VA: 0x28E12EC
	|-ObiList<object>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0CDC Offset: 0x28E0CDC VA: 0x28E0CDC
	|-ObiList<Oni.Contact>.RemoveAt
	|
	|-RVA: 0x28E1420 Offset: 0x28E1420 VA: 0x28E1420
	|-ObiList<object>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0DA4 Offset: 0x28E0DA4 VA: 0x28E0DA4
	|-ObiList<Oni.Contact>.get_Item
	|
	|-RVA: 0x28E14A8 Offset: 0x28E14A8 VA: 0x28E14A8
	|-ObiList<object>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0DF0 Offset: 0x28E0DF0 VA: 0x28E0DF0
	|-ObiList<Oni.Contact>.set_Item
	|
	|-RVA: 0x28E14E4 Offset: 0x28E14E4 VA: 0x28E14E4
	|-ObiList<object>.set_Item
	*/

	// RVA: -1 Offset: -1
	public T[] get_Data() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0E7C Offset: 0x28E0E7C VA: 0x28E0E7C
	|-ObiList<Oni.Contact>.get_Data
	|
	|-RVA: 0x28E1520 Offset: 0x28E1520 VA: 0x28E1520
	|-ObiList<object>.get_Data
	*/

	// RVA: -1 Offset: -1
	public void SetCount(int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0E84 Offset: 0x28E0E84 VA: 0x28E0E84
	|-ObiList<Oni.Contact>.SetCount
	|
	|-RVA: 0x28E1528 Offset: 0x28E1528 VA: 0x28E1528
	|-ObiList<object>.SetCount
	*/

	// RVA: -1 Offset: -1
	public void EnsureCapacity(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0EC4 Offset: 0x28E0EC4 VA: 0x28E0EC4
	|-ObiList<Oni.Contact>.EnsureCapacity
	|
	|-RVA: 0x28E1568 Offset: 0x28E1568 VA: 0x28E1568
	|-ObiList<object>.EnsureCapacity
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28E0F00 Offset: 0x28E0F00 VA: 0x28E0F00
	|-ObiList<Oni.Contact>..ctor
	|
	|-RVA: 0x28E15A4 Offset: 0x28E15A4 VA: 0x28E15A4
	|-ObiList<object>..ctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2667C Offset: 0xE2667C VA: 0xE2667C
