// namespace: System.Collections.Generic
// kind: struct
// source: dump.cs lines 259829-259911

internal struct ArrayBuilder<T> // TypeDefIndex: 3736
{
	// Fields
	private T[] _array; // 0x0
	private int _count; // 0x0

	// Properties
	public int Capacity { get; }
	public int Count { get; }
	public T Item { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E784 Offset: 0xF5E784 VA: 0xF5E784
	|-ArrayBuilder<Expression>..ctor
	|-ArrayBuilder<ParameterExpression>..ctor
	|-ArrayBuilder<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E78C Offset: 0xF5E78C VA: 0xF5E78C
	|-ArrayBuilder<object>.get_Capacity
	*/

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E7A4 Offset: 0xF5E7A4 VA: 0xF5E7A4
	|-ArrayBuilder<object>.get_Count
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E7AC Offset: 0xF5E7AC VA: 0xF5E7AC
	|-ArrayBuilder<object>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E7B4 Offset: 0xF5E7B4 VA: 0xF5E7B4
	|-ArrayBuilder<object>.Add
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E7BC Offset: 0xF5E7BC VA: 0xF5E7BC
	|-ArrayBuilder<object>.ToArray
	*/

	// RVA: -1 Offset: -1
	public void UncheckedAdd(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E7C4 Offset: 0xF5E7C4 VA: 0xF5E7C4
	|-ArrayBuilder<Expression>.UncheckedAdd
	|-ArrayBuilder<ParameterExpression>.UncheckedAdd
	|-ArrayBuilder<object>.UncheckedAdd
	*/

	// RVA: -1 Offset: -1
	private void EnsureCapacity(int minimum) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5E7CC Offset: 0xF5E7CC VA: 0xF5E7CC
	|-ArrayBuilder<object>.EnsureCapacity
	*/
}

// Namespace: System.Collections.Generic
