// namespace: System.Dynamic.Utils
// kind: class
// source: dump.cs lines 259286-259466

internal abstract class ListProvider<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 3730
{
	// Properties
	protected abstract T First { get; }
	protected abstract int ElementCount { get; }
	public T Item { get; set; }
	public int Count { get; }
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA654 Offset: 0xDAA654 VA: 0xDAA654
	public bool IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 18
	protected abstract T get_First();
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-ListProvider<object>.get_First
	*/

	// RVA: -1 Offset: -1 Slot: 19
	protected abstract int get_ElementCount();
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-ListProvider<object>.get_ElementCount
	*/

	// RVA: -1 Offset: -1 Slot: 20
	protected abstract T GetElement(int index);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-ListProvider<object>.GetElement
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3DF4 Offset: 0x28A3DF4 VA: 0x28A3DF4
	|-ListProvider<Expression>.IndexOf
	|-ListProvider<object>.IndexOf
	*/

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA1C0 Offset: 0xDAA1C0 VA: 0xDAA1C0
	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3E9C Offset: 0x28A3E9C VA: 0x28A3E9C
	|-ListProvider<Expression>.Insert
	|-ListProvider<object>.Insert
	*/

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA1D0 Offset: 0xDAA1D0 VA: 0xDAA1D0
	// RVA: -1 Offset: -1 Slot: 8
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3EE4 Offset: 0x28A3EE4 VA: 0x28A3EE4
	|-ListProvider<Expression>.RemoveAt
	|-ListProvider<object>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3F2C Offset: 0x28A3F2C VA: 0x28A3F2C
	|-ListProvider<Expression>.get_Item
	|-ListProvider<object>.get_Item
	*/

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA1E0 Offset: 0xDAA1E0 VA: 0xDAA1E0
	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3F5C Offset: 0x28A3F5C VA: 0x28A3F5C
	|-ListProvider<Expression>.set_Item
	|-ListProvider<object>.set_Item
	*/

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA1F0 Offset: 0xDAA1F0 VA: 0xDAA1F0
	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3FA4 Offset: 0x28A3FA4 VA: 0x28A3FA4
	|-ListProvider<Expression>.Add
	|-ListProvider<object>.Add
	*/

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA200 Offset: 0xDAA200 VA: 0xDAA200
	// RVA: -1 Offset: -1 Slot: 12
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3FEC Offset: 0x28A3FEC VA: 0x28A3FEC
	|-ListProvider<Expression>.Clear
	|-ListProvider<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4034 Offset: 0x28A4034 VA: 0x28A4034
	|-ListProvider<Expression>.Contains
	|-ListProvider<object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4068 Offset: 0x28A4068 VA: 0x28A4068
	|-ListProvider<Expression>.CopyTo
	|-ListProvider<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A41E0 Offset: 0x28A41E0 VA: 0x28A41E0
	|-ListProvider<Expression>.get_Count
	|-ListProvider<object>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4200 Offset: 0x28A4200 VA: 0x28A4200
	|-ListProvider<Expression>.get_IsReadOnly
	|-ListProvider<object>.get_IsReadOnly
	*/

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA210 Offset: 0xDAA210 VA: 0xDAA210
	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4208 Offset: 0x28A4208 VA: 0x28A4208
	|-ListProvider<Expression>.Remove
	|-ListProvider<object>.Remove
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDAA220 Offset: 0xDAA220 VA: 0xDAA220
	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4250 Offset: 0x28A4250 VA: 0x28A4250
	|-ListProvider<Expression>.GetEnumerator
	|-ListProvider<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A42C8 Offset: 0x28A42C8 VA: 0x28A42C8
	|-ListProvider<Expression>.System.Collections.IEnumerable.GetEnumerator
	|-ListProvider<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A42EC Offset: 0x28A42EC VA: 0x28A42EC
	|-ListProvider<Expression>..ctor
	|-ListProvider<object>..ctor
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA64EC Offset: 0xDA64EC VA: 0xDA64EC
