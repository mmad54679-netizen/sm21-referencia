// namespace: (global)
// kind: class
// source: dump.cs lines 326741-326823

private sealed class RBTree.TreePage<K> // TypeDefIndex: 5403
{
	// Fields
	internal readonly RBTree.Node<K>[] _slots; // 0x0
	internal readonly int[] _slotMap; // 0x0
	private int _inUseCount; // 0x0
	private int _pageId; // 0x0
	private int _nextFreeSlotLine; // 0x0

	// Properties
	internal int InUseCount { get; set; }
	internal int PageId { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2898600 Offset: 0x2898600 VA: 0x2898600
	|-RBTree.TreePage<int>..ctor
	|
	|-RVA: 0x2898878 Offset: 0x2898878 VA: 0x2898878
	|-RBTree.TreePage<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal int AllocSlot(RBTree<K> tree) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28986DC Offset: 0x28986DC VA: 0x28986DC
	|-RBTree.TreePage<int>.AllocSlot
	|
	|-RVA: 0x2898954 Offset: 0x2898954 VA: 0x2898954
	|-RBTree.TreePage<object>.AllocSlot
	*/

	// RVA: -1 Offset: -1
	internal int get_InUseCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2898858 Offset: 0x2898858 VA: 0x2898858
	|-RBTree.TreePage<int>.get_InUseCount
	|
	|-RVA: 0x2898AD0 Offset: 0x2898AD0 VA: 0x2898AD0
	|-RBTree.TreePage<object>.get_InUseCount
	*/

	// RVA: -1 Offset: -1
	internal void set_InUseCount(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2898860 Offset: 0x2898860 VA: 0x2898860
	|-RBTree.TreePage<int>.set_InUseCount
	|
	|-RVA: 0x2898AD8 Offset: 0x2898AD8 VA: 0x2898AD8
	|-RBTree.TreePage<object>.set_InUseCount
	*/

	// RVA: -1 Offset: -1
	internal int get_PageId() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2898868 Offset: 0x2898868 VA: 0x2898868
	|-RBTree.TreePage<int>.get_PageId
	|
	|-RVA: 0x2898AE0 Offset: 0x2898AE0 VA: 0x2898AE0
	|-RBTree.TreePage<object>.get_PageId
	*/

	// RVA: -1 Offset: -1
	internal void set_PageId(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2898870 Offset: 0x2898870 VA: 0x2898870
	|-RBTree.TreePage<int>.set_PageId
	|
	|-RVA: 0x2898AE8 Offset: 0x2898AE8 VA: 0x2898AE8
	|-RBTree.TreePage<object>.set_PageId
	*/
}

// Namespace: 
