// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 226500-226556

public sealed class LinkedListNode<T> // TypeDefIndex: 3020
{
	// Fields
	internal LinkedList<T> list; // 0x0
	internal LinkedListNode<T> next; // 0x0
	internal LinkedListNode<T> prev; // 0x0
	internal T item; // 0x0

	// Properties
	public LinkedListNode<T> Next { get; }
	public T Value { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(LinkedList<T> list, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A2BE8 Offset: 0x19A2BE8 VA: 0x19A2BE8
	|-LinkedListNode<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public LinkedListNode<T> get_Next() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A2C2C Offset: 0x19A2C2C VA: 0x19A2C2C
	|-LinkedListNode<Action>.get_Next
	|-LinkedListNode<WebConnectionGroup.ConnectionState>.get_Next
	|-LinkedListNode<object>.get_Next
	|-LinkedListNode<CachedCodeEntry>.get_Next
	*/

	// RVA: -1 Offset: -1
	public T get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A2C60 Offset: 0x19A2C60 VA: 0x19A2C60
	|-LinkedListNode<Action>.get_Value
	|-LinkedListNode<WebConnectionGroup.ConnectionState>.get_Value
	|-LinkedListNode<object>.get_Value
	|-LinkedListNode<CachedCodeEntry>.get_Value
	*/

	// RVA: -1 Offset: -1
	internal void Invalidate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19A2C68 Offset: 0x19A2C68 VA: 0x19A2C68
	|-LinkedListNode<object>.Invalidate
	*/
}

// Namespace: System.Collections.Generic
[DebuggerDisplayAttribute] // RVA: 0xDA3ECC Offset: 0xDA3ECC VA: 0xDA3ECC
[DebuggerTypeProxyAttribute] // RVA: 0xDA3ECC Offset: 0xDA3ECC VA: 0xDA3ECC
[Serializable]
