// namespace: (global)
// kind: struct
// source: dump.cs lines 326824-326918

internal struct RBTree.RBTreeEnumerator<K> : IEnumerator<K>, IDisposable, IEnumerator // TypeDefIndex: 5404
{
	// Fields
	private readonly RBTree<K> _tree; // 0x0
	private readonly int _version; // 0x0
	private int _index; // 0x0
	private int _mainTreeNodeId; // 0x0
	private K _current; // 0x0

	// Properties
	public K Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(RBTree<K> tree) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF607D0 Offset: 0xF607D0 VA: 0xF607D0
	|-RBTree.RBTreeEnumerator<int>..ctor
	|
	|-RVA: 0xF60824 Offset: 0xF60824 VA: 0xF60824
	|-RBTree.RBTreeEnumerator<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(RBTree<K> tree, int position) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF607F8 Offset: 0xF607F8 VA: 0xF607F8
	|-RBTree.RBTreeEnumerator<int>..ctor
	|
	|-RVA: 0xF60850 Offset: 0xF60850 VA: 0xF60850
	|-RBTree.RBTreeEnumerator<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF60800 Offset: 0xF60800 VA: 0xF60800
	|-RBTree.RBTreeEnumerator<int>.Dispose
	|
	|-RVA: 0xF60858 Offset: 0xF60858 VA: 0xF60858
	|-RBTree.RBTreeEnumerator<object>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF60804 Offset: 0xF60804 VA: 0xF60804
	|-RBTree.RBTreeEnumerator<int>.MoveNext
	|
	|-RVA: 0xF6085C Offset: 0xF6085C VA: 0xF6085C
	|-RBTree.RBTreeEnumerator<object>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public K get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF6080C Offset: 0xF6080C VA: 0xF6080C
	|-RBTree.RBTreeEnumerator<int>.get_Current
	|
	|-RVA: 0xF60864 Offset: 0xF60864 VA: 0xF60864
	|-RBTree.RBTreeEnumerator<object>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF60814 Offset: 0xF60814 VA: 0xF60814
	|-RBTree.RBTreeEnumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0xF6086C Offset: 0xF6086C VA: 0xF6086C
	|-RBTree.RBTreeEnumerator<object>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF6081C Offset: 0xF6081C VA: 0xF6081C
	|-RBTree.RBTreeEnumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0xF608A0 Offset: 0xF608A0 VA: 0xF608A0
	|-RBTree.RBTreeEnumerator<object>.System.Collections.IEnumerator.Reset
	*/
}

// Namespace: System.Data
[DefaultMemberAttribute] // RVA: 0xDF8C1C Offset: 0xDF8C1C VA: 0xDF8C1C
